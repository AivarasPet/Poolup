using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Carpool.Application.DTOs;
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
        var response = await _client.PostAsJsonAsync("/api/auth/request-otp", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task RequestOtp_EmptyPhoneNumber_ReturnsBadRequest()
    {
        // Arrange
        var request = new PhoneLoginDto { PhoneNumber = "" };

        // Act
        var response = await _client.PostAsJsonAsync("/api/auth/request-otp", request);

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
        await _client.PostAsJsonAsync("/api/auth/request-otp", phoneLoginRequest);

        var otpRequest = new PhoneLoginVerificationDto { PhoneNumber = phoneNumber, Code = "1111" };

        // Act
        var response = await _client.PostAsJsonAsync("/api/auth/verify-otp", otpRequest);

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
        await _client.PostAsJsonAsync("/api/auth/request-otp", phoneLoginRequest);

        var otpRequest = new PhoneLoginVerificationDto { PhoneNumber = phoneNumber, Code = "0000" };

        // Act
        var response = await _client.PostAsJsonAsync("/api/auth/verify-otp", otpRequest);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task VerifyOtp_MissingFields_ReturnsBadRequest()
    {
        // Arrange
        var otpRequest = new PhoneLoginVerificationDto { PhoneNumber = "+1234567890", Code = "" }; // Empty Code

        // Act
        var response = await _client.PostAsJsonAsync("/api/auth/verify-otp", otpRequest);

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
        var response = await _client.GetAsync("/api/user");

        // Debug: print response content if not OK
        if (response.StatusCode != HttpStatusCode.OK)
        {
            var content = await response.Content.ReadAsStringAsync();
            System.Console.WriteLine($"Response Status: {response.StatusCode}");
            System.Console.WriteLine($"Response Content: {content}");
            
            // Test if endpoint exists without auth
            _client.DefaultRequestHeaders.Authorization = null;
            var noAuthResponse = await _client.GetAsync("/api/user");
            var noAuthContent = await noAuthResponse.Content.ReadAsStringAsync();
            System.Console.WriteLine($"No Auth Status: {noAuthResponse.StatusCode}");
            System.Console.WriteLine($"No Auth Content: {noAuthContent}");
        }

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
        var response = await _client.GetAsync("/api/user");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task AuthenticatedEndpoint_NoToken_ReturnsUnauthorized()
    {
        // Act
        var response = await _client.GetAsync("/api/user");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }
}