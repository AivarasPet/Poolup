#!/bin/bash

# Reservation Expiration Integration Tests
# Tests expiration of reservations when users/trips are deleted

set -e

source "$(dirname "$0")/test_helpers.sh"

PHONE_PASSENGER="+37061111111"
PHONE_DRIVER="+37061111112"
OTP_CODE="1111"

cleanup() {
    log_info "Cleaning up test data..."
    timeout 5 docker exec poolup-postgres-1 psql -U test_user -d carpool -c "
        DELETE FROM active_trip_reservation;
        DELETE FROM active_trip;
        DELETE FROM car;
    " 2>/dev/null || true
}

get_user_token() {
    local phone=$1
    curl -s -X POST "$API_BASE/api/auth/otp" \
        -H "Content-Type: application/json" \
        -d "{\"phoneNumber\": \"$phone\"}" >/dev/null

    local response=$(curl -s -X PUT "$API_BASE/api/auth/otp" \
        -H "Content-Type: application/json" \
        -d "{\"phoneNumber\": \"$phone\", \"code\": \"$OTP_CODE\"}")

    echo "$response" | grep -o '"accessToken":"[^"]*' | cut -d'"' -f4
}

get_user_id_from_token() {
    local token=$1
    # Decode JWT payload (base64 decode the middle part)
    local payload=$(echo "$token" | cut -d'.' -f2)
    # Add padding if needed
    local padded_payload="${payload}$(printf '=%.0s' {1..4})"
    echo "$padded_payload" | base64 -d 2>/dev/null | grep -o '"userId":"[0-9]*' | cut -d'"' -f4
}

create_car() {
    local token=$1
    local response=$(curl -s -X POST "$API_BASE/api/cars" \
        -H "Content-Type: application/json" \
        -H "Authorization: Bearer $token" \
        -d '{
            "licenseNumber": "EXPTEST123",
            "maker": "Toyota",
            "model": "Camry",
            "year": 2020,
            "color": 2
        }')

    local car_id=$(echo "$response" | grep -o '"id":[0-9]*' | head -1 | cut -d':' -f2)
    if [[ -z "$car_id" ]]; then
        echo "Car creation response: $response" >&2
    fi
    echo "$car_id"
}

create_trip() {
    local token=$1
    local car_id=$2
    local departure_date=$(date -u -d "+1 day" '+%Y-%m-%dT%H:%M:%SZ' 2>/dev/null || date -u -v+1d '+%Y-%m-%dT%H:%M:%SZ' 2>/dev/null || echo "2025-12-31T12:00:00Z")

    local response=$(curl -s -X POST "$API_BASE/api/trips" \
        -H "Content-Type: application/json" \
        -H "Authorization: Bearer $token" \
        -d "{
            \"carId\": $car_id,
            \"departureDate\": \"$departure_date\",
            \"price\": 15.50,
            \"totalSeats\": 3,
            \"description\": \"Test trip for expiration\",
            \"amenities\": [\"Music\"],
            \"locations\": [1, 2]
        }")

    local trip_id=$(echo "$response" | grep -o '"id":[0-9]*' | head -1 | cut -d':' -f2)
    if [[ -z "$trip_id" ]]; then
        echo "Trip creation response: $response" >&2
    fi
    echo "$trip_id"
}

create_reservation() {
    local token=$1
    local trip_id=$2

    local response=$(curl -s -X POST "$API_BASE/api/trip-reservations" \
        -H "Content-Type: application/json" \
        -H "Authorization: Bearer $token" \
        -d "{
            \"tripId\": $trip_id,
            \"seats\": 1
        }")

    local reservation_id=$(echo "$response" | grep -o '"id":[0-9]*' | head -1 | cut -d':' -f2)
    if [[ -z "$reservation_id" ]]; then
        echo "Reservation creation response: $response" >&2
    fi
    echo "$reservation_id"
}

get_reservation() {
    local token=$1
    local trip_id=$2

    curl -s -X GET "$API_BASE/api/trip-reservations/by-trip/$trip_id" \
        -H "Authorization: Bearer $token"
}

delete_user() {
    local token=$1
    curl -s -X DELETE "$API_BASE/api/users" \
        -H "Authorization: Bearer $token"
}

delete_trip() {
    local token=$1
    local trip_id=$2
    curl -s -X DELETE "$API_BASE/api/trips/$trip_id" \
        -H "Authorization: Bearer $token"
}

test_passenger_deletion_expires_reservations() {
    log_test "Passenger deletion should expire all their reservations"

    local driver_token=$(get_user_token "$PHONE_DRIVER")
    local passenger_token=$(get_user_token "$PHONE_PASSENGER")
    local passenger_id=$(get_user_id_from_token "$passenger_token")

    # Create trip as driver
    local car_id=$(create_car "$driver_token")
    local trip_id=$(create_trip "$driver_token" "$car_id")
    sleep 1

    # Create reservation as passenger
    local reservation_id=$(create_reservation "$passenger_token" "$trip_id")
    sleep 1

    log_info "Created reservation ID: $reservation_id for trip ID: $trip_id"

    # Verify reservation is pending
    local reservation=$(get_reservation "$passenger_token" "$trip_id")
    if echo "$reservation" | grep -q '"status":"Pending"' || echo "$reservation" | grep -q '"status":0'; then
        log_info "Reservation status confirmed as Pending"
    else
        log_fail "Reservation not found or not pending: $reservation"
        return 1
    fi

    # Delete passenger account
    log_info "Deleting passenger account..."
    delete_user "$passenger_token"
    sleep 2

    # Verify reservation is expired (check in database directly since passenger token is invalid)
    local db_status=$(timeout 5 docker exec poolup-postgres-1 psql -U test_user -d carpool -t -c \
        "SELECT status FROM active_trip_reservation WHERE id = $reservation_id;" 2>/dev/null | tr -d ' \n')

    if [[ "$db_status" == "5" ]]; then
        log_pass "Reservation correctly expired after passenger deletion"
        return 0
    else
        log_fail "Reservation was not expired. Status: $db_status (expected: 5)"
        return 1
    fi
}

test_trip_deletion_expires_all_reservations() {
    log_test "Trip deletion should expire all reservations for that trip"

    local driver_token=$(get_user_token "$PHONE_DRIVER")
    local passenger_token=$(get_user_token "$PHONE_PASSENGER")
    local passenger_id=$(get_user_id_from_token "$passenger_token")

    # Create trip as driver
    local car_id=$(create_car "$driver_token")
    local trip_id=$(create_trip "$driver_token" "$car_id")
    sleep 1

    # Create reservation as passenger
    local reservation_id=$(create_reservation "$passenger_token" "$trip_id")
    sleep 1

    log_info "Created reservation ID: $reservation_id for trip ID: $trip_id"

    # Verify reservation is pending
    local reservation=$(get_reservation "$passenger_token" "$trip_id")
    if echo "$reservation" | grep -q '"status":"Pending"' || echo "$reservation" | grep -q '"status":0'; then
        log_info "Reservation status confirmed as Pending"
    else
        log_fail "Reservation not found or not pending: $reservation"
        return 1
    fi

    # Delete trip
    log_info "Deleting trip..."
    delete_trip "$driver_token" "$trip_id"
    sleep 2

    # Verify reservation is expired OR deleted (check in database directly)
    # When a trip is deleted, the reservation is first expired, then cascade deleted
    local db_status=$(timeout 5 docker exec poolup-postgres-1 psql -U test_user -d carpool -t -c \
        "SELECT status FROM active_trip_reservation WHERE id = $reservation_id;" 2>/dev/null | tr -d ' \n')

    if [[ "$db_status" == "5" ]] || [[ -z "$db_status" ]]; then
        log_pass "Reservation correctly expired/deleted after trip deletion"
        return 0
    else
        log_fail "Reservation was not expired or deleted. Status: $db_status (expected: 5 or deleted)"
        return 1
    fi
}

test_driver_deletion_expires_trip_reservations() {
    log_test "Driver deletion should expire all reservations for their trips"

    local driver_token=$(get_user_token "$PHONE_DRIVER")
    local passenger_token=$(get_user_token "$PHONE_PASSENGER")
    local passenger_id=$(get_user_id_from_token "$passenger_token")

    # Create trip as driver
    local car_id=$(create_car "$driver_token")
    local trip_id=$(create_trip "$driver_token" "$car_id")
    sleep 1

    # Create reservation as passenger
    local reservation_id=$(create_reservation "$passenger_token" "$trip_id")
    sleep 1

    log_info "Created reservation ID: $reservation_id for trip ID: $trip_id"

    # Verify reservation is pending
    local reservation=$(get_reservation "$passenger_token" "$trip_id" "$passenger_id")
    if echo "$reservation" | grep -q '"status":"Pending"' || echo "$reservation" | grep -q '"status":0'; then
        log_info "Reservation status confirmed as Pending"
    else
        log_fail "Reservation not found or not pending: $reservation"
        return 1
    fi

    # Delete driver account
    log_info "Deleting driver account (which should delete trips and expire reservations)..."
    delete_user "$driver_token"
    sleep 2

    # Verify reservation is expired OR deleted (check in database directly)
    # When a driver is deleted, trips are deleted, which cascade deletes reservations after expiring them
    local db_status=$(timeout 5 docker exec poolup-postgres-1 psql -U test_user -d carpool -t -c \
        "SELECT status FROM active_trip_reservation WHERE id = $reservation_id;" 2>/dev/null | tr -d ' \n')

    if [[ "$db_status" == "5" ]] || [[ -z "$db_status" ]]; then
        log_pass "Reservation correctly expired/deleted after driver deletion"
        return 0
    else
        log_fail "Reservation was not expired or deleted. Status: $db_status (expected: 5 or deleted)"
        return 1
    fi
}

# Main test execution
main() {
    log_header "Reservation Expiration Integration Tests"

    cleanup

    test_passenger_deletion_expires_reservations
    cleanup
    sleep 1

    test_trip_deletion_expires_all_reservations
    cleanup
    sleep 1

    test_driver_deletion_expires_trip_reservations
    cleanup

    log_summary
}

main "$@"
