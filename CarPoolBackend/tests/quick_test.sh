#!/bin/bash

# CarPool Quick Test Runner - Optimized for Claude Code
# Runs essential tests with minimal token usage

set -e

API_BASE="http://localhost:5248"
FAILED=0

# Minimal logging
log() { echo "$1"; }
pass() { echo "✓ $1"; }
fail() { echo "✗ $1"; FAILED=1; }

# Quick health check
if ! curl -sf "$API_BASE/health" >/dev/null; then
    fail "API not running on $API_BASE"
    exit 1
fi
pass "API health check"

# Quick .NET tests
cd CarPool.IntegrationTests
if dotnet test --verbosity quiet --no-build --logger "console;verbosity=minimal" 2>/dev/null; then
    pass ".NET integration tests"
else
    fail ".NET integration tests"
fi
cd ../tests

# Essential API tests
for test in api/test_auth.sh api/test_users.sh; do
    if [[ -f "$test" ]]; then
        name=$(basename "$test" .sh | sed 's/test_//')
        if ./"$test" >/dev/null 2>&1; then
            pass "API $name"
        else
            fail "API $name"
        fi
    fi
done

# Summary
if [[ $FAILED -eq 0 ]]; then
    log "🎉 All essential tests passed"
    exit 0
else
    log "❌ Some tests failed - run ./all_tests.sh for details"
    exit 1
fi