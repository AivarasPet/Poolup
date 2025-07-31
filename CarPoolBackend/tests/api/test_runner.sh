#!/bin/bash

# CarPool API Test Suite Runner
# Runs all API tests and provides detailed reporting

set -e

# Configuration
API_BASE="http://localhost:5248"
RESULTS_DIR="test_results"
TIMESTAMP=$(date +"%Y%m%d_%H%M%S")
RESULTS_FILE="$RESULTS_DIR/test_results_$TIMESTAMP.txt"

# Colors
RED='\033[0;31m'
GREEN='\033[0;32m'
YELLOW='\033[1;33m'
BLUE='\033[0;34m'
PURPLE='\033[0;35m'
CYAN='\033[0;36m'
NC='\033[0m'

# Test tracking
TOTAL_TESTS=0
PASSED_TESTS=0
FAILED_TESTS=0
FAILED_TEST_NAMES=()

log_header() {
    echo -e "${CYAN}========================================${NC}"
    echo -e "${CYAN}$1${NC}"
    echo -e "${CYAN}========================================${NC}"
}

log_info() {
    echo -e "${BLUE}[INFO]${NC} $1"
    echo "[INFO] $1" >> "$RESULTS_FILE"
}

log_success() {
    echo -e "${GREEN}[SUCCESS]${NC} $1"
    echo "[SUCCESS] $1" >> "$RESULTS_FILE"
}

log_error() {
    echo -e "${RED}[ERROR]${NC} $1"
    echo "[ERROR] $1" >> "$RESULTS_FILE"
}

log_warning() {
    echo -e "${YELLOW}[WARNING]${NC} $1"
    echo "[WARNING] $1" >> "$RESULTS_FILE"
}

run_test() {
    local test_name="$1"
    local test_script="$2"
    
    TOTAL_TESTS=$((TOTAL_TESTS + 1))
    
    log_header "Running Test: $test_name"
    
    if [[ ! -f "$test_script" ]]; then
        log_error "Test script not found: $test_script"
        FAILED_TESTS=$((FAILED_TESTS + 1))
        FAILED_TEST_NAMES+=("$test_name (Script Not Found)")
        return 1
    fi
    
    chmod +x "$test_script"
    
    local start_time=$(date +%s)
    
    if ./"$test_script" >> "$RESULTS_FILE" 2>&1; then
        local end_time=$(date +%s)
        local duration=$((end_time - start_time))
        log_success "$test_name completed successfully (${duration}s)"
        PASSED_TESTS=$((PASSED_TESTS + 1))
        return 0
    else
        local end_time=$(date +%s)
        local duration=$((end_time - start_time))
        log_error "$test_name failed (${duration}s)"
        FAILED_TESTS=$((FAILED_TESTS + 1))
        FAILED_TEST_NAMES+=("$test_name")
        return 1
    fi
}

check_prerequisites() {
    log_info "Checking prerequisites..."
    
    # Check if API is running
    if ! curl -s "$API_BASE/health" >/dev/null 2>&1; then
        log_error "API is not running on $API_BASE"
        echo "Please start the API and ensure it's healthy before running tests."
        exit 1
    fi
    
    log_success "API is running and healthy"
    
    # Check required tools
    for tool in curl grep; do
        if ! command -v "$tool" >/dev/null 2>&1; then
            log_error "Required tool '$tool' is not available"
            exit 1
        fi
    done
    
    log_success "All required tools are available"
}

generate_report() {
    log_header "Test Suite Summary"
    
    local success_rate=0
    if [[ $TOTAL_TESTS -gt 0 ]]; then
        success_rate=$(( (PASSED_TESTS * 100) / TOTAL_TESTS ))
    fi
    
    echo -e "${PURPLE}Total Tests:${NC} $TOTAL_TESTS"
    echo -e "${GREEN}Passed:${NC} $PASSED_TESTS"
    echo -e "${RED}Failed:${NC} $FAILED_TESTS"
    echo -e "${YELLOW}Success Rate:${NC} ${success_rate}%"
    
    # Write summary to results file
    {
        echo ""
        echo "========================================="
        echo "TEST SUITE SUMMARY"
        echo "========================================="
        echo "Timestamp: $(date)"
        echo "Total Tests: $TOTAL_TESTS"
        echo "Passed: $PASSED_TESTS"
        echo "Failed: $FAILED_TESTS"
        echo "Success Rate: ${success_rate}%"
        echo ""
    } >> "$RESULTS_FILE"
    
    if [[ $FAILED_TESTS -gt 0 ]]; then
        echo -e "${RED}Failed Tests:${NC}"
        for failed_test in "${FAILED_TEST_NAMES[@]}"; do
            echo -e "  ${RED}✗${NC} $failed_test"
            echo "  ✗ $failed_test" >> "$RESULTS_FILE"
        done
        echo ""
        echo -e "${YELLOW}Check detailed logs in: $RESULTS_FILE${NC}"
        return 1
    else
        echo -e "${GREEN}🎉 All tests passed successfully!${NC}"
        echo "🎉 All tests passed successfully!" >> "$RESULTS_FILE"
        return 0
    fi
}

main() {
    log_header "CarPool API Test Suite"
    
    # Create results directory
    mkdir -p "$RESULTS_DIR"
    
    # Initialize results file
    {
        echo "CarPool API Test Suite Results"
        echo "Started: $(date)"
        echo "API Base URL: $API_BASE"
        echo "========================================="
        echo ""
    } > "$RESULTS_FILE"
    
    check_prerequisites
    
    # Define test suite
    declare -a tests=(
        "Authentication Tests:tests/api/test_auth.sh"
        "User Reviews:tests/api/test_user_reviews.sh"
        "Messaging System:tests/api/test_messaging.sh"
        "User Photos:tests/api/test_user_photos.sh"
        "Trip Reservations:tests/api/test_trip_reservations.sh"
        "System Endpoints:tests/api/test_system_endpoints.sh"
    )
    
    # Run all tests
    for test_entry in "${tests[@]}"; do
        IFS=':' read -r test_name test_script <<< "$test_entry"
        run_test "$test_name" "$test_script" || true  # Continue even if test fails
    done
    
    # Generate final report
    generate_report
}

# Run main function
main "$@"