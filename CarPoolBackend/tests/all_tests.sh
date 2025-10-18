#!/bin/bash

# CarPool Unified Test Runner
# Runs both API tests and .NET integration tests with optimized output for Claude Code

set -e

# Configuration
API_BASE="http://localhost:5248"
RESULTS_DIR="test_results"
TIMESTAMP=$(date +"%Y%m%d_%H%M%S")
RESULTS_FILE="$RESULTS_DIR/unified_test_results_$TIMESTAMP.txt"

# Test tracking
declare -A TEST_RESULTS
TOTAL_TESTS=0
PASSED_TESTS=0
FAILED_TESTS=0

# Colors (only for console output)
RED='\033[0;31m'
GREEN='\033[0;32m'
YELLOW='\033[1;33m'
BLUE='\033[0;34m'
NC='\033[0m'

log_result() {
    local status="$1"
    local test_name="$2"
    local duration="$3"
    local details="$4"
    
    TEST_RESULTS["$test_name"]="$status:$duration:$details"
    TOTAL_TESTS=$((TOTAL_TESTS + 1))
    
    if [[ "$status" == "PASS" ]]; then
        PASSED_TESTS=$((PASSED_TESTS + 1))
        echo -e "${GREEN}✓${NC} $test_name (${duration}s)"
    else
        FAILED_TESTS=$((FAILED_TESTS + 1))
        echo -e "${RED}✗${NC} $test_name (${duration}s) - $details"
    fi
}

check_api_health() {
    echo "Checking API health..."
    if curl -s "$API_BASE/health" >/dev/null 2>&1; then
        echo -e "${GREEN}✓${NC} API is healthy"
        return 0
    else
        echo -e "${RED}✗${NC} API not running on $API_BASE"
        return 1
    fi
}

run_dotnet_tests() {
    echo -e "\n${BLUE}=== Running .NET Integration Tests ===${NC}"
    local start_time=$(date +%s)
    
    cd ../CarPool.IntegrationTests
    
    if dotnet test --verbosity quiet --logger "console;verbosity=minimal" > /tmp/dotnet_test_output.txt 2>&1; then
        local end_time=$(date +%s)
        local duration=$((end_time - start_time))
        
        # Parse test results
        local passed_count=$(grep -o "Passed:.*[0-9]" /tmp/dotnet_test_output.txt | grep -o "[0-9]" | head -1)
        local failed_count=$(grep -o "Failed:.*[0-9]" /tmp/dotnet_test_output.txt | grep -o "[0-9]" | head -1)
        local total_count=$(grep -o "Total:.*[0-9]" /tmp/dotnet_test_output.txt | grep -o "[0-9]" | head -1)
        
        passed_count=${passed_count:-0}
        failed_count=${failed_count:-0}
        total_count=${total_count:-0}
        
        log_result "PASS" ".NET Integration Tests" "$duration" "$passed_count/$total_count passed"
        
        # Add individual test counts
        TOTAL_TESTS=$((TOTAL_TESTS + total_count - 1))
        PASSED_TESTS=$((PASSED_TESTS + passed_count - 1))
        FAILED_TESTS=$((FAILED_TESTS + failed_count))
    else
        local end_time=$(date +%s)
        local duration=$((end_time - start_time))
        local error=$(tail -3 /tmp/dotnet_test_output.txt | head -1)
        log_result "FAIL" ".NET Integration Tests" "$duration" "$error"
    fi
    
    cd - >/dev/null
}

run_api_tests() {
    echo -e "\n${BLUE}=== Running API Tests ===${NC}"
    cd api
    
    # List of API tests
    declare -a api_tests=(
        "Authentication:test_auth.sh"
        "Users:test_users.sh"
        "User Reviews:test_user_reviews.sh"
        "Messaging:test_messaging.sh"
        "User Photos:test_user_photos.sh"
        "Trip Reservations:test_trip_reservations.sh"
        "System Endpoints:test_system_endpoints.sh"
    )
    
    for test_entry in "${api_tests[@]}"; do
        IFS=':' read -r test_name test_script <<< "$test_entry"
        
        if [[ -f "$test_script" ]]; then
            local start_time=$(date +%s)
            chmod +x "$test_script"
            
            if ./"$test_script" >/tmp/api_test_output.txt 2>&1; then
                local end_time=$(date +%s)
                local duration=$((end_time - start_time))
                log_result "PASS" "API: $test_name" "$duration" ""
            else
                local end_time=$(date +%s)
                local duration=$((end_time - start_time))
                local error=$(tail -1 /tmp/api_test_output.txt)
                log_result "FAIL" "API: $test_name" "$duration" "${error:0:50}..."
            fi
        else
            log_result "FAIL" "API: $test_name" "0" "Script not found"
        fi
    done
    
    cd - >/dev/null
}

generate_summary() {
    echo -e "\n${BLUE}=== Test Summary ===${NC}"
    
    local success_rate=0
    if [[ $TOTAL_TESTS -gt 0 ]]; then
        success_rate=$(( (PASSED_TESTS * 100) / TOTAL_TESTS ))
    fi
    
    echo "Total: $TOTAL_TESTS | Passed: $PASSED_TESTS | Failed: $FAILED_TESTS | Success: ${success_rate}%"
    
    if [[ $FAILED_TESTS -gt 0 ]]; then
        echo -e "\n${RED}Failed Tests:${NC}"
        for test_name in "${!TEST_RESULTS[@]}"; do
            IFS=':' read -r status duration details <<< "${TEST_RESULTS[$test_name]}"
            if [[ "$status" == "FAIL" ]]; then
                echo "  ✗ $test_name - $details"
            fi
        done
        echo -e "\n${YELLOW}Full results: $RESULTS_FILE${NC}"
        return 1
    else
        echo -e "\n${GREEN}🎉 All tests passed!${NC}"
        return 0
    fi
}

save_detailed_results() {
    mkdir -p "$RESULTS_DIR"
    
    {
        echo "CarPool Unified Test Results"
        echo "Timestamp: $(date)"
        echo "API Base: $API_BASE"
        echo "Total Tests: $TOTAL_TESTS"
        echo "Passed: $PASSED_TESTS"
        echo "Failed: $FAILED_TESTS"
        echo "Success Rate: $(( TOTAL_TESTS > 0 ? (PASSED_TESTS * 100) / TOTAL_TESTS : 0 ))%"
        echo ""
        echo "Detailed Results:"
        echo "=================="
        
        for test_name in "${!TEST_RESULTS[@]}"; do
            IFS=':' read -r status duration details <<< "${TEST_RESULTS[$test_name]}"
            echo "[$status] $test_name (${duration}s) $details"
        done
    } > "$RESULTS_FILE"
}

main() {
    echo "CarPool Unified Test Runner"
    echo "=========================="
    
    # Check API health first
    if ! check_api_health; then
        echo "Start the API first: cd CarPoolBackend && dotnet run --project CarPool.Api/CarPool.Api.csproj"
        exit 1
    fi
    
    # Run all tests
    run_dotnet_tests
    run_api_tests
    
    # Generate summary and save results
    save_detailed_results
    generate_summary
}

main "$@"