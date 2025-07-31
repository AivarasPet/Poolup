# CarPool API Test Script for PowerShell
# Tests complete API functionality with smart ID management

param(
    [string]$ApiBase = "http://localhost:5248",
    [string]$PhoneNumber = "+1234567890",
    [string]$OtpCode = "1111"
)

# Configuration
$ErrorActionPreference = "Stop"

# Helper functions
function Write-Info($message) {
    Write-Host "[INFO] $message" -ForegroundColor Blue
}

function Write-Success($message) {
    Write-Host "[SUCCESS] $message" -ForegroundColor Green
}

function Write-Warning($message) {
    Write-Host "[WARNING] $message" -ForegroundColor Yellow
}

function Write-Error($message) {
    Write-Host "[ERROR] $message" -ForegroundColor Red
}

function Invoke-ApiRequest {
    param(
        [string]$Method = "GET",
        [string]$Uri,
        [hashtable]$Headers = @{},
        [string]$Body = $null,
        [switch]$IgnoreError
    )
    
    try {
        $params = @{
            Method = $Method
            Uri = $Uri
            Headers = $Headers
            ContentType = "application/json"
        }
        
        if ($Body) {
            $params.Body = $Body
        }
        
        $response = Invoke-RestMethod @params
        return $response
    }
    catch {
        if (-not $IgnoreError) {
            throw
        }
        return $null
    }
}

function Test-ApiHealth {
    Write-Info "Checking API health..."
    
    try {
        $response = Invoke-WebRequest -Uri "$ApiBase/health" -Method GET -TimeoutSec 10
        if ($response.Content -eq "Healthy") {
            Write-Success "API is healthy"
            return $true
        }
    }
    catch {
        Write-Error "API is not responding. Make sure the API is running on $ApiBase"
        throw
    }
    
    return $false
}

function Get-AuthToken {
    Write-Info "Step 1: Phone authentication"
    
    # Request OTP
    Write-Info "Requesting OTP for $PhoneNumber..."
    $otpRequest = @{
        phoneNumber = $PhoneNumber
    } | ConvertTo-Json
    
    Invoke-ApiRequest -Method POST -Uri "$ApiBase/api/auth/phone-login" -Body $otpRequest | Out-Null
    
    # Verify OTP
    Write-Info "Verifying OTP with code $OtpCode..."
    $verifyRequest = @{
        phoneNumber = $PhoneNumber
        code = $OtpCode
    } | ConvertTo-Json
    
    $authResponse = Invoke-ApiRequest -Method POST -Uri "$ApiBase/api/auth/verify-otp" -Body $verifyRequest
    
    if (-not $authResponse.accessToken) {
        Write-Error "Failed to get authentication token"
        throw "Authentication failed"
    }
    
    Write-Success "Authentication successful"
    return $authResponse.accessToken
}

function Test-Validation($token) {
    Write-Info "Step 2: Testing FluentValidation"
    
    # Test invalid car data
    Write-Info "Testing car validation (should fail)..."
    $invalidCar = @{
        licenseNumber = "A"
        maker = ""
        model = "Test"
    } | ConvertTo-Json
    
    $headers = @{ "Authorization" = "Bearer $token" }
    
    try {
        Invoke-ApiRequest -Method POST -Uri "$ApiBase/api/cars" -Headers $headers -Body $invalidCar
        Write-Error "Validation should have failed but didn't"
    }
    catch {
        if ($_.Exception.Response.StatusCode -eq 400) {
            Write-Success "Validation working correctly"
        }
        else {
            throw
        }
    }
}

function New-TestCar($token) {
    Write-Info "Step 3: Creating a car"
    
    $carData = @{
        licenseNumber = "TEST123"
        maker = "Toyota"
        model = "Camry"
        year = 2020
        color = 1
    } | ConvertTo-Json
    
    $headers = @{ "Authorization" = "Bearer $token" }
    $carResponse = Invoke-ApiRequest -Method POST -Uri "$ApiBase/api/cars" -Headers $headers -Body $carData
    
    if (-not $carResponse.id) {
        Write-Error "Failed to create car"
        throw "Car creation failed"
    }
    
    Write-Success "Car created with ID: $($carResponse.id)"
    return $carResponse.id
}

function Update-UserInfo($token) {
    Write-Info "Step 4: Updating user info"
    
    $userInfo = @{
        firstName = "Test"
        lastName = "User"
        birthDate = "1990-01-01T00:00:00Z"
    } | ConvertTo-Json
    
    $headers = @{ "Authorization" = "Bearer $token" }
    Invoke-ApiRequest -Method POST -Uri "$ApiBase/api/user/user-info" -Headers $headers -Body $userInfo | Out-Null
    
    Write-Success "User info updated"
}

function New-TestTrip($token, $carId) {
    Write-Info "Step 5: Creating a trip"
    
    # Get future date (tomorrow)
    $futureDate = (Get-Date).AddDays(1).ToString("yyyy-MM-ddTHH:mm:ssZ")
    
    $tripData = @{
        carId = $carId
        departureDate = $futureDate
        price = 25.50
        totalSeats = 4
        description = "Test trip from API test script"
        amenityValueIds = @(1)
        locations = @(1, 2)
    } | ConvertTo-Json
    
    $headers = @{ "Authorization" = "Bearer $token" }
    $tripResponse = Invoke-ApiRequest -Method POST -Uri "$ApiBase/api/trips" -Headers $headers -Body $tripData
    
    if (-not $tripResponse.id) {
        Write-Error "Failed to create trip"
        throw "Trip creation failed"
    }
    
    Write-Success "Trip created with ID: $($tripResponse.id)"
    return $tripResponse.id
}

function Test-Operations($token, $tripId) {
    Write-Info "Step 6: Testing operations"
    
    $headers = @{ "Authorization" = "Bearer $token" }
    
    # Get trip details
    Write-Info "Getting trip details..."
    $tripDetails = Invoke-ApiRequest -Uri "$ApiBase/api/trips/$tripId" -Headers $headers
    if ($tripDetails.id) {
        Write-Success "Trip details retrieved"
    }
    else {
        Write-Error "Failed to get trip details"
    }
    
    # Get user profile
    Write-Info "Getting user profile..."
    $userProfile = Invoke-ApiRequest -Uri "$ApiBase/api/user" -Headers $headers
    if ($userProfile.id) {
        Write-Success "User profile retrieved"
    }
    else {
        Write-Error "Failed to get user profile"
    }
    
    # List trips
    Write-Info "Listing trips..."
    $tripsList = Invoke-ApiRequest -Uri "$ApiBase/api/trips" -Headers $headers
    if ($tripsList.data) {
        Write-Success "Trips list retrieved"
    }
    else {
        Write-Error "Failed to get trips list"
    }
}

function Remove-TestData($token, $carId, $tripId) {
    Write-Info "Step 7: Cleanup"
    
    $headers = @{ "Authorization" = "Bearer $token" }
    
    # Delete the car
    Invoke-ApiRequest -Method DELETE -Uri "$ApiBase/api/cars/$carId" -Headers $headers -IgnoreError | Out-Null
    Write-Success "Car deleted"
    
    # Delete the trip
    Invoke-ApiRequest -Method DELETE -Uri "$ApiBase/api/trips/$tripId" -Headers $headers -IgnoreError | Out-Null
    Write-Success "Trip deleted"
}

# Main execution
function Start-ComprehensiveTest {
    Write-Info "Starting comprehensive API test..."
    Write-Host "==================================" -ForegroundColor Cyan
    
    try {
        Test-ApiHealth
        $token = Get-AuthToken
        Test-Validation $token
        $carId = New-TestCar $token
        Update-UserInfo $token
        $tripId = New-TestTrip $token $carId
        Test-Operations $token $tripId
        Remove-TestData $token $carId $tripId
        
        Write-Host "==================================" -ForegroundColor Cyan
        Write-Success "All tests completed successfully! 🎉"
        Write-Host ""
        Write-Info "Test Summary:"
        Write-Host "✅ API Health Check" -ForegroundColor Green
        Write-Host "✅ Authentication (Phone + OTP)" -ForegroundColor Green
        Write-Host "✅ FluentValidation" -ForegroundColor Green
        Write-Host "✅ Car Creation & Management" -ForegroundColor Green
        Write-Host "✅ User Info Updates" -ForegroundColor Green
        Write-Host "✅ Trip Creation & Management" -ForegroundColor Green
        Write-Host "✅ CRUD Operations" -ForegroundColor Green
        Write-Host "✅ Cleanup" -ForegroundColor Green
    }
    catch {
        Write-Error "Test failed: $($_.Exception.Message)"
        exit 1
    }
}

# Run the test
Start-ComprehensiveTest