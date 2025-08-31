#!/bin/bash

# CarPool Test Cache Manager
# Caches test results based on content hash to avoid re-running unchanged code

CACHE_DIR="test_results/.cache"

get_cache_key() {
    local test_type="$1"
    local content_hash=""
    
    case "$test_type" in
        "dotnet")
            # Hash based on actual file contents for .NET projects
            content_hash=$(find ../CarPool.IntegrationTests ../Application ../Domain ../Infrastructure ../CarPool.Api -name "*.cs" -o -name "*.csproj" -type f | \
                sort | xargs cat | md5sum | cut -d' ' -f1)
            ;;
        "api")
            # Hash based on API test scripts and API source content
            content_hash=$(find api ../CarPool.Api -name "*.sh" -o -name "*.cs" -type f | \
                sort | xargs cat | md5sum | cut -d' ' -f1)
            ;;
    esac
    
    echo "${test_type}_${content_hash}"
}

is_cache_valid() {
    local cache_file="$1"
    
    # Cache is valid if file exists (content-based, no time expiration)
    [[ -f "$cache_file" ]]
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