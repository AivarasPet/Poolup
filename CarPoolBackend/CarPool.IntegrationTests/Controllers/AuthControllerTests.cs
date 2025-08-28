using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Carpool.Application.DTOs;
using CarPool.Api.DTOs.User;
using CarPool.IntegrationTests.Infrastructure;
using FluentAssertions;

namespace CarPool.IntegrationTests.Controllers;

public class AuthControllerTests : BaseIntegrationTest
{
    public AuthControllerTests(CarPoolWebApplicationFactory<CarPool.Program> factory) : base(factory) { }

    [Fact]
    public async Task RequestOtp_ValidPhoneNumber_ReturnsSuccess()
    {
        // Arrange
        var request = new PhoneLoginDto { PhoneNumber = "+1234567890" };

        // Act
        var response = await _client.PostAsJsonAsync("/api/auth/otp", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task RequestOtp_EmptyPhoneNumber_ReturnsBadRequest()
    {
        // Arrange
        var request = new PhoneLoginDto { PhoneNumber = "" };

        // Act
        var response = await _client.PostAsJsonAsync("/api/auth/otp", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task VerifyOtp_ValidCode_ReturnsAccessToken()
    {
        // Arrange
        var phoneNumber = "+1234567890";
        
        // First request OTP
        var phoneLoginRequest = new PhoneLoginDto { PhoneNumber = phoneNumber };
        await _client.PostAsJsonAsync("/api/auth/otp", phoneLoginRequest);

        var otpRequest = new PhoneLoginVerificationDto { PhoneNumber = phoneNumber, Code = "1111" };

        // Act
        var response = await _client.PutAsJsonAsync("/api/auth/otp", otpRequest);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var content = await response.Content.ReadAsStringAsync();
        content.Should().NotBeNullOrEmpty();
        
        // Verify that response contains token information
        var jsonResponse = JsonSerializer.Deserialize<JsonElement>(content);
        jsonResponse.TryGetProperty("accessToken", out var token).Should().BeTrue();
        token.GetString().Should().NotBeNullOrEmpty();
    }

    [Fact]
    public async Task VerifyOtp_InvalidCode_ReturnsBadRequest()
    {
        // Arrange
        var phoneNumber = "+1234567890";
        
        // First request OTP
        var phoneLoginRequest = new PhoneLoginDto { PhoneNumber = phoneNumber };
        await _client.PostAsJsonAsync("/api/auth/otp", phoneLoginRequest);

        var otpRequest = new PhoneLoginVerificationDto { PhoneNumber = phoneNumber, Code = "0000" };

        // Act
        var response = await _client.PutAsJsonAsync("/api/auth/otp", otpRequest);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task VerifyOtp_MissingFields_ReturnsBadRequest()
    {
        // Arrange
        var otpRequest = new PhoneLoginVerificationDto { PhoneNumber = "+1234567890", Code = "" }; // Empty Code

        // Act
        var response = await _client.PutAsJsonAsync("/api/auth/otp", otpRequest);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task AuthenticatedEndpoint_ValidToken_ReturnsSuccess()
    {
        // Arrange
        var token = await GetAuthTokenAsync();
        _client.DefaultRequestHeaders.Authorization = 
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

        // Test if auth endpoint works first
        var healthResponse = await _client.GetAsync("/health");
        System.Console.WriteLine($"Health Check Status: {healthResponse.StatusCode}");

        // Act
        var response = await _client.GetAsync("/api/users");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task AuthenticatedEndpoint_InvalidToken_ReturnsUnauthorized()
    {
        // Arrange
        _client.DefaultRequestHeaders.Authorization = 
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", "invalid-token");

        // Act
        var response = await _client.GetAsync("/api/users");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task AuthenticatedEndpoint_NoToken_ReturnsUnauthorized()
    {
        // Act
        var response = await _client.GetAsync("/api/users");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task RefreshToken_ValidRefreshToken_ReturnsNewTokens()
    {
        // Arrange - Get initial tokens
        var phoneNumber = "+1234567890";
        var phoneLoginRequest = new PhoneLoginDto { PhoneNumber = phoneNumber };
        await _client.PostAsJsonAsync("/api/auth/otp", phoneLoginRequest);
        
        var otpRequest = new PhoneLoginVerificationDto { PhoneNumber = phoneNumber, Code = "1111" };
        var loginResponse = await _client.PutAsJsonAsync("/api/auth/otp", otpRequest);
        loginResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var loginContent = await loginResponse.Content.ReadAsStringAsync();
        var loginJson = JsonSerializer.Deserialize<JsonElement>(loginContent);
        var refreshToken = loginJson.GetProperty("refreshToken").GetString();

        var refreshRequest = new RefreshTokenDto(refreshToken!);

        // Act
        var response = await _client.PostAsJsonAsync("/api/auth/refresh", refreshRequest);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var content = await response.Content.ReadAsStringAsync();
        var jsonResponse = JsonSerializer.Deserialize<JsonElement>(content);
        
        jsonResponse.TryGetProperty("accessToken", out var accessToken).Should().BeTrue();
        jsonResponse.TryGetProperty("refreshToken", out var newRefreshToken).Should().BeTrue();
        jsonResponse.TryGetProperty("accessTokenExpiresAt", out _).Should().BeTrue();
        jsonResponse.TryGetProperty("refreshTokenExpiresAt", out _).Should().BeTrue();
        
        accessToken.GetString().Should().NotBeNullOrEmpty();
        newRefreshToken.GetString().Should().NotBeNullOrEmpty();
        newRefreshToken.GetString().Should().Be(refreshToken); // Should return the same refresh token
    }

    [Fact]
    public async Task RefreshToken_InvalidRefreshToken_ReturnsUnauthorized()
    {
        // Arrange
        var refreshRequest = new RefreshTokenDto("invalid_refresh_token");

        // Act
        var response = await _client.PostAsJsonAsync("/api/auth/refresh", refreshRequest);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        
        var content = await response.Content.ReadAsStringAsync();
        var jsonResponse = JsonSerializer.Deserialize<JsonElement>(content);
        
        jsonResponse.TryGetProperty("errorCode", out var errorCode).Should().BeTrue();
        errorCode.GetString().Should().Be("InvalidToken");
    }

    [Fact]
    public async Task RefreshToken_ExpiredRefreshToken_ReturnsUnauthorized()
    {
        // Arrange - Create an obviously expired/malformed token
        var expiredToken = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJ1c2VySWQiOiIxIiwibmJmIjoxNjAwMDAwMDAwLCJleHAiOjE2MDAwMDAwMDAsImlhdCI6MTYwMDAwMDAwMH0.invalid";
        var refreshRequest = new RefreshTokenDto(expiredToken);

        // Act
        var response = await _client.PostAsJsonAsync("/api/auth/refresh", refreshRequest);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }
}