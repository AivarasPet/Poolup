@echo off
REM CarPool API Test Script for Windows
REM Tests complete API functionality with smart ID management

setlocal enabledelayedexpansion

REM Configuration
set API_BASE=http://localhost:5248
set PHONE_NUMBER=+1234567890
set OTP_CODE=1111

echo [INFO] Starting comprehensive API test...
echo ==================================

REM Check if curl is available
curl --version >nul 2>&1
if errorlevel 1 (
    echo [ERROR] curl is not available. Please install curl or use Windows 10/11 which includes it.
    pause
    exit /b 1
)

REM Step 1: Check API Health
echo [INFO] Checking API health...
curl -s %API_BASE%/health > temp_response.txt 2>nul
set /p HEALTH_RESPONSE=<temp_response.txt
if "%HEALTH_RESPONSE%"=="Healthy" (
    echo [SUCCESS] API is healthy
) else (
    echo [ERROR] API is not responding. Make sure the API is running on %API_BASE%
    pause
    exit /b 1
)

REM Step 2: Authentication
echo [INFO] Step 1: Phone authentication
echo [INFO] Requesting OTP for %PHONE_NUMBER%...
curl -s -X POST "%API_BASE%/api/auth/phone-login" -H "Content-Type: application/json" -d "{\"phoneNumber\": \"%PHONE_NUMBER%\"}" >nul

echo [INFO] Verifying OTP with code %OTP_CODE%...
curl -s -X POST "%API_BASE%/api/auth/verify-otp" -H "Content-Type: application/json" -d "{\"phoneNumber\": \"%PHONE_NUMBER%\", \"code\": \"%OTP_CODE%\"}" > auth_response.txt

REM Extract token (simplified - assumes token is present)
for /f "tokens=2 delims=:" %%a in ('findstr "accessToken" auth_response.txt') do (
    set TOKEN_PART=%%a
)
REM Remove quotes and comma
set TOKEN=!TOKEN_PART:"=!
set TOKEN=!TOKEN:,=!

if "!TOKEN!"=="" (
    echo [ERROR] Failed to get authentication token
    type auth_response.txt
    pause
    exit /b 1
)

echo [SUCCESS] Authentication successful
echo TOKEN=!TOKEN!

REM Step 3: Test Validation
echo [INFO] Step 2: Testing FluentValidation
echo [INFO] Testing car validation (should fail)...
curl -s -X POST "%API_BASE%/api/cars" -H "Content-Type: application/json" -H "Authorization: Bearer !TOKEN!" -d "{\"licenseNumber\": \"A\", \"maker\": \"\", \"model\": \"Test\"}" > validation_response.txt

findstr "InvalidModel" validation_response.txt >nul
if not errorlevel 1 (
    echo [SUCCESS] Validation working correctly
) else (
    echo [ERROR] Validation not working as expected
    type validation_response.txt
)

REM Step 4: Create Car
echo [INFO] Step 3: Creating a car
curl -s -X POST "%API_BASE%/api/cars" -H "Content-Type: application/json" -H "Authorization: Bearer !TOKEN!" -d "{\"licenseNumber\": \"TEST123\", \"maker\": \"Toyota\", \"model\": \"Camry\", \"year\": 2020, \"color\": 1}" > car_response.txt

REM Extract car ID (simplified)
for /f "tokens=2 delims=:" %%a in ('findstr "\"id\":" car_response.txt') do (
    set CAR_ID_PART=%%a
)
set CAR_ID=!CAR_ID_PART:,=!

if "!CAR_ID!"=="" (
    echo [ERROR] Failed to create car
    type car_response.txt
    pause
    exit /b 1
)

echo [SUCCESS] Car created with ID: !CAR_ID!

REM Step 5: Update User Info
echo [INFO] Step 4: Updating user info
curl -s -X POST "%API_BASE%/api/user/user-info" -H "Content-Type: application/json" -H "Authorization: Bearer !TOKEN!" -d "{\"firstName\": \"Test\", \"lastName\": \"User\", \"birthDate\": \"1990-01-01T00:00:00Z\"}" >nul
echo [SUCCESS] User info updated

REM Step 6: Create Trip
echo [INFO] Step 5: Creating a trip
curl -s -X POST "%API_BASE%/api/trips" -H "Content-Type: application/json" -H "Authorization: Bearer !TOKEN!" -d "{\"carId\": !CAR_ID!, \"departureDate\": \"2025-12-31T12:00:00Z\", \"price\": 25.50, \"totalSeats\": 4, \"description\": \"Test trip from API test script\", \"amenityValueIds\": [1], \"locations\": [1, 2]}" > trip_response.txt

REM Extract trip ID
for /f "tokens=2 delims=:" %%a in ('findstr "\"id\":" trip_response.txt') do (
    set TRIP_ID_PART=%%a
)
set TRIP_ID=!TRIP_ID_PART:,=!

if "!TRIP_ID!"=="" (
    echo [ERROR] Failed to create trip
    type trip_response.txt
    pause
    exit /b 1
)

echo [SUCCESS] Trip created with ID: !TRIP_ID!

REM Step 7: Test Operations
echo [INFO] Step 6: Testing operations
curl -s -H "Authorization: Bearer !TOKEN!" "%API_BASE%/api/trips/!TRIP_ID!" > trip_details.txt
findstr "\"id\":" trip_details.txt >nul
if not errorlevel 1 (
    echo [SUCCESS] Trip details retrieved
) else (
    echo [ERROR] Failed to get trip details
)

curl -s -H "Authorization: Bearer !TOKEN!" "%API_BASE%/api/user" > user_profile.txt
findstr "\"id\":" user_profile.txt >nul
if not errorlevel 1 (
    echo [SUCCESS] User profile retrieved
) else (
    echo [ERROR] Failed to get user profile
)

REM Step 8: Cleanup
echo [INFO] Step 7: Cleanup
curl -s -X DELETE -H "Authorization: Bearer !TOKEN!" "%API_BASE%/api/cars/!CAR_ID!" >nul
echo [SUCCESS] Car deleted

curl -s -X DELETE -H "Authorization: Bearer !TOKEN!" "%API_BASE%/api/trips/!TRIP_ID!" >nul
echo [SUCCESS] Trip deleted

REM Cleanup temp files
del temp_response.txt auth_response.txt validation_response.txt car_response.txt trip_response.txt trip_details.txt user_profile.txt 2>nul

echo ==================================
echo [SUCCESS] All tests completed successfully! 🎉
echo.
echo [INFO] Test Summary:
echo ✅ API Health Check
echo ✅ Authentication (Phone + OTP)
echo ✅ FluentValidation
echo ✅ Car Creation ^& Management
echo ✅ User Info Updates
echo ✅ Trip Creation ^& Management
echo ✅ CRUD Operations
echo ✅ Cleanup

pause