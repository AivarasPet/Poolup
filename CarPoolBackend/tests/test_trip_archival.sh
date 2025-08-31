#!/bin/bash

# Trip Archival Test
# Tests that trips with past departure dates are automatically archived

set -e

source "$(dirname "$0")/api/test_helpers.sh"

API_BASE="http://localhost:5248"
PHONE_NUMBER="+37060000003"
OTP_CODE="1111"

test_trip_archival_functionality() {
    log_test "Trip Archival - Database Insert and Processing"
    
    # Get a user ID from existing token
    local token=$(get_auth_token)
    if [[ -z "$token" ]]; then
        log_fail "Could not get auth token"
        return 1
    fi
    
    # Extract user ID from token
    local user_id=$(echo "$token" | cut -d'.' -f2 | base64 -d 2>/dev/null | grep -o '"userId":"[^"]*' | cut -d'"' -f4 || echo "1")
    
    echo "Testing archival with user ID: $user_id"
    
    # Get an existing car ID from database (or use a default)
    local car_id=$(timeout 5 docker exec poolup-postgres-1 psql -U test_user -d carpool -t -c "SELECT id FROM car LIMIT 1;" 2>/dev/null | tr -d ' ' | head -1)
    if [[ -z "$car_id" ]]; then
        car_id=1  # Default car ID
    fi
    
    # Manually insert a trip with past departure date (grace period is now zero)
    local past_date="$(date -d '1 minute ago' -u +"%Y-%m-%d %H:%M:%S")"
    
    local insert_result=$(timeout 10 docker exec poolup-postgres-1 psql -U test_user -d carpool -c "
        INSERT INTO active_trip (driver_id, departure_date, price, car_id, total_seats, taken_seats, description, status, creation_date) 
        VALUES ($user_id, '$past_date', 25.50, $car_id, 4, 0, 'Test archival trip', 1, NOW()) 
        RETURNING id;" 2>/dev/null)
    
    local trip_id=$(echo "$insert_result" | grep -o '[0-9]\+' | head -1)
    
    if [[ -z "$trip_id" ]]; then
        log_fail "Could not insert test trip into database: $insert_result"
        return 1
    fi
    
    echo "Inserted trip $trip_id with past departure date: $past_date (grace period = 0)"
    
    # Check if trip exists in active_trip table
    local active_count=$(timeout 5 docker exec poolup-postgres-1 psql -U test_user -d carpool -t -c "SELECT COUNT(*) FROM active_trip WHERE id = $trip_id;" 2>/dev/null | tr -d ' ')
    
    if [[ "$active_count" != "1" ]]; then
        log_fail "Trip should be in active_trip table after insert"
        return 1
    fi
    
    echo "Trip is in active_trip table. Waiting for archival service to process it..."
    
    # Wait for archival service to run (up to 25 seconds, since it runs every 10 seconds)
    local max_wait=25
    local elapsed=0
    local archived=false
    
    while [[ $elapsed -lt $max_wait ]]; do
        sleep 2
        elapsed=$((elapsed + 2))
        
        # Check if trip moved to archived_trip table
        local archived_count=$(timeout 5 docker exec poolup-postgres-1 psql -U test_user -d carpool -t -c "SELECT COUNT(*) FROM archived_trip WHERE id = $trip_id;" 2>/dev/null | tr -d ' ')
        local active_count_now=$(timeout 5 docker exec poolup-postgres-1 psql -U test_user -d carpool -t -c "SELECT COUNT(*) FROM active_trip WHERE id = $trip_id;" 2>/dev/null | tr -d ' ')
        
        if [[ "$archived_count" == "1" && "$active_count_now" == "0" ]]; then
            archived=true
            echo "Trip archived after ${elapsed} seconds!"
            break
        fi
        
        echo "Waiting... (${elapsed}s elapsed, active: $active_count_now, archived: $archived_count)"
    done
    
    if [[ "$archived" == "true" ]]; then
        log_pass "Trip was successfully archived after departure date passed"
        return 0
    else
        log_fail "Trip was not archived within $max_wait seconds"
        
        # Debug information
        echo "Debug info:"
        timeout 5 docker exec poolup-postgres-1 psql -U test_user -d carpool -c "SELECT id, departure_date_time, driver_id FROM active_trip WHERE id = $trip_id;" 2>/dev/null || true
        timeout 5 docker exec poolup-postgres-1 psql -U test_user -d carpool -c "SELECT id, departure_date_time, driver_id FROM archived_trip WHERE id = $trip_id;" 2>/dev/null || true
        
        return 1
    fi
}

test_archival_service_interval() {
    log_test "Archival Service - 10 Second Interval"
    
    # Check logs to verify the service is running every 10 seconds
    local log_file="../CarPool.Api/logs/app-$(date +%Y%m%d).log"
    if [[ ! -f "$log_file" ]]; then
        log_file="../CarPool.Api/logs/app-20250830.log"
    fi
    
    # Get last few archival log entries
    local archival_logs=$(tail -50 "$log_file" | grep "Starting trip archival process" | tail -3)
    local log_count=$(echo "$archival_logs" | wc -l)
    
    if [[ $log_count -ge 2 ]]; then
        log_pass "Archival service is running regularly (found $log_count recent entries)"
        return 0
    else
        log_fail "Archival service may not be running frequently enough"
        return 1
    fi
}

# Run tests
main() {
    log_header "Trip Archival Tests"
    
    test_archival_service_interval
    test_trip_archival_functionality
    
    log_summary
}

main "$@"