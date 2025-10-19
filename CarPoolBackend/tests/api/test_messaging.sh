#!/bin/bash

# Messaging Tests
# Tests conversation and message functionality

set -e

source "$(dirname "$0")/test_helpers.sh"

test_start_conversation() {
    log_test "Start New Conversation"
    
    local token=$(get_auth_token)
    
    local response=$(curl -s -X POST "$API_BASE/api/conversations" \
        -H "Content-Type: application/json" \
        -H "Authorization: Bearer $token" \
        -d '{
            "userId": 1,
            "content": "Hi! I am interested in your trip to Kaunas."
        }')
    
    if echo "$response" | grep -q '"id":' && ! echo "$response" | grep -q "errorCode"; then
        log_pass "Conversation started successfully"
        echo "$response" | grep -o '"conversationId":[0-9]*' | cut -d':' -f2 > /tmp/conversation_id || \
        echo "$response" | grep -o '"id":[0-9]*' | cut -d':' -f2 > /tmp/conversation_id
        return 0
    else
        log_fail "Failed to start conversation: $response"
        return 1
    fi
}

test_conversation_validation_missing_fields() {
    log_test "Conversation Validation - Missing Fields"
    
    local token=$(get_auth_token)
    
    local response=$(curl -s -X POST "$API_BASE/api/conversations" \
        -H "Content-Type: application/json" \
        -H "Authorization: Bearer $token" \
        -d '{}')
    
    if echo "$response" | grep -q "InvalidModel"; then
        log_pass "Missing fields validation working"
        return 0
    else
        log_fail "Should reject missing fields: $response"
        return 1
    fi
}

test_conversation_validation_invalid_user_id() {
    log_test "Conversation Validation - Invalid User ID"
    
    local token=$(get_auth_token)
    
    local response=$(curl -s -X POST "$API_BASE/api/conversations" \
        -H "Content-Type: application/json" \
        -H "Authorization: Bearer $token" \
        -d '{
            "userId": 0,
            "content": "Test message"
        }')
    
    if echo "$response" | grep -q "User ID must be greater than 0"; then
        log_pass "Invalid user ID properly rejected"
        return 0
    else
        log_fail "Should reject invalid user ID: $response"
        return 1
    fi
}

test_conversation_validation_empty_content() {
    log_test "Conversation Creation - Empty Content Allowed"

    local token=$(get_auth_token)

    local response=$(curl -s -X POST "$API_BASE/api/conversations" \
        -H "Content-Type: application/json" \
        -H "Authorization: Bearer $token" \
        -d '{
            "userId": 1,
            "content": ""
        }')

    # Empty content is now allowed - it creates a conversation without sending a message
    # The response should contain conversationId and userPreview
    if echo "$response" | grep -q '"conversationId":' && echo "$response" | grep -q '"userPreview"'; then
        log_pass "Conversation created without message (empty content allowed)"
        return 0
    else
        log_fail "Should allow empty content and return conversation: $response"
        return 1
    fi
}

test_conversation_validation_long_content() {
    log_test "Conversation Validation - Long Content"

    local token=$(get_auth_token)

    # Note: POST /conversations no longer accepts 'content' field
    # This endpoint only creates/gets conversations, doesn't send messages
    # Content validation happens in the send message endpoint instead

    local response=$(curl -s -X POST "$API_BASE/api/conversations" \
        -H "Content-Type: application/json" \
        -H "Authorization: Bearer $token" \
        -d "{
            \"userId\": 1
        }")

    # Should successfully create conversation (content field is ignored/not accepted)
    if echo "$response" | grep -q "conversationId"; then
        log_pass "Conversation creation works (content validation moved to message endpoint)"
        return 0
    else
        log_fail "Failed to create conversation: $response"
        return 1
    fi
}

test_send_message_to_existing_conversation() {
    log_test "Send Message to Existing Conversation"

    local token=$(get_auth_token)
    local conversation_id=$(head -n 1 /tmp/conversation_id 2>/dev/null || echo "1")
    
    local response=$(curl -s -X POST "$API_BASE/api/messages" \
        -H "Content-Type: application/json" \
        -H "Authorization: Bearer $token" \
        -d "{
            \"conversationId\": $conversation_id,
            \"content\": \"Thanks for reaching out! The trip leaves at 9 AM sharp.\"
        }")
    
    if echo "$response" | grep -q '"id":' && ! echo "$response" | grep -q "errorCode"; then
        log_pass "Message sent successfully"
        return 0
    else
        log_fail "Failed to send message: $response"
        return 1
    fi
}

test_message_validation_missing_fields() {
    log_test "Message Validation - Missing Fields"
    
    local token=$(get_auth_token)
    
    local response=$(curl -s -X POST "$API_BASE/api/messages" \
        -H "Content-Type: application/json" \
        -H "Authorization: Bearer $token" \
        -d '{}')
    
    if echo "$response" | grep -q "InvalidModel"; then
        log_pass "Missing fields validation working"
        return 0
    else
        log_fail "Should reject missing fields: $response"
        return 1
    fi
}

test_message_validation_invalid_conversation_id() {
    log_test "Message Validation - Invalid Conversation ID"
    
    local token=$(get_auth_token)
    
    local response=$(curl -s -X POST "$API_BASE/api/messages" \
        -H "Content-Type: application/json" \
        -H "Authorization: Bearer $token" \
        -d '{
            "conversationId": 0,
            "content": "Test message"
        }')
    
    if echo "$response" | grep -q "Conversation ID must be greater than 0"; then
        log_pass "Invalid conversation ID properly rejected"
        return 0
    else
        log_fail "Should reject invalid conversation ID: $response"
        return 1
    fi
}

test_message_validation_empty_content() {
    log_test "Message Validation - Empty Content"
    
    local token=$(get_auth_token)
    
    local response=$(curl -s -X POST "$API_BASE/api/messages" \
        -H "Content-Type: application/json" \
        -H "Authorization: Bearer $token" \
        -d '{
            "conversationId": 1,
            "content": ""
        }')
    
    if echo "$response" | grep -q "Message content is required"; then
        log_pass "Empty content properly rejected"
        return 0
    else
        log_fail "Should reject empty content: $response"
        return 1
    fi
}

test_message_validation_long_content() {
    log_test "Message Validation - Long Content"
    
    local token=$(get_auth_token)
    
    # Create content > 1000 characters
    local long_content=$(python3 -c "print('a' * 1001)" 2>/dev/null || perl -E "say 'a' x 1001")
    
    local response=$(curl -s -X POST "$API_BASE/api/messages" \
        -H "Content-Type: application/json" \
        -H "Authorization: Bearer $token" \
        -d "{
            \"conversationId\": 1,
            \"content\": \"$long_content\"
        }")
    
    if echo "$response" | grep -q "Message content cannot exceed 1000 characters"; then
        log_pass "Long content properly rejected"
        return 0
    else
        log_fail "Should reject content > 1000 chars: $response"
        return 1
    fi
}

test_get_conversations() {
    log_test "Get User Conversations"
    
    local token=$(get_auth_token)
    
    local response=$(curl -s -H "Authorization: Bearer $token" \
        "$API_BASE/api/conversations")
    
    if echo "$response" | grep -q '"items":' && ! echo "$response" | grep -q "errorCode"; then
        log_pass "Conversations retrieved successfully"
        return 0
    else
        log_fail "Failed to get conversations: $response"
        return 1
    fi
}

test_get_messages() {
    log_test "Get Messages"

    local token=$(get_auth_token)
    local conversation_id=$(head -n 1 /tmp/conversation_id 2>/dev/null || echo "1")
    
    local response=$(curl -s -H "Authorization: Bearer $token" \
        "$API_BASE/api/messages?conversationId=$conversation_id")
    
    if echo "$response" | grep -q '"items":' && ! echo "$response" | grep -q "errorCode"; then
        log_pass "Messages retrieved successfully"
        return 0
    else
        log_fail "Failed to get messages: $response"
        return 1
    fi
}

test_unauthorized_message_access() {
    log_test "Unauthorized Message Access"
    
    local response=$(curl -s -X POST "$API_BASE/api/messages" \
        -H "Content-Type: application/json" \
        -d '{
            "conversationId": 1,
            "content": "Unauthorized message"
        }')
    
    # Should get 401 Unauthorized
    if echo "$response" | grep -qE "(401|Unauthorized)" || [[ -z "$response" ]]; then
        log_pass "Unauthorized access properly blocked"
        return 0
    else
        log_fail "Should block unauthorized access: $response"
        return 1
    fi
}

test_get_most_recent_reservation() {
    log_test "Get Most Recent Valid Reservation"
    
    local token=$(get_auth_token)
    local conversation_id=$(head -n 1 /tmp/conversation_id 2>/dev/null || echo "1")
    
    local response=$(curl -s -H "Authorization: Bearer $token" \
        "$API_BASE/api/conversations/$conversation_id/most-recent-valid-reservation")
    
    # This might return null if no reservations exist, which is OK
    if ! echo "$response" | grep -q "errorCode"; then
        log_pass "Most recent reservation endpoint working"
        return 0
    else
        log_fail "Failed to get most recent reservation: $response"
        return 1
    fi
}

# Run all messaging tests
main() {
    log_header "Messaging Tests"
    
    test_start_conversation
    test_conversation_validation_missing_fields
    test_conversation_validation_invalid_user_id
    test_conversation_validation_empty_content
    test_conversation_validation_long_content
    test_send_message_to_existing_conversation
    test_message_validation_missing_fields
    test_message_validation_invalid_conversation_id
    test_message_validation_empty_content
    test_message_validation_long_content
    test_get_conversations
    test_get_messages
    test_unauthorized_message_access
    test_get_most_recent_reservation
    
    log_summary
}

main "$@"