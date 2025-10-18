#!/bin/bash
# Manual Photo Upload and Retrieval Test
# Tests the complete flow of uploading and retrieving user photos

set -e

API_BASE="${API_BASE:-http://localhost:5248}"

echo "=========================================="
echo "Manual Photo Upload Test"
echo "=========================================="
echo ""

# Check if API is running
echo "1. Checking if API is running at $API_BASE..."
if ! curl -s -f "$API_BASE/health" > /dev/null 2>&1; then
    echo "❌ API is not running at $API_BASE"
    echo "   Please start the API first:"
    echo "   cd CarPoolBackend"
    echo "   ASPNETCORE_URLS=\"http://localhost:5248\" dotnet run --project CarPool.Api/CarPool.Api.csproj"
    exit 1
fi
echo "✅ API is running"
echo ""

# Step 1: Get authentication token
echo "2. Getting authentication token..."
echo "   (Using test user credentials)"

# Replace with actual credentials or get token from existing session
TOKEN="${TOKEN:-eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJ1c2VySWQiOiIxIiwibmJmIjoxNzYwNTU3NDkwLCJleHAiOjE3NjMxNDk0OTAsImlhdCI6MTc2MDU1NzQ5MH0.Jq4Ij_BF6hTa5vHtiO19k5-SsyYd4UinLRFS_KBxeNM}"

if [ -z "$TOKEN" ]; then
    echo "❌ No authentication token provided"
    echo "   Set TOKEN environment variable with a valid JWT token"
    exit 1
fi

echo "✅ Token available"
echo ""

# Step 2: Create a test image
echo "3. Creating test image..."
TEST_IMAGE="/tmp/test_photo_upload.png"

# Create a minimal 1x1 pixel PNG file
echo "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mP8/5+hHgAHggJ/PchI7wAAAABJRU5ErkJggg==" | base64 -d > "$TEST_IMAGE"

if [ -f "$TEST_IMAGE" ]; then
    echo "✅ Test image created: $TEST_IMAGE ($(stat -f%z "$TEST_IMAGE" 2>/dev/null || stat -c%s "$TEST_IMAGE") bytes)"
else
    echo "❌ Failed to create test image"
    exit 1
fi
echo ""

# Step 3: Upload the photo
echo "4. Uploading photo to POST /api/user-photos..."
UPLOAD_RESPONSE=$(curl -s -w "\nHTTP_STATUS:%{http_code}" -X POST "$API_BASE/api/user-photos" \
    -H "Authorization: Bearer $TOKEN" \
    -F "file=@$TEST_IMAGE;type=image/png")

HTTP_STATUS=$(echo "$UPLOAD_RESPONSE" | grep "HTTP_STATUS:" | cut -d: -f2)
RESPONSE_BODY=$(echo "$UPLOAD_RESPONSE" | grep -v "HTTP_STATUS:")

echo "   Response Status: $HTTP_STATUS"
echo "   Response Body: ${RESPONSE_BODY:-<empty>}"

if [ "$HTTP_STATUS" = "200" ]; then
    echo "✅ Photo uploaded successfully"
elif [ "$HTTP_STATUS" = "401" ]; then
    echo "❌ Upload failed - Unauthorized (401)"
    echo "   Your token may be expired. Get a new token:"
    echo "   curl -X POST $API_BASE/api/auth/phone -d '{\"phoneNumber\":\"+1234567890\"}'"
    exit 1
else
    echo "❌ Upload failed with status: $HTTP_STATUS"
    echo "   Response: $RESPONSE_BODY"
    exit 1
fi
echo ""

# Step 4: Get user ID from token
echo "5. Extracting user ID from token..."
USER_ID=$(echo "$TOKEN" | cut -d'.' -f2 | base64 -d 2>/dev/null | grep -o '"userId":"[^"]*"' | cut -d'"' -f4)

if [ -z "$USER_ID" ]; then
    echo "⚠️  Could not extract user ID from token"
    echo "   Please provide USER_ID manually"
    read -p "   Enter your user ID: " USER_ID
fi

echo "   User ID: $USER_ID"
echo ""

# Step 5: Retrieve photos using GET /api/user-photos
echo "6. Retrieving photos via GET /api/user-photos?userIds=$USER_ID..."
GET_RESPONSE=$(curl -s -w "\nHTTP_STATUS:%{http_code}" -X GET "$API_BASE/api/user-photos?userIds=$USER_ID")

HTTP_STATUS=$(echo "$GET_RESPONSE" | grep "HTTP_STATUS:" | cut -d: -f2)
RESPONSE_BODY=$(echo "$GET_RESPONSE" | grep -v "HTTP_STATUS:")

echo "   Response Status: $HTTP_STATUS"
echo "   Response Body: $RESPONSE_BODY"

if [ "$HTTP_STATUS" = "200" ]; then
    # Check if response is empty array
    if echo "$RESPONSE_BODY" | grep -q '\[\]'; then
        echo "⚠️  GET /api/user-photos returned empty array []"
        echo ""
        echo "   This is the issue the frontend developer mentioned!"
        echo "   Possible reasons:"
        echo "   - Photo was uploaded but not saved to user profile"
        echo "   - Database issue"
        echo "   - PhotoUrl field is null in UserInfo"
    elif echo "$RESPONSE_BODY" | grep -q '"photoUrl"'; then
        echo "✅ Photo retrieved successfully"
        PHOTO_URL=$(echo "$RESPONSE_BODY" | grep -o '"photoUrl":"[^"]*"' | cut -d'"' -f4)
        echo "   Photo URL: $PHOTO_URL"
    else
        echo "⚠️  Unexpected response format"
    fi
else
    echo "❌ Failed to retrieve photos: HTTP $HTTP_STATUS"
fi
echo ""

# Step 6: Test direct photo access endpoint
echo "7. Testing direct photo access via GET /api/user-photos/photo/$USER_ID..."
PHOTO_STATUS=$(curl -s -o /dev/null -w "%{http_code}" "$API_BASE/api/user-photos/photo/$USER_ID")

echo "   Response Status: $PHOTO_STATUS"

if [ "$PHOTO_STATUS" = "200" ]; then
    echo "✅ Photo is accessible via direct endpoint"
elif [ "$PHOTO_STATUS" = "404" ]; then
    echo "⚠️  Photo not found (404) - this might explain the empty array issue"
elif [ "$PHOTO_STATUS" = "302" ] || [ "$PHOTO_STATUS" = "301" ]; then
    echo "✅ Photo redirects to external URL (ImgBB or similar)"
else
    echo "❌ Unexpected status: $PHOTO_STATUS"
fi
echo ""

# Cleanup
rm -f "$TEST_IMAGE"

echo "=========================================="
echo "Test Complete"
echo "=========================================="
echo ""
echo "Summary:"
echo "- Upload endpoint: POST /api/user-photos (requires auth)"
echo "- Query endpoint:  GET /api/user-photos?userIds=1,2,3 (anonymous)"
echo "- Direct access:   GET /api/user-photos/photo/{id}"
echo ""
echo "If GET /api/user-photos returns [], check:"
echo "1. User's Info.PhotoUrl is not null in database"
echo "2. Photo upload actually saves PhotoUrl to UserInfo"
echo "3. ImgBB service is configured and working"
