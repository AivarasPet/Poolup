#!/bin/bash

# CarPool Test Runner - Optimized for Claude Code
# Ultra-efficient test execution with caching and minimal output

set -e
source test_cache.sh

API_BASE="http://localhost:5248"
RESULTS=()

# Ultra-minimal output
run_cached_test() {
    local test_type="$1"
    local test_command="$2"
    local test_name="$3"
    
    # Check cache first
    if cached_result=$(get_cached_result "$test_type" 2>/dev/null); then
        echo "[CACHED] $cached_result"
        return 0
    fi
    
    # Run test
    local start_time=$(date +%s)
    if eval "$test_command" >/dev/null 2>&1; then
        local end_time=$(date +%s)
        local duration=$((end_time - start_time))
        local result="✓ $test_name (${duration}s)"
        cache_result "$test_type" "$result"
        echo "$result"
        return 0
    else
        local result="✗ $test_name FAILED"
        cache_result "$test_type" "$result"
        echo "$result"
        return 1
    fi
}

main() {
    # API Health (always check, no cache)
    if ! curl -sf "$API_BASE/health" >/dev/null 2>&1; then
        echo "✗ API not running"
        exit 1
    fi
    echo "✓ API healthy"
    
    # .NET Tests (cached)
    cd ../CarPool.IntegrationTests
    run_cached_test "dotnet" "dotnet test --verbosity quiet --no-build" ".NET Integration"
    cd ../tests
    
    # Essential API Tests (cached)
    run_cached_test "api" "./api/test_auth.sh" "API Auth"
    run_cached_test "api" "./api/test_users.sh" "API Users"
    
    echo "Tests completed. Use ./all_tests.sh for full suite."
}

# Handle cache clearing
if [[ "$1" == "--clear-cache" ]]; then
    clear_cache
    exit 0
fi

main "$@"