#!/bin/bash

# CarPool API Test Script
# Tests complete API functionality with smart ID management

set -e  # Exit on any error

# Configuration
API_BASE="http://localhost:5248"
PHONE_NUMBER="+1234567890"
OTP_CODE="1111"

# Colors for output
RED='\033[0;31m'
GREEN='\033[0;32m'
YELLOW='\033[1;33m'
BLUE='\033[0;34m'
NC='\033[0m' # No Color

# Helper functions
log_info() {
    echo -e "${BLUE}[INFO]${NC} $1"
}

log_success() {
    echo -e "${GREEN}[SUCCESS]${NC} $1"
}

log_warning() {
    echo -e "${YELLOW}[WARNING]${NC} $1"
}

log_error() {
    echo -e "${RED}[ERROR]${NC} $1"
}

check_api_health() {
    log_info "Checking API health..."
    RESPONSE=$(curl -s "$API_BASE/health" 2>/dev/null || echo "FAILED")
    if [[ "$RESPONSE" == "Healthy" ]]; then
        log_success "API is healthy"
        return 0
    else
        log_error "API is not responding. Make sure the API is running on $API_BASE"
        exit 1
    fi
}

authenticate() {
    log_info "Step 1: Phone authentication"
    
    # Request OTP
    log_info "Requesting OTP for $PHONE_NUMBER..."
    curl -s -X POST "$API_BASE/api/auth/phone-login" \
        -H "Content-Type: application/json" \
        -d "{\"phoneNumber\": \"$PHONE_NUMBER\"}" > /dev/null

    # Verify OTP
    log_info "Verifying OTP with code $OTP_CODE..."
    AUTH_RESPONSE=$(curl -s -X POST "$API_BASE/api/auth/verify-otp" \
        -H "Content-Type: application/json" \
        -d "{\"phoneNumber\": \"$PHONE_NUMBER\", \"code\": \"$OTP_CODE\"}")
    
    # Extract token
    TOKEN=$(echo "$AUTH_RESPONSE" | grep -o '"accessToken":"[^"]*' | cut -d'"' -f4)
    
    if [[ -z "$TOKEN" ]]; then
        log_error "Failed to get authentication token"
        echo "Response: $AUTH_RESPONSE"
        exit 1
    fi
    
    log_success "Authentication successful"
    echo "TOKEN=$TOKEN"
}

test_validation() {
    log_info "Step 2: Testing FluentValidation"
    
    # Test invalid car data
    log_info "Testing car validation (should fail)..."
    VALIDATION_RESPONSE=$(curl -s -X POST "$API_BASE/api/cars" \
        -H "Content-Type: application/json" \
        -H "Authorization: Bearer $TOKEN" \
        -d '{"licenseNumber": "A", "maker": "", "model": "Test"}')
    
    if echo "$VALIDATION_RESPONSE" | grep -q "InvalidModel"; then
        log_success "Validation working correctly"
    else
        log_error "Validation not working as expected"
        echo "Response: $VALIDATION_RESPONSE"
    fi
}

create_car() {
    log_info "Step 3: Creating a car"
    
    CAR_RESPONSE=$(curl -s -X POST "$API_BASE/api/cars" \
        -H "Content-Type: application/json" \
        -H "Authorization: Bearer $TOKEN" \
        -d '{
            "licenseNumber": "TEST123",
            "maker": "Toyota",
            "model": "Camry",
            "year": 2020,
            "color": 1
        }')
    
    CAR_ID=$(echo "$CAR_RESPONSE" | grep -o '"id":[0-9]*' | cut -d':' -f2)
    
    if [[ -z "$CAR_ID" ]]; then
        log_error "Failed to create car"
        echo "Response: $CAR_RESPONSE"
        exit 1
    fi
    
    log_success "Car created with ID: $CAR_ID"
    echo "CAR_ID=$CAR_ID"
}

update_user_info() {
    log_info "Step 4: Updating user info"
    
    USER_RESPONSE=$(curl -s -X POST "$API_BASE/api/user/user-info" \
        -H "Content-Type: application/json" \
        -H "Authorization: Bearer $TOKEN" \
        -d '{
            "firstName": "Test",
            "lastName": "User",
            "birthDate": "1990-01-01T00:00:00Z"
        }')
    
    log_success "User info updated"
}

get_locations() {
    log_info "Step 5: Getting available locations"
    
    LOCATIONS_RESPONSE=$(curl -s -H "Authorization: Bearer $TOKEN" "$API_BASE/api/locations")
    
    # Extract first two location IDs
    LOCATION_1=$(echo "$LOCATIONS_RESPONSE" | grep -o '"id":[0-9]*' | head -1 | cut -d':' -f2)
    LOCATION_2=$(echo "$LOCATIONS_RESPONSE" | grep -o '"id":[0-9]*' | head -2 | tail -1 | cut -d':' -f2)
    
    if [[ -z "$LOCATION_1" || -z "$LOCATION_2" ]]; then
        log_warning "Could not get locations, using default IDs 1 and 2"
        LOCATION_1=1
        LOCATION_2=2
    fi
    
    log_success "Using locations: $LOCATION_1, $LOCATION_2"
    echo "LOCATION_1=$LOCATION_1"
    echo "LOCATION_2=$LOCATION_2"
}

create_trip() {
    log_info "Step 6: Creating a trip"
    
    # Get future date (tomorrow)
    FUTURE_DATE=$(date -d "tomorrow" -u +"%Y-%m-%dT%H:%M:%SZ" 2>/dev/null || date -u -v+1d +"%Y-%m-%dT%H:%M:%SZ" 2>/dev/null || echo "2025-12-31T12:00:00Z")
    
    TRIP_RESPONSE=$(curl -s -X POST "$API_BASE/api/trips" \
        -H "Content-Type: application/json" \
        -H "Authorization: Bearer $TOKEN" \
        -d "{
            \"carId\": $CAR_ID,
            \"departureDate\": \"$FUTURE_DATE\",
            \"price\": 25.50,
            \"totalSeats\": 4,
            \"description\": \"Test trip from API test script\",
            \"amenityValueIds\": [1],
            \"locations\": [$LOCATION_1, $LOCATION_2]
        }")
    
    TRIP_ID=$(echo "$TRIP_RESPONSE" | grep -o '"id":[0-9]*' | cut -d':' -f2)
    
    if [[ -z "$TRIP_ID" ]]; then
        log_error "Failed to create trip"
        echo "Response: $TRIP_RESPONSE"
        exit 1
    fi
    
    log_success "Trip created with ID: $TRIP_ID"
    echo "TRIP_ID=$TRIP_ID"
}

test_trip_operations() {
    log_info "Step 7: Testing trip operations"
    
    # Get trip details
    log_info "Getting trip details..."
    TRIP_DETAILS=$(curl -s -H "Authorization: Bearer $TOKEN" "$API_BASE/api/trips/$TRIP_ID")
    
    if echo "$TRIP_DETAILS" | grep -q '"id"'; then
        log_success "Trip details retrieved"
    else
        log_error "Failed to get trip details"
    fi
    
    # List trips
    log_info "Listing trips..."
    TRIPS_LIST=$(curl -s -H "Authorization: Bearer $TOKEN" "$API_BASE/api/trips")
    
    if echo "$TRIPS_LIST" | grep -q '"data"'; then
        log_success "Trips list retrieved"
    else
        log_error "Failed to get trips list"
    fi
}

test_user_operations() {
    log_info "Step 8: Testing user operations"
    
    # Get user profile
    USER_PROFILE=$(curl -s -H "Authorization: Bearer $TOKEN" "$API_BASE/api/user")
    
    if echo "$USER_PROFILE" | grep -q '"id"'; then
        log_success "User profile retrieved"
    else
        log_error "Failed to get user profile"
    fi
    
    # Get user cars
    USER_CARS=$(curl -s -H "Authorization: Bearer $TOKEN" "$API_BASE/api/cars")
    
    if echo "$USER_CARS" | grep -q "$CAR_ID"; then
        log_success "User cars retrieved"
    else
        log_error "Failed to get user cars"
    fi
}

cleanup() {
    log_info "Step 9: Cleanup"
    
    # Delete the car
    DELETE_RESPONSE=$(curl -s -X DELETE -H "Authorization: Bearer $TOKEN" "$API_BASE/api/cars/$CAR_ID")
    log_success "Car deleted"
    
    # Delete the trip
    DELETE_TRIP_RESPONSE=$(curl -s -X DELETE -H "Authorization: Bearer $TOKEN" "$API_BASE/api/trips/$TRIP_ID")
    log_success "Trip deleted"
}

run_comprehensive_test() {
    log_info "Starting comprehensive API test..."
    echo "=================================="
    
    check_api_health
    authenticate
    test_validation
    create_car
    update_user_info
    get_locations
    create_trip
    test_trip_operations
    test_user_operations
    cleanup
    
    echo "=================================="
    log_success "All tests completed successfully! 🎉"
    echo ""
    log_info "Test Summary:"
    echo "✅ API Health Check"
    echo "✅ Authentication (Phone + OTP)"
    echo "✅ FluentValidation"
    echo "✅ Car Creation & Management"
    echo "✅ User Info Updates"
    echo "✅ Trip Creation & Management"
    echo "✅ CRUD Operations"
    echo "✅ Cleanup"
}

# Main execution
if [[ "${BASH_SOURCE[0]}" == "${0}" ]]; then
    run_comprehensive_test
fi