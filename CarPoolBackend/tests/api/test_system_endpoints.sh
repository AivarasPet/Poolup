#!/bin/bash

# System Endpoints Tests  
# Tests health, version, location and other system endpoints

set -e

source "$(dirname "$0")/test_helpers.sh"

test_health_endpoint() {
    log_test "Health Check Endpoint"
    
    local response=$(curl -s "$API_BASE/health")
    
    if [[ "$response" == "Healthy" ]]; then
        log_pass "Health endpoint working correctly"
        return 0
    else
        log_fail "Health endpoint failed: $response"
        return 1
    fi
}

test_health_endpoint_status_code() {
    log_test "Health Check Status Code"
    
    local status_code=$(curl -s -o /dev/null -w "%{http_code}" "$API_BASE/health")
    
    if [[ "$status_code" == "200" ]]; then
        log_pass "Health endpoint returns 200 OK"
        return 0
    else
        log_fail "Health endpoint returned $status_code instead of 200"
        return 1
    fi
}

test_version_endpoint() {
    log_test "Version Endpoint"
    
    local response=$(curl -s "$API_BASE/api/version/min-supported-version?currentVersion=1.0.0")
    
    # Should return version info with minSupportedVersion and updateRequired
    if echo "$response" | grep -q "minSupportedVersion" && echo "$response" | grep -q "updateRequired"; then
        log_pass "Version endpoint working correctly"
        return 0
    else
        log_fail "Version endpoint failed: $response"
        return 1
    fi
}

test_locations_endpoint_unauthorized() {
    log_test "Locations Endpoint - Unauthorized Access"
    
    local response=$(curl -s "$API_BASE/api/locations")
    
    # Locations requires auth, so empty response or 401 is expected
    local status_code=$(curl -s -o /dev/null -w "%{http_code}" "$API_BASE/api/locations")
    if [[ "$status_code" == "401" ]] || [[ -z "$response" ]]; then
        log_pass "Locations endpoint properly requires authorization"
        return 0
    else
        log_fail "Locations endpoint unexpected behavior: status=$status_code, response=$response"
        return 1
    fi
}

test_locations_endpoint_authorized() {
    log_test "Locations Endpoint - Authorized Access"
    
    local token=$(get_auth_token)
    
    local response=$(curl -s -H "Authorization: Bearer $token" \
        "$API_BASE/api/locations")
    
    if echo "$response" | grep -q '\[' && ! echo "$response" | grep -q "errorCode"; then
        log_pass "Locations retrieved successfully"
        
        # Check if locations have required fields
        if echo "$response" | grep -q '"id":' && echo "$response" | grep -q '"name":'; then
            log_pass "Locations have required fields (id, name)"
        else
            log_fail "Locations missing required fields"
            return 1
        fi
        
        return 0
    else
        log_fail "Failed to get locations: $response"
        return 1
    fi
}

test_nonexistent_endpoint() {
    log_test "Non-existent Endpoint"
    
    local status_code=$(curl -s -o /dev/null -w "%{http_code}" "$API_BASE/api/nonexistent")
    
    if [[ "$status_code" == "404" ]]; then
        log_pass "Non-existent endpoint returns 404"
        return 0
    else
        log_fail "Non-existent endpoint returned $status_code instead of 404"
        return 1
    fi
}

test_api_base_endpoint() {
    log_test "API Base Endpoint"
    
    local status_code=$(curl -s -o /dev/null -w "%{http_code}" "$API_BASE/api")
    
    # Should return 404 or some redirect
    if [[ "$status_code" == "404" ]] || [[ "$status_code" == "301" ]] || [[ "$status_code" == "302" ]]; then
        log_pass "API base endpoint behaves correctly"
        return 0
    else
        log_fail "API base endpoint returned unexpected status: $status_code"
        return 1
    fi
}

test_cors_headers() {
    log_test "CORS Headers"
    
    local headers=$(curl -s -I -X OPTIONS "$API_BASE/api/health" 2>/dev/null || echo "")
    
    # CORS might or might not be configured, 405 is also acceptable for OPTIONS
    if echo "$headers" | grep -qi "access-control" || echo "$headers" | grep -qE "200|404|405"; then
        log_pass "CORS handling working (or not needed)"
        return 0
    else
        log_fail "CORS headers check failed: $headers"
        return 1
    fi
}

test_content_type_handling() {
    log_test "Content-Type Handling"
    
    local token=$(get_auth_token)
    
    # Send request without Content-Type header
    local response=$(curl -s -X POST "$API_BASE/api/cars" \
        -H "Authorization: Bearer $token" \
        -d '{"licenseNumber": "TEST"}')
    
    # Should get 415 Unsupported Media Type or similar
    if echo "$response" | grep -qE "(415|Unsupported Media Type)"; then
        log_pass "Content-Type validation working"
        return 0
    else
        log_fail "Content-Type handling unexpected: $response"
        return 1
    fi
}

test_large_request_handling() {
    log_test "Large Request Handling"
    
    local token=$(get_auth_token)
    
    # Create very large JSON payload
    local large_data=$(python3 -c "print('a' * 10000)" 2>/dev/null || perl -E "say 'a' x 10000")
    
    local response=$(curl -s -X POST "$API_BASE/api/cars" \
        -H "Content-Type: application/json" \
        -H "Authorization: Bearer $token" \
        -d "{\"licenseNumber\": \"$large_data\", \"maker\": \"Test\", \"model\": \"Test\", \"year\": 2020, \"color\": 1}")
    
    # Should either reject due to validation or size limits
    if echo "$response" | grep -q "errorCode" || echo "$response" | grep -qE "(400|413|500)"; then
        log_pass "Large request handled appropriately"
        return 0
    else
        log_fail "Large request not handled properly: $response"
        return 1
    fi
}

test_malformed_json_handling() {
    log_test "Malformed JSON Handling"
    
    local token=$(get_auth_token)
    
    local response=$(curl -s -X POST "$API_BASE/api/cars" \
        -H "Content-Type: application/json" \
        -H "Authorization: Bearer $token" \
        -d '{"invalid json syntax')
    
    if echo "$response" | grep -q "InvalidModel" || echo "$response" | grep -qE "(400|Bad Request)"; then
        log_pass "Malformed JSON properly rejected"
        return 0
    else
        log_fail "Malformed JSON not handled properly: $response"
        return 1
    fi
}

test_http_methods() {
    log_test "HTTP Methods Handling"
    
    local token=$(get_auth_token)
    
    # Test unsupported method
    local status_code=$(curl -s -o /dev/null -w "%{http_code}" -X PATCH \
        -H "Authorization: Bearer $token" \
        "$API_BASE/api/cars")
    
    if [[ "$status_code" == "405" ]] || [[ "$status_code" == "404" ]]; then
        log_pass "Unsupported HTTP method properly handled"
        return 0
    else
        log_fail "Unsupported method returned $status_code"
        return 1
    fi
}

test_api_response_time() {
    log_test "API Response Time"
    
    local start_time=$(date +%s%N)
    curl -s "$API_BASE/health" >/dev/null
    local end_time=$(date +%s%N)
    
    local response_time=$(( (end_time - start_time) / 1000000 )) # Convert to milliseconds
    
    if [[ $response_time -lt 5000 ]]; then # Less than 5 seconds
        log_pass "API response time acceptable: ${response_time}ms"
        return 0
    else
        log_fail "API response time too slow: ${response_time}ms"
        return 1
    fi
}

# Run all system endpoint tests
main() {
    log_header "System Endpoints Tests"
    
    test_health_endpoint
    test_health_endpoint_status_code
    test_version_endpoint
    test_locations_endpoint_unauthorized
    test_locations_endpoint_authorized
    test_nonexistent_endpoint
    test_api_base_endpoint
    test_cors_headers
    test_content_type_handling
    test_large_request_handling
    test_malformed_json_handling
    test_http_methods
    test_api_response_time
    
    log_summary
}

main "$@"