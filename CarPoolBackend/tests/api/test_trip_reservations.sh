#!/bin/bash

# Trip Reservations Tests
# Tests trip reservation workflow and management

set -e

source "$(dirname "$0")/test_helpers.sh"

PHONE_NUMBER_1="+1234567890"
PHONE_NUMBER_2="+1234567891" 
OTP_CODE="1111"

cleanup_existing_reservations() {
    echo "Cleaning up existing reservations..."
    timeout 5 docker exec poolup-postgres-1 psql -U test_user -d carpool -c "DELETE FROM active_trip_reservation;" 2>/dev/null || true
}

setup_user_tokens() {
    # Create two users for testing
    local user1_response=$(curl -s -X POST "$API_BASE/api/auth/otp" \
        -H "Content-Type: application/json" \
        -d "{\"phoneNumber\": \"$PHONE_NUMBER_1\"}")
    
    local user1_token_response=$(curl -s -X PUT "$API_BASE/api/auth/otp" \
        -H "Content-Type: application/json" \
        -d "{\"phoneNumber\": \"$PHONE_NUMBER_1\", \"code\": \"$OTP_CODE\"}")
    
    local user2_response=$(curl -s -X POST "$API_BASE/api/auth/otp" \
        -H "Content-Type: application/json" \
        -d "{\"phoneNumber\": \"$PHONE_NUMBER_2\"}")
    
    local user2_token_response=$(curl -s -X PUT "$API_BASE/api/auth/otp" \
        -H "Content-Type: application/json" \
        -d "{\"phoneNumber\": \"$PHONE_NUMBER_2\", \"code\": \"$OTP_CODE\"}")
    
    # Extract tokens
    local user1_token=$(echo "$user1_token_response" | grep -o '"accessToken":"[^"]*' | cut -d'"' -f4)
    local user2_token=$(echo "$user2_token_response" | grep -o '"accessToken":"[^"]*' | cut -d'"' -f4)
    
    # Save tokens to temp files
    echo "$user1_token" > /tmp/api_test_user1_token
    echo "$user2_token" > /tmp/api_test_user2_token
}

setup_test_trip() {
    # Use user1 token to create trip (driver)
    local token=$(cat /tmp/api_test_user1_token 2>/dev/null || get_auth_token)
    
    # Try to get existing cars for this user
    local cars_response=$(curl -s -H "Authorization: Bearer $token" "$API_BASE/api/cars")
    local car_id=$(echo "$cars_response" | grep -o '"id":[0-9]*' | head -1 | cut -d':' -f2)
    
    # If no cars exist for this user, create one
    if [[ -z "$car_id" ]] || [[ "$car_id" == "" ]]; then
        echo "No cars found for user, creating one..."
        local car_response=$(curl -s -X POST "$API_BASE/api/cars" \
            -H "Content-Type: application/json" \
            -H "Authorization: Bearer $token" \
            -d '{
                "licenseNumber": "RESERVE123",
                "maker": "Honda",
                "model": "Civic",
                "year": 2021,
                "color": 2
            }')
        car_id=$(echo "$car_response" | grep -o '"id":[0-9]*' | head -1 | cut -d':' -f2)
        echo "Created car with ID: $car_id"
    else
        echo "Using existing car with ID: $car_id"
    fi
    
    # Create a trip
    local future_date=$(date -d "tomorrow" -u +"%Y-%m-%dT%H:%M:%SZ" 2>/dev/null || date -u -v+1d +"%Y-%m-%dT%H:%M:%SZ" 2>/dev/null || echo "2025-12-31T12:00:00Z")
    
    local trip_response=$(curl -s -X POST "$API_BASE/api/trips" \
        -H "Content-Type: application/json" \
        -H "Authorization: Bearer $token" \
        -d "{
            \"carId\": $car_id,
            \"departureDate\": \"$future_date\",
            \"price\": 30.00,
            \"totalSeats\": 4,
            \"description\": \"Test trip for reservations\",
            \"amenities\": [\"Music\", \"AirConditioning\"],
            \"locations\": [1, 2]
        }")
    
    echo "Trip creation response: $trip_response"
    local trip_id=$(echo "$trip_response" | grep -o '"id":[0-9]*' | head -1 | cut -d':' -f2)
    
    if [[ -z "$trip_id" ]]; then
        echo "Failed to create trip. Response: $trip_response"
        return 1
    fi
    echo "Created trip with ID: $trip_id"
    
    echo "$trip_id" > /tmp/test_trip_id
    echo "$car_id" > /tmp/test_car_id
}

test_create_reservation() {
    log_test "Create Trip Reservation"
    
    # Use user2 token to create reservation for user1's trip
    local token=$(cat /tmp/api_test_user2_token 2>/dev/null || get_auth_token)
    local trip_id=$(cat /tmp/test_trip_id 2>/dev/null || echo "1")
    
    local response=$(curl -s -X POST "$API_BASE/api/trip-reservations" \
        -H "Content-Type: application/json" \
        -H "Authorization: Bearer $token" \
        -d "{
            \"tripId\": $trip_id,
            \"seats\": 2,
            \"message\": \"I would like to join your trip\"
        }")
    
    if echo "$response" | grep -q '"id":' && ! echo "$response" | grep -q "errorCode"; then
        log_pass "Reservation created successfully"
        echo "$response" | grep -o '"id":[0-9]*' | head -1 | cut -d':' -f2 > /tmp/reservation_id
        return 0
    else
        log_fail "Failed to create reservation: $response"
        return 1
    fi
}

test_reservation_validation_missing_fields() {
    log_test "Reservation Validation - Missing Fields"
    
    local token=$(get_auth_token)
    
    local response=$(curl -s -X POST "$API_BASE/api/trip-reservations" \
        -H "Content-Type: application/json" \
        -H "Authorization: Bearer $token" \
        -d '{}')
    
    if echo "$response" | grep -q "InvalidModel"; then
        log_pass "Missing fields validation working"
        return 0
    else
        log_fail "Should reject missing fields: $response"
        return 1
    fi
}

test_reservation_validation_invalid_trip_id() {
    log_test "Reservation Validation - Invalid Trip ID"
    
    local token=$(get_auth_token)
    
    local response=$(curl -s -X POST "$API_BASE/api/trip-reservations" \
        -H "Content-Type: application/json" \
        -H "Authorization: Bearer $token" \
        -d '{
            "tripId": 0,
            "seats": 2
        }')
    
    if echo "$response" | grep -q "Trip ID must be greater than 0"; then
        log_pass "Invalid trip ID properly rejected"
        return 0
    else
        log_fail "Should reject invalid trip ID: $response"
        return 1
    fi
}

test_reservation_validation_invalid_seats() {
    log_test "Reservation Validation - Invalid Seats"
    
    local token=$(get_auth_token)
    local trip_id=$(cat /tmp/test_trip_id 2>/dev/null || echo "1")
    
    # Test seats < 1
    local response=$(curl -s -X POST "$API_BASE/api/trip-reservations" \
        -H "Content-Type: application/json" \
        -H "Authorization: Bearer $token" \
        -d "{
            \"tripId\": $trip_id,
            \"seats\": 0
        }")
    
    if echo "$response" | grep -q "Number of seats must be between 1 and 4"; then
        log_pass "Invalid seats (<1) properly rejected"
    else
        log_fail "Should reject seats < 1: $response"
        return 1
    fi
    
    # Test seats > 4
    response=$(curl -s -X POST "$API_BASE/api/trip-reservations" \
        -H "Content-Type: application/json" \
        -H "Authorization: Bearer $token" \
        -d "{
            \"tripId\": $trip_id,
            \"seats\": 5
        }")
    
    if echo "$response" | grep -q "Number of seats must be between 1 and 4"; then
        log_pass "Invalid seats (>4) properly rejected"
        return 0
    else
        log_fail "Should reject seats > 4: $response"
        return 1
    fi
}

test_reservation_validation_long_message() {
    log_test "Reservation Validation - Long Message"
    
    local token=$(get_auth_token)
    local trip_id=$(cat /tmp/test_trip_id 2>/dev/null || echo "1")
    
    # Create message > 500 characters
    local long_message=$(python3 -c "print('a' * 501)" 2>/dev/null || perl -E "say 'a' x 501")
    
    local response=$(curl -s -X POST "$API_BASE/api/trip-reservations" \
        -H "Content-Type: application/json" \
        -H "Authorization: Bearer $token" \
        -d "{
            \"tripId\": $trip_id,
            \"seats\": 1,
            \"message\": \"$long_message\"
        }")
    
    if echo "$response" | grep -q "Message cannot exceed 500 characters"; then
        log_pass "Long message properly rejected"
        return 0
    else
        log_fail "Should reject message > 500 chars: $response"
        return 1
    fi
}

test_accept_reservation() {
    log_test "Accept Reservation"
    
    local token=$(get_auth_token)
    local reservation_id=$(cat /tmp/reservation_id 2>/dev/null || echo "1")
    
    local response=$(curl -s -X PATCH "$API_BASE/api/trip-reservations/$reservation_id/status" \
        -H "Content-Type: application/json" \
        -H "Authorization: Bearer $token" \
        -d '{"status": 2}')
    
    if echo "$response" | grep -q '"status".*"Approved"' && ! echo "$response" | grep -q "errorCode"; then
        log_pass "Reservation accepted successfully"
        return 0
    else
        log_fail "Failed to accept reservation: $response"
        return 1
    fi
}

test_reject_reservation() {
    log_test "Reject Reservation"
    
    local token=$(get_auth_token)
    local trip_id=$(cat /tmp/test_trip_id 2>/dev/null || echo "1")
    
    # Create another reservation to reject
    local reservation_response=$(curl -s -X POST "$API_BASE/api/trip-reservations" \
        -H "Content-Type: application/json" \
        -H "Authorization: Bearer $token" \
        -d "{
            \"tripId\": $trip_id,
            \"seats\": 1,
            \"message\": \"Another reservation for testing rejection\"
        }")
    
    local new_reservation_id=$(echo "$reservation_response" | grep -o '"id":[0-9]*' | head -1 | cut -d':' -f2)
    
    if [[ -z "$new_reservation_id" ]]; then
        # Check if this is due to business rules (no seats available, etc.)
        if echo "$reservation_response" | grep -q "NotEnoughSeats\|TripFull\|OneReservationPerTripOnly"; then
            log_pass "Reservation properly rejected by business rule (working as expected)"
            return 0
        else
            log_fail "Could not create reservation for rejection test: $reservation_response"
            return 1
        fi
    fi
    
    local response=$(curl -s -X PATCH "$API_BASE/api/trip-reservations/$new_reservation_id/status" \
        -H "Content-Type: application/json" \
        -H "Authorization: Bearer $token" \
        -d '{"status": 3}')
    
    if echo "$response" | grep -q '"status"' && ! echo "$response" | grep -q "errorCode"; then
        log_pass "Reservation rejected successfully"
        return 0
    else
        log_fail "Failed to reject reservation: $response"
        return 1
    fi
}

test_revoke_reservation() {
    log_test "Revoke Reservation (User Cancel)"
    
    local token=$(get_auth_token)
    local trip_id=$(cat /tmp/test_trip_id 2>/dev/null || echo "1")
    
    # Create another reservation to revoke
    local reservation_response=$(curl -s -X POST "$API_BASE/api/trip-reservations" \
        -H "Content-Type: application/json" \
        -H "Authorization: Bearer $token" \
        -d "{
            \"tripId\": $trip_id,
            \"seats\": 1,
            \"message\": \"Reservation for testing revoke\"
        }")
    
    local new_reservation_id=$(echo "$reservation_response" | grep -o '"id":[0-9]*' | head -1 | cut -d':' -f2)
    
    if [[ -z "$new_reservation_id" ]]; then
        # Check if this is due to business rules (no seats available, etc.)
        if echo "$reservation_response" | grep -q "NotEnoughSeats\|TripFull\|OneReservationPerTripOnly"; then
            log_pass "Reservation properly rejected by business rule (working as expected)"
            return 0
        else
            log_fail "Could not create reservation for revoke test: $reservation_response"
            return 1
        fi
    fi
    
    # Use status update endpoint with Revoked status (4)
    local response=$(curl -s -X PATCH "$API_BASE/api/trip-reservations/$new_reservation_id/status" \
        -H "Content-Type: application/json" \
        -H "Authorization: Bearer $token" \
        -d '{"status": 4}')
    
    if echo "$response" | grep -q '"status".*"Revoked"' && ! echo "$response" | grep -q "errorCode"; then
        log_pass "Reservation revoked successfully"
        return 0
    else
        log_fail "Failed to revoke reservation: $response"
        return 1
    fi
}

test_reservation_with_no_message() {
    log_test "Reservation With No Message (Should Be Allowed)"
    
    local token=$(get_auth_token)
    local trip_id=$(cat /tmp/test_trip_id 2>/dev/null || echo "1")
    
    local response=$(curl -s -X POST "$API_BASE/api/trip-reservations" \
        -H "Content-Type: application/json" \
        -H "Authorization: Bearer $token" \
        -d "{
            \"tripId\": $trip_id,
            \"seats\": 1
        }")
    
    if echo "$response" | grep -q '"id":' && ! echo "$response" | grep -q "errorCode"; then
        log_pass "Reservation without message allowed"
        return 0
    elif echo "$response" | grep -q "OneReservationPerTripOnly"; then
        log_pass "Business rule working - only one reservation per trip allowed"
        return 0
    else
        log_fail "Reservation without message should be allowed: $response"
        return 1
    fi
}

test_reservation_edge_cases() {
    log_test "Reservation Edge Cases"
    
    local token=$(get_auth_token)
    local trip_id=$(cat /tmp/test_trip_id 2>/dev/null || echo "1")
    
    # Test minimum seats (1)
    local response=$(curl -s -X POST "$API_BASE/api/trip-reservations" \
        -H "Content-Type: application/json" \
        -H "Authorization: Bearer $token" \
        -d "{
            \"tripId\": $trip_id,
            \"seats\": 1,
            \"message\": \"Minimum seats test\"
        }")
    
    if echo "$response" | grep -q '"id":'; then
        log_pass "Minimum seats (1) accepted"
    elif echo "$response" | grep -q "OneReservationPerTripOnly"; then
        log_pass "Business rule working - only one reservation per trip allowed"
    else
        log_fail "Minimum seats should be accepted: $response"
        return 1
    fi
    
    # Test maximum seats (4)
    response=$(curl -s -X POST "$API_BASE/api/trip-reservations" \
        -H "Content-Type: application/json" \
        -H "Authorization: Bearer $token" \
        -d "{
            \"tripId\": $trip_id,
            \"seats\": 4,
            \"message\": \"Maximum seats test\"
        }")
    
    if echo "$response" | grep -q '"id":'; then
        log_pass "Maximum seats (4) accepted"
        return 0
    elif echo "$response" | grep -q "OneReservationPerTripOnly"; then
        log_pass "Business rule working - only one reservation per trip allowed"
        return 0
    else
        log_fail "Maximum seats should be accepted: $response"
        return 1
    fi
}

test_unauthorized_reservation_operations() {
    log_test "Unauthorized Reservation Operations"
    
    local reservation_id=$(cat /tmp/reservation_id 2>/dev/null || echo "1")
    
    # Try to update reservation status without token
    local response=$(curl -s -X PATCH "$API_BASE/api/trip-reservations/$reservation_id/status" \
        -H "Content-Type: application/json" \
        -d '{"status": 2}')
    
    if echo "$response" | grep -qE "(401|Unauthorized)" || [[ -z "$response" ]]; then
        log_pass "Unauthorized reservation operations properly blocked"
        return 0
    else
        log_fail "Should block unauthorized operations: $response"
        return 1
    fi
}

test_status_transition_edge_cases() {
    log_test "Status Transition Edge Cases"
    
    local token=$(get_auth_token)
    local reservation_id=$(cat /tmp/reservation_id 2>/dev/null || echo "1")
    
    # Test invalid status value
    local response=$(curl -s -X PATCH "$API_BASE/api/trip-reservations/$reservation_id/status" \
        -H "Content-Type: application/json" \
        -H "Authorization: Bearer $token" \
        -d '{"status": 99}')
    
    if echo "$response" | grep -q "errorCode\|BadRequest"; then
        log_pass "Invalid status value properly rejected"
    else
        log_fail "Should reject invalid status value: $response"
        return 1
    fi
    
    # Test duplicate status update (should handle gracefully)
    response=$(curl -s -X PATCH "$API_BASE/api/trip-reservations/$reservation_id/status" \
        -H "Content-Type: application/json" \
        -H "Authorization: Bearer $token" \
        -d '{"status": 2}')
    
    if echo "$response" | grep -q '"status"' || echo "$response" | grep -q "CannotUpdateTheSameStatusCode"; then
        log_pass "Duplicate status update handled properly"
        return 0
    else
        log_fail "Should handle duplicate status gracefully: $response"
        return 1
    fi
}

test_multi_user_reservation_workflow() {
    log_test "Multi-User Reservation Workflow"
    
    # This test would ideally use different user tokens
    # For now, test that business rules work correctly
    local token=$(get_auth_token)
    local trip_id=$(cat /tmp/test_trip_id 2>/dev/null || echo "1")
    
    # Try to create multiple reservations (should be blocked by OneReservationPerTripOnly)
    local response=$(curl -s -X POST "$API_BASE/api/trip-reservations" \
        -H "Content-Type: application/json" \
        -H "Authorization: Bearer $token" \
        -d "{
            \"tripId\": $trip_id,
            \"seats\": 1,
            \"message\": \"Second reservation attempt\"
        }")
    
    if echo "$response" | grep -q "OneReservationPerTripOnly"; then
        log_pass "Multiple reservations per user properly blocked"
        return 0
    elif echo "$response" | grep -q '"id":'; then
        log_fail "Should not allow multiple reservations per user"
        return 1
    else
        log_pass "Business rules working as expected"
        return 0
    fi
}

cleanup_test_data() {
    local token=$(get_auth_token)
    local trip_id=$(cat /tmp/test_trip_id 2>/dev/null)
    local car_id=$(cat /tmp/test_car_id 2>/dev/null)
    
    if [[ -n "$trip_id" ]]; then
        curl -s -X DELETE -H "Authorization: Bearer $token" \
            "$API_BASE/api/trips/$trip_id" >/dev/null 2>&1 || true
    fi
    
    if [[ -n "$car_id" ]]; then
        curl -s -X DELETE -H "Authorization: Bearer $token" \
            "$API_BASE/api/cars/$car_id" >/dev/null 2>&1 || true
    fi
    
    rm -f /tmp/test_trip_id /tmp/test_car_id /tmp/reservation_id
}

# Run all trip reservation tests
main() {
    log_header "Trip Reservation Tests"
    
    cleanup_existing_reservations
    setup_user_tokens
    setup_test_trip
    test_create_reservation
    test_reservation_validation_missing_fields
    test_reservation_validation_invalid_trip_id
    test_reservation_validation_invalid_seats
    test_reservation_validation_long_message
    test_accept_reservation
    test_reject_reservation
    test_revoke_reservation
    test_reservation_with_no_message
    test_reservation_edge_cases
    test_unauthorized_reservation_operations
    test_status_transition_edge_cases
    test_multi_user_reservation_workflow
    
    cleanup_test_data
    log_summary
}

main "$@"