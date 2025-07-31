#!/bin/bash

# Test Helper Functions
# Common utilities for all test scripts

# Configuration
API_BASE="${API_BASE:-http://localhost:5248}"
PHONE_NUMBER="${PHONE_NUMBER:-+1234567890}"
OTP_CODE="${OTP_CODE:-1111}"

# Colors
RED='\033[0;31m'
GREEN='\033[0;32m'
YELLOW='\033[1;33m'
BLUE='\033[0;34m'
PURPLE='\033[0;35m'
CYAN='\033[0;36m'
NC='\033[0m'

# Test counters
TESTS_RUN=0
TESTS_PASSED=0
TESTS_FAILED=0

log_header() {
    echo -e "${CYAN}========================================${NC}"
    echo -e "${CYAN}$1${NC}"
    echo -e "${CYAN}========================================${NC}"
}

log_test() {
    echo -e "${BLUE}[TEST]${NC} $1"
    TESTS_RUN=$((TESTS_RUN + 1))
}

log_pass() {
    echo -e "${GREEN}[PASS]${NC} $1"
    TESTS_PASSED=$((TESTS_PASSED + 1))
}

log_fail() {
    echo -e "${RED}[FAIL]${NC} $1"
    TESTS_FAILED=$((TESTS_FAILED + 1))
}

log_info() {
    echo -e "${BLUE}[INFO]${NC} $1"
}

log_summary() {
    echo ""
    echo -e "${PURPLE}Test Summary:${NC}"
    echo -e "  Total: $TESTS_RUN"
    echo -e "  ${GREEN}Passed: $TESTS_PASSED${NC}"
    echo -e "  ${RED}Failed: $TESTS_FAILED${NC}"
    
    if [[ $TESTS_FAILED -gt 0 ]]; then
        exit 1
    else
        exit 0
    fi
}

get_auth_token() {
    curl -s -X POST "$API_BASE/api/auth/phone-login" \
        -H "Content-Type: application/json" \
        -d "{\"phoneNumber\": \"$PHONE_NUMBER\"}" >/dev/null
    
    local response=$(curl -s -X POST "$API_BASE/api/auth/verify-otp" \
        -H "Content-Type: application/json" \
        -d "{\"phoneNumber\": \"$PHONE_NUMBER\", \"code\": \"$OTP_CODE\"}")
    
    echo "$response" | grep -o '"accessToken":"[^"]*' | cut -d'"' -f4
}