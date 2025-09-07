#!/bin/bash

# Test script for message "seen" functionality
set -e

API_BASE="http://localhost:5248"
PHONE_NUMBER_1="+1234567890"
PHONE_NUMBER_2="+1234567891"
OTP_CODE="1111"

echo "=== Testing Message Seen Functionality ==="

# Step 1: Create two users
echo "Creating User 1..."
curl -s -X POST "$API_BASE/api/auth/otp" \
    -H "Content-Type: application/json" \
    -d "{\"phoneNumber\": \"$PHONE_NUMBER_1\"}" > /dev/null

USER1_TOKEN_RESPONSE=$(curl -s -X PUT "$API_BASE/api/auth/otp" \
    -H "Content-Type: application/json" \
    -d "{\"phoneNumber\": \"$PHONE_NUMBER_1\", \"code\": \"$OTP_CODE\"}")

USER1_TOKEN=$(echo "$USER1_TOKEN_RESPONSE" | grep -o '"accessToken":"[^"]*' | cut -d'"' -f4)

echo "Creating User 2..."
curl -s -X POST "$API_BASE/api/auth/otp" \
    -H "Content-Type: application/json" \
    -d "{\"phoneNumber\": \"$PHONE_NUMBER_2\"}" > /dev/null

USER2_TOKEN_RESPONSE=$(curl -s -X PUT "$API_BASE/api/auth/otp" \
    -H "Content-Type: application/json" \
    -d "{\"phoneNumber\": \"$PHONE_NUMBER_2\", \"code\": \"$OTP_CODE\"}")

USER2_TOKEN=$(echo "$USER2_TOKEN_RESPONSE" | grep -o '"accessToken":"[^"]*' | cut -d'"' -f4)

# Get user IDs
USER1_PAYLOAD=$(echo "$USER1_TOKEN" | cut -d'.' -f2)
case $((${#USER1_PAYLOAD} % 4)) in
    2) USER1_PAYLOAD="${USER1_PAYLOAD}==" ;;
    3) USER1_PAYLOAD="${USER1_PAYLOAD}=" ;;
esac
USER1_ID=$(echo "$USER1_PAYLOAD" | base64 -d 2>/dev/null | grep -o '"userId":"[^"]*' | cut -d'"' -f4)

USER2_PAYLOAD=$(echo "$USER2_TOKEN" | cut -d'.' -f2)
case $((${#USER2_PAYLOAD} % 4)) in
    2) USER2_PAYLOAD="${USER2_PAYLOAD}==" ;;
    3) USER2_PAYLOAD="${USER2_PAYLOAD}=" ;;
esac
USER2_ID=$(echo "$USER2_PAYLOAD" | base64 -d 2>/dev/null | grep -o '"userId":"[^"]*' | cut -d'"' -f4)

echo "User 1 ID: $USER1_ID"
echo "User 2 ID: $USER2_ID"

# Step 2: Start a conversation (User 1 to User 2)
echo "Starting conversation..."
CONVERSATION_RESPONSE=$(curl -s -X POST "$API_BASE/api/conversations" \
    -H "Authorization: Bearer $USER1_TOKEN" \
    -H "Content-Type: application/json" \
    -d "{\"userId\": $USER2_ID, \"content\": \"Hello from User 1!\"}")

CONVERSATION_ID=$(echo "$CONVERSATION_RESPONSE" | grep -o '"conversationId":[0-9]*' | cut -d':' -f2)
echo "Conversation ID: $CONVERSATION_ID"

# Step 3: User 2 sends a message back
echo "User 2 sending message..."
curl -s -X POST "$API_BASE/api/messages" \
    -H "Authorization: Bearer $USER2_TOKEN" \
    -H "Content-Type: application/json" \
    -d "{\"conversationId\": $CONVERSATION_ID, \"content\": \"Hello back from User 2!\"}" > /dev/null

# Step 4: User 1 sends another message
echo "User 1 sending another message..."
curl -s -X POST "$API_BASE/api/messages" \
    -H "Authorization: Bearer $USER1_TOKEN" \
    -H "Content-Type: application/json" \
    -d "{\"conversationId\": $CONVERSATION_ID, \"content\": \"How are you User 2?\"}" > /dev/null

# Step 5: Test message reading with User 2 (should mark messages as seen)
echo ""
echo "=== Testing Message Reading (User 2 perspective) ==="
echo "Fetching messages for User 2 (should mark latest messages as seen)..."

MESSAGES_RESPONSE=$(curl -s -X GET "$API_BASE/api/messages?conversationId=$CONVERSATION_ID&currentPage=1&pageSize=10" \
    -H "Authorization: Bearer $USER2_TOKEN")

echo "Messages Response:"
echo "$MESSAGES_RESPONSE" | python3 -m json.tool 2>/dev/null || echo "$MESSAGES_RESPONSE"

# Step 6: Check if the seen functionality worked by checking conversation list
echo ""
echo "=== Verifying Seen Functionality ==="
echo "Checking conversations for User 2 (should show updated lastReadMessageId)..."

CONVERSATIONS_RESPONSE=$(curl -s -X GET "$API_BASE/api/conversations" \
    -H "Authorization: Bearer $USER2_TOKEN")

echo "Conversations Response:"
echo "$CONVERSATIONS_RESPONSE" | python3 -m json.tool 2>/dev/null || echo "$CONVERSATIONS_RESPONSE"

echo ""
echo "=== Test Complete ==="
echo "Check the lastReadMessageId in the conversations response."
echo "It should be updated to the most recent message ID after reading messages."