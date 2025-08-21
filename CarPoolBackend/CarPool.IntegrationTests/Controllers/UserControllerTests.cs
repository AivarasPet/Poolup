using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Carpool.Application.DTOs;
using CarPool.IntegrationTests.Infrastructure;
using FluentAssertions;

namespace CarPool.IntegrationTests.Controllers;

public class UserControllerTests : BaseIntegrationTest
{
    public UserControllerTests(CarPoolWebApplicationFactory<CarPool.Program> factory) : base(factory) { }

    [Fact]
    public async Task GetUserPreview_ValidUserId_ReturnsUserPreview()
    {
        // Arrange - Create a user and get their ID
        var phoneNumber = "+1234567890";
        var phoneLoginRequest = new PhoneLoginDto { PhoneNumber = phoneNumber };
        await _client.PostAsJsonAsync("/api/auth/otp", phoneLoginRequest);
        
        var otpRequest = new PhoneLoginVerificationDto { PhoneNumber = phoneNumber, Code = "1111" };
        var loginResponse = await _client.PutAsJsonAsync("/api/auth/otp", otpRequest);
        loginResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var loginContent = await loginResponse.Content.ReadAsStringAsync();
        var loginJson = JsonSerializer.Deserialize<JsonElement>(loginContent);
        var accessToken = loginJson.GetProperty("accessToken").GetString();

        // Set auth header
        _client.DefaultRequestHeaders.Authorization = 
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken);

        // Get current user info to find the user ID
        var currentUserResponse = await _client.GetAsync("/api/users");
        currentUserResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var currentUserContent = await currentUserResponse.Content.ReadAsStringAsync();
        var currentUserJson = JsonSerializer.Deserialize<JsonElement>(currentUserContent);
        var userId = currentUserJson.GetProperty("id").GetInt32();

        // Act - Get user preview for this user
        var response = await _client.GetAsync($"/api/users/{userId}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var content = await response.Content.ReadAsStringAsync();
        var jsonResponse = JsonSerializer.Deserialize<JsonElement>(content);
        
        jsonResponse.TryGetProperty("id", out var returnedUserId).Should().BeTrue();
        jsonResponse.TryGetProperty("info", out var info).Should().BeTrue();
        jsonResponse.TryGetProperty("rating", out var rating).Should().BeTrue();
        
        returnedUserId.GetInt32().Should().Be(userId);
        
        // Check info structure
        info.TryGetProperty("firstName", out var firstName).Should().BeTrue();
        info.TryGetProperty("lastName", out var lastName).Should().BeTrue();
        info.TryGetProperty("profileUrl", out _).Should().BeTrue();
        info.TryGetProperty("birthDate", out _).Should().BeTrue();
        
        // For new users, should show "Unknown User"
        firstName.GetString().Should().Be("Unknown");
        lastName.GetString().Should().Be("User");
        
        // Check rating structure
        rating.TryGetProperty("average", out var average).Should().BeTrue();
        rating.TryGetProperty("count", out var count).Should().BeTrue();
        
        average.GetDecimal().Should().Be(0); // New user should have no rating
        count.GetInt32().Should().Be(0);
    }

    [Fact]
    public async Task GetUserPreview_NonExistentUserId_ReturnsNotFound()
    {
        // Arrange
        var token = await GetAuthTokenAsync();
        _client.DefaultRequestHeaders.Authorization = 
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
        
        var nonExistentUserId = 999999;

        // Act
        var response = await _client.GetAsync($"/api/users/{nonExistentUserId}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        
        var content = await response.Content.ReadAsStringAsync();
        var jsonResponse = JsonSerializer.Deserialize<JsonElement>(content);
        
        jsonResponse.TryGetProperty("errorCode", out var errorCode).Should().BeTrue();
        errorCode.GetString().Should().Be("UserNotFound");
    }

    [Fact]
    public async Task GetUserPreview_NoAuthentication_ReturnsUnauthorized()
    {
        // Arrange - Don't set any authentication header
        var userId = 1;

        // Act
        var response = await _client.GetAsync($"/api/users/{userId}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task GetUserPreview_InvalidToken_ReturnsUnauthorized()
    {
        // Arrange
        _client.DefaultRequestHeaders.Authorization = 
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", "invalid_token");
        
        var userId = 1;

        // Act
        var response = await _client.GetAsync($"/api/users/{userId}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task GetUserPreview_DifferentUser_ReturnsTheirProfile()
    {
        // Arrange - Create two users
        var user1PhoneNumber = "+1234567890";
        var user2PhoneNumber = "+1234567891";
        
        // Create first user
        await _client.PostAsJsonAsync("/api/auth/otp", new PhoneLoginDto { PhoneNumber = user1PhoneNumber });
        var user1LoginResponse = await _client.PutAsJsonAsync("/api/auth/otp", 
            new PhoneLoginVerificationDto { PhoneNumber = user1PhoneNumber, Code = "1111" });
        var user1LoginContent = await user1LoginResponse.Content.ReadAsStringAsync();
        var user1LoginJson = JsonSerializer.Deserialize<JsonElement>(user1LoginContent);
        var user1Token = user1LoginJson.GetProperty("accessToken").GetString();
        
        // Create second user
        await _client.PostAsJsonAsync("/api/auth/otp", new PhoneLoginDto { PhoneNumber = user2PhoneNumber });
        var user2LoginResponse = await _client.PutAsJsonAsync("/api/auth/otp", 
            new PhoneLoginVerificationDto { PhoneNumber = user2PhoneNumber, Code = "1111" });
        var user2LoginContent = await user2LoginResponse.Content.ReadAsStringAsync();
        var user2LoginJson = JsonSerializer.Deserialize<JsonElement>(user2LoginContent);
        var user2Token = user2LoginJson.GetProperty("accessToken").GetString();

        // Get user2's ID using user2's token
        _client.DefaultRequestHeaders.Authorization = 
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", user2Token);
        var user2ProfileResponse = await _client.GetAsync("/api/users");
        var user2ProfileContent = await user2ProfileResponse.Content.ReadAsStringAsync();
        var user2ProfileJson = JsonSerializer.Deserialize<JsonElement>(user2ProfileContent);
        var user2Id = user2ProfileJson.GetProperty("id").GetInt32();

        // Now use user1's token to view user2's profile
        _client.DefaultRequestHeaders.Authorization = 
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", user1Token);

        // Act - User1 gets User2's preview
        var response = await _client.GetAsync($"/api/users/{user2Id}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var content = await response.Content.ReadAsStringAsync();
        var jsonResponse = JsonSerializer.Deserialize<JsonElement>(content);
        
        jsonResponse.TryGetProperty("id", out var returnedUserId).Should().BeTrue();
        returnedUserId.GetInt32().Should().Be(user2Id);
        
        // Should still return user info and rating
        jsonResponse.TryGetProperty("info", out _).Should().BeTrue();
        jsonResponse.TryGetProperty("rating", out _).Should().BeTrue();
    }

    [Fact]
    public async Task GetUserTripHistory_ValidUserId_ReturnsPagedTripHistory()
    {
        // Arrange - Create a user
        var phoneNumber = "+1234567890";
        var phoneLoginRequest = new PhoneLoginDto { PhoneNumber = phoneNumber };
        await _client.PostAsJsonAsync("/api/auth/otp", phoneLoginRequest);
        
        var otpRequest = new PhoneLoginVerificationDto { PhoneNumber = phoneNumber, Code = "1111" };
        var loginResponse = await _client.PutAsJsonAsync("/api/auth/otp", otpRequest);
        loginResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var loginContent = await loginResponse.Content.ReadAsStringAsync();
        var loginJson = JsonSerializer.Deserialize<JsonElement>(loginContent);
        var accessToken = loginJson.GetProperty("accessToken").GetString();

        // Set auth header
        _client.DefaultRequestHeaders.Authorization = 
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken);

        // Get current user info to find the user ID
        var currentUserResponse = await _client.GetAsync("/api/users");
        currentUserResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var currentUserContent = await currentUserResponse.Content.ReadAsStringAsync();
        var currentUserJson = JsonSerializer.Deserialize<JsonElement>(currentUserContent);
        var userId = currentUserJson.GetProperty("id").GetInt32();

        // Act - Get trip history for this user
        var response = await _client.GetAsync($"/api/users/{userId}/trip-history");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var content = await response.Content.ReadAsStringAsync();
        var jsonResponse = JsonSerializer.Deserialize<JsonElement>(content);
        
        // Should have paged response structure
        jsonResponse.TryGetProperty("items", out var items).Should().BeTrue();
        jsonResponse.TryGetProperty("totalCount", out var totalCount).Should().BeTrue();
        jsonResponse.TryGetProperty("page", out var page).Should().BeTrue();
        jsonResponse.TryGetProperty("pageSize", out var pageSize).Should().BeTrue();
        jsonResponse.TryGetProperty("totalPages", out var totalPages).Should().BeTrue();
        jsonResponse.TryGetProperty("hasNext", out var hasNext).Should().BeTrue();
        jsonResponse.TryGetProperty("hasPrevious", out var hasPrevious).Should().BeTrue();
        
        // For a new user, should have empty items array
        items.GetArrayLength().Should().Be(0);
        totalCount.GetInt32().Should().Be(0);
    }

    [Fact]
    public async Task GetUserTripHistory_NonExistentUserId_ReturnsNotFound()
    {
        // Arrange
        var token = await GetAuthTokenAsync();
        _client.DefaultRequestHeaders.Authorization = 
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
        
        var nonExistentUserId = 999999;

        // Act
        var response = await _client.GetAsync($"/api/users/{nonExistentUserId}/trip-history");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        
        var content = await response.Content.ReadAsStringAsync();
        var jsonResponse = JsonSerializer.Deserialize<JsonElement>(content);
        
        jsonResponse.TryGetProperty("errorCode", out var errorCode).Should().BeTrue();
        errorCode.GetString().Should().Be("UserNotFound");
    }

    [Fact]
    public async Task GetUserTripHistory_InvalidPageSize_ReturnsBadRequest()
    {
        // Arrange
        var token = await GetAuthTokenAsync();
        _client.DefaultRequestHeaders.Authorization = 
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
        
        var userId = 1;

        // Act - Test with page size too small
        var response = await _client.GetAsync($"/api/users/{userId}/trip-history?pageSize=5");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        
        var content = await response.Content.ReadAsStringAsync();
        var jsonResponse = JsonSerializer.Deserialize<JsonElement>(content);
        
        jsonResponse.TryGetProperty("errorCode", out var errorCode).Should().BeTrue();
        errorCode.GetString().Should().Be("InvalidModel");
    }

    [Fact]
    public async Task GetUserReviews_ValidUserId_ReturnsReviewsList()
    {
        // Arrange - Create a user
        var phoneNumber = "+1234567891";
        var phoneLoginRequest = new PhoneLoginDto { PhoneNumber = phoneNumber };
        await _client.PostAsJsonAsync("/api/auth/otp", phoneLoginRequest);
        
        var otpRequest = new PhoneLoginVerificationDto { PhoneNumber = phoneNumber, Code = "1111" };
        var loginResponse = await _client.PutAsJsonAsync("/api/auth/otp", otpRequest);
        loginResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var loginContent = await loginResponse.Content.ReadAsStringAsync();
        var loginJson = JsonSerializer.Deserialize<JsonElement>(loginContent);
        var accessToken = loginJson.GetProperty("accessToken").GetString();

        // Set auth header
        _client.DefaultRequestHeaders.Authorization = 
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken);

        // Get current user info to find the user ID
        var currentUserResponse = await _client.GetAsync("/api/users");
        currentUserResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var currentUserContent = await currentUserResponse.Content.ReadAsStringAsync();
        var currentUserJson = JsonSerializer.Deserialize<JsonElement>(currentUserContent);
        var userId = currentUserJson.GetProperty("id").GetInt32();

        // Act - Get reviews for this user
        var response = await _client.GetAsync($"/api/users/{userId}/reviews");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var content = await response.Content.ReadAsStringAsync();
        var jsonResponse = JsonSerializer.Deserialize<JsonElement>(content);
        
        // Should be an array (even if empty for new user)
        jsonResponse.ValueKind.Should().Be(JsonValueKind.Array);
        
        // For a new user, should have empty array
        jsonResponse.GetArrayLength().Should().Be(0);
    }

    [Fact]
    public async Task GetUserReviews_NonExistentUserId_ReturnsNotFound()
    {
        // Arrange
        var token = await GetAuthTokenAsync();
        _client.DefaultRequestHeaders.Authorization = 
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
        
        var nonExistentUserId = 999999;

        // Act
        var response = await _client.GetAsync($"/api/users/{nonExistentUserId}/reviews");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        
        var content = await response.Content.ReadAsStringAsync();
        var jsonResponse = JsonSerializer.Deserialize<JsonElement>(content);
        
        jsonResponse.TryGetProperty("errorCode", out var errorCode).Should().BeTrue();
        errorCode.GetString().Should().Be("UserNotFound");
    }

    [Fact]
    public async Task GetUserTripHistory_NoAuthentication_ReturnsUnauthorized()
    {
        // Arrange - Don't set any authentication header
        var userId = 1;

        // Act
        var response = await _client.GetAsync($"/api/users/{userId}/trip-history");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task GetUserReviews_NoAuthentication_ReturnsUnauthorized()
    {
        // Arrange - Don't set any authentication header
        var userId = 1;

        // Act
        var response = await _client.GetAsync($"/api/users/{userId}/reviews");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }
}