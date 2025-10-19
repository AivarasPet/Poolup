#!/bin/bash

# User Tests
# Tests user-related endpoints including user preview

set -e

API_BASE="http://localhost:5248"
PHONE_NUMBER_1="+1234567890"
PHONE_NUMBER_2="+1234567891"
OTP_CODE="1111"

source "$(dirname "$0")/test_helpers.sh"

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
    
    # Store tokens for tests
    echo "$user1_token" > /tmp/api_test_user1_token
    echo "$user2_token" > /tmp/api_test_user2_token
}

get_user_id() {
    local token="$1"
    # Extract user ID directly from JWT token payload (much simpler than API call)
    local payload=$(echo "$token" | cut -d'.' -f2)
    # Add padding if needed for base64 decode
    local padded_payload="$payload"
    case $((${#payload} % 4)) in
        2) padded_payload="${payload}==" ;;
        3) padded_payload="${payload}=" ;;
    esac
    echo "$padded_payload" | base64 -d 2>/dev/null | grep -o '"userId":"[^"]*' | cut -d'"' -f4

}

test_user_preview_own_user() {
    log_test "User Preview - Own User"
    
    local token=$(cat /tmp/api_test_user1_token 2>/dev/null || echo "")
    if [[ -z "$token" ]]; then
        log_fail "No user token available"
        return 1
    fi
    
    local user_id=$(get_user_id "$token")
    if [[ -z "$user_id" ]]; then
        log_fail "Could not get user ID"
        return 1
    fi
    
    local response=$(curl -s -H "Authorization: Bearer $token" "$API_BASE/api/users/$user_id")
    
    # Check if response contains expected fields
    if ! echo "$response" | grep -q '"id":' || \
       ! echo "$response" | grep -q '"info":' || \
       ! echo "$response" | grep -q '"rating":'; then
        log_fail "Missing required fields in response: $response"
        return 1
    fi
    
    # Check that user ID matches
    local returned_id=$(echo "$response" | grep -o '"id":[0-9]*' | cut -d':' -f2)
    if [[ "$returned_id" != "$user_id" ]]; then
        log_fail "Returned user ID ($returned_id) doesn't match requested ($user_id)"
        return 1
    fi
    
    log_pass "User preview for own user successful"
    return 0
}

test_user_preview_other_user() {
    log_test "User Preview - Other User"
    
    local user1_token=$(cat /tmp/api_test_user1_token 2>/dev/null || echo "")
    local user2_token=$(cat /tmp/api_test_user2_token 2>/dev/null || echo "")
    
    if [[ -z "$user1_token" ]] || [[ -z "$user2_token" ]]; then
        log_fail "User tokens not available"
        return 1
    fi
    
    # Get user2's ID
    local user2_id=$(get_user_id "$user2_token")
    if [[ -z "$user2_id" ]]; then
        log_fail "Could not get user2 ID"
        return 1
    fi
    
    # Use user1's token to get user2's preview
    local response=$(curl -s -H "Authorization: Bearer $user1_token" "$API_BASE/api/users/$user2_id")
    
    # Check if response contains expected fields
    if ! echo "$response" | grep -q '"id":' || \
       ! echo "$response" | grep -q '"info":' || \
       ! echo "$response" | grep -q '"rating":'; then
        log_fail "Missing required fields in response: $response"
        return 1
    fi
    
    # Check that user ID matches user2
    local returned_id=$(echo "$response" | grep -o '"id":[0-9]*' | cut -d':' -f2)
    if [[ "$returned_id" != "$user2_id" ]]; then
        log_fail "Returned user ID ($returned_id) doesn't match requested ($user2_id)"
        return 1
    fi
    
    log_pass "User preview for other user successful"
    return 0
}

test_user_preview_nonexistent() {
    log_test "User Preview - Nonexistent User"
    
    local token=$(cat /tmp/api_test_user1_token 2>/dev/null || echo "")
    if [[ -z "$token" ]]; then
        log_fail "No user token available"
        return 1
    fi
    
    local nonexistent_id=999999
    local response=$(curl -s -H "Authorization: Bearer $token" "$API_BASE/api/users/$nonexistent_id")
    
    if ! echo "$response" | grep -q "UserNotFound"; then
        log_fail "Should return UserNotFound error: $response"
        return 1
    fi
    
    log_pass "Nonexistent user properly rejected"
    return 0
}

test_user_preview_no_auth() {
    log_test "User Preview - No Authentication"
    
    local user_id=1
    local status_code=$(curl -s -o /dev/null -w "%{http_code}" "$API_BASE/api/users/$user_id")
    
    if [[ "$status_code" != "401" ]]; then
        log_fail "Should return 401 Unauthorized, got: $status_code"
        return 1
    fi
    
    log_pass "Unauthenticated request properly rejected"
    return 0
}

test_user_preview_invalid_token() {
    log_test "User Preview - Invalid Token"
    
    local user_id=1
    local status_code=$(curl -s -o /dev/null -w "%{http_code}" \
        -H "Authorization: Bearer invalid_token_123" \
        "$API_BASE/api/users/$user_id")
    
    if [[ "$status_code" != "401" ]]; then
        log_fail "Should return 401 Unauthorized, got: $status_code"
        return 1
    fi
    
    log_pass "Invalid token properly rejected"
    return 0
}

test_user_info_structure() {
    log_test "User Info Structure Validation"
    
    local token=$(cat /tmp/api_test_user1_token 2>/dev/null || echo "")
    if [[ -z "$token" ]]; then
        log_fail "No user token available"
        return 1
    fi
    
    local user_id=$(get_user_id "$token")
    local response=$(curl -s -H "Authorization: Bearer $token" "$API_BASE/api/users/$user_id")
    
    # Check info structure - users should have valid firstName and lastName
    if ! echo "$response" | grep -q '"firstName":' || \
       ! echo "$response" | grep -q '"lastName":'; then
        log_fail "User should have firstName and lastName fields: $response"
        return 1
    fi
    
    # Check rating structure - should have average and count fields
    if ! echo "$response" | grep -q '"average":' || \
       ! echo "$response" | grep -q '"count":'; then
        log_fail "User should have rating average and count fields: $response"
        return 1
    fi
    
    log_pass "User info structure is correct"
    return 0
}

test_user_trip_history() {
    log_test "User Trip History"
    
    local token=$(cat /tmp/api_test_user1_token 2>/dev/null || echo "")
    if [[ -z "$token" ]]; then
        log_fail "No user token available"
        return 1
    fi
    
    local user_id=$(get_user_id "$token")
    if [[ -z "$user_id" ]]; then
        log_fail "Could not get user ID"
        return 1
    fi
    
    local response=$(curl -s -H "Authorization: Bearer $token" "$API_BASE/api/users/$user_id/trip-history")
    
    # Check if response contains expected paged structure
    if ! echo "$response" | grep -q '"items":' || \
       ! echo "$response" | grep -q '"totalCount":' || \
       ! echo "$response" | grep -q '"currentPage":' || \
       ! echo "$response" | grep -q '"pageSize":'; then
        log_fail "Missing paged response fields: $response"
        return 1
    fi
    
    # Verify the response contains a valid totalCount (any number)
    if ! echo "$response" | grep -q '"totalCount":[0-9]*'; then
        log_fail "Response missing valid totalCount: $response"
        return 1
    fi
    
    log_pass "User trip history endpoint working correctly"
    return 0
}

test_user_trip_history_nonexistent() {
    log_test "User Trip History - Nonexistent User"
    
    local token=$(cat /tmp/api_test_user1_token 2>/dev/null || echo "")
    if [[ -z "$token" ]]; then
        log_fail "No user token available"
        return 1
    fi
    
    local nonexistent_id=999999
    local response=$(curl -s -H "Authorization: Bearer $token" "$API_BASE/api/users/$nonexistent_id/trip-history")
    
    if ! echo "$response" | grep -q "UserNotFound"; then
        log_fail "Should return UserNotFound error: $response"
        return 1
    fi
    
    log_pass "Nonexistent user trip history properly rejected"
    return 0
}

test_user_trip_history_invalid_page_size() {
    log_test "User Trip History - Invalid Page Size"
    
    local token=$(cat /tmp/api_test_user1_token 2>/dev/null || echo "")
    if [[ -z "$token" ]]; then
        log_fail "No user token available"
        return 1
    fi
    
    local user_id=$(get_user_id "$token")
    local response=$(curl -s -H "Authorization: Bearer $token" "$API_BASE/api/users/$user_id/trip-history?pageSize=5")
    
    if ! echo "$response" | grep -q "InvalidModel"; then
        log_fail "Should reject invalid page size: $response"
        return 1
    fi
    
    log_pass "Invalid page size properly rejected"
    return 0
}

test_user_reviews_endpoint() {
    log_test "User Reviews Endpoint"
    
    local token=$(cat /tmp/api_test_user1_token 2>/dev/null || echo "")
    if [[ -z "$token" ]]; then
        log_fail "No user token available"
        return 1
    fi
    
    local user_id=$(get_user_id "$token")
    if [[ -z "$user_id" ]]; then
        log_fail "Could not get user ID"
        return 1
    fi
    
    local response=$(curl -s -H "Authorization: Bearer $token" "$API_BASE/api/user-reviews/by-user/$user_id")
    
    # Should be an array (check if starts with [ and ends with ])
    if ! echo "$response" | grep -q '^\[.*\]$'; then
        log_fail "Response should be an array: $response"
        return 1
    fi
    
    log_pass "User reviews endpoint working correctly"
    return 0
}

test_user_reviews_nonexistent() {
    log_test "User Reviews - Nonexistent User"
    
    local token=$(cat /tmp/api_test_user1_token 2>/dev/null || echo "")
    if [[ -z "$token" ]]; then
        log_fail "No user token available"
        return 1
    fi
    
    local nonexistent_id=999999
    local response=$(curl -s -H "Authorization: Bearer $token" "$API_BASE/api/user-reviews/by-user/$nonexistent_id")
    
    if ! echo "$response" | grep -q '^\[.*\]$'; then
        log_fail "Should return empty array: $response"
        return 1
    fi
    
    log_pass "Nonexistent user reviews returns empty array"
    return 0
}

test_new_endpoints_no_auth() {
    log_test "New Endpoints - No Authentication"
    
    local user_id=1
    
    # Test trip history without auth
    local trip_history_status=$(curl -s -o /dev/null -w "%{http_code}" "$API_BASE/api/users/$user_id/trip-history")
    if [[ "$trip_history_status" != "401" ]]; then
        log_fail "Trip history should return 401 Unauthorized, got: $trip_history_status"
        return 1
    fi
    
    # Test reviews without auth - this endpoint is public (AllowAnonymous)
    local reviews_status=$(curl -s -o /dev/null -w "%{http_code}" "$API_BASE/api/user-reviews/by-user/$user_id")
    if [[ "$reviews_status" != "200" ]]; then
        log_fail "Reviews should return 200 OK (public endpoint), got: $reviews_status"
        return 1
    fi
    
    log_pass "Unauthenticated requests properly rejected for new endpoints"
    return 0
}

# Run all user tests
main() {
    log_header "User Tests"
    
    setup_user_tokens
    
    test_user_preview_own_user
    test_user_preview_other_user
    test_user_preview_nonexistent
    test_user_preview_no_auth
    test_user_preview_invalid_token
    test_user_info_structure
    test_user_trip_history
    test_user_trip_history_nonexistent
    test_user_trip_history_invalid_page_size
    test_user_reviews_endpoint
    test_user_reviews_nonexistent
    test_new_endpoints_no_auth
    
    log_summary
}

main "$@"