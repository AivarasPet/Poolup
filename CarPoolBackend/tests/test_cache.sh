#!/bin/bash

# CarPool Test Cache Manager
# Caches test results to avoid re-running unchanged tests

CACHE_DIR="test_results/.cache"
CACHE_VALIDITY_HOURS=1

get_cache_key() {
    local test_type="$1"
    local project_hash=""
    
    case "$test_type" in
        "dotnet")
            # Hash based on .csproj and source files modification time
            project_hash=$(find ../CarPool.IntegrationTests ../Application ../Domain ../Infrastructure -name "*.cs" -o -name "*.csproj" -exec stat -c %Y {} \; | sort | md5sum | cut -d' ' -f1)
            ;;
        "api")
            # Hash based on API test scripts and API source
            project_hash=$(find api ../CarPool.Api -name "*.sh" -o -name "*.cs" -exec stat -c %Y {} \; | sort | md5sum | cut -d' ' -f1)
            ;;
    esac
    
    echo "${test_type}_${project_hash}"
}

is_cache_valid() {
    local cache_file="$1"
    
    if [[ ! -f "$cache_file" ]]; then
        return 1
    fi
    
    local cache_time=$(stat -c %Y "$cache_file" 2>/dev/null || echo 0)
    local current_time=$(date +%s)
    local age_hours=$(( (current_time - cache_time) / 3600 ))
    
    [[ $age_hours -lt $CACHE_VALIDITY_HOURS ]]
}

get_cached_result() {
    local test_type="$1"
    local cache_key=$(get_cache_key "$test_type")
    local cache_file="$CACHE_DIR/$cache_key"
    
    if is_cache_valid "$cache_file"; then
        cat "$cache_file"
        return 0
    else
        return 1
    fi
}

cache_result() {
    local test_type="$1"
    local result="$2"
    local cache_key=$(get_cache_key "$test_type")
    local cache_file="$CACHE_DIR/$cache_key"
    
    mkdir -p "$CACHE_DIR"
    echo "$result" > "$cache_file"
}

clear_cache() {
    rm -rf "$CACHE_DIR"
    echo "Test cache cleared"
}