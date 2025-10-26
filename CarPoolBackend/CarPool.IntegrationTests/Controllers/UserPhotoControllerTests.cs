using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Carpool.Application.DTOs;
using Carpool.Infrastructure.Entities;
using CarPool.IntegrationTests.Infrastructure;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;

namespace CarPool.IntegrationTests.Controllers;

public class UserPhotoControllerTests : BaseIntegrationTest
{
    public UserPhotoControllerTests(CarPoolWebApplicationFactory<CarPool.Program> factory) : base(factory) { }

    [Fact]
    public async Task SaveUserInfo_WithProfileUrl_SetsProfileUrlOverrideOnLoginToFalse()
    {
        // Arrange
        var token = await GetAuthTokenAsync("+1234567890");
        var userId = await GetCurrentUserIdAsync(token);

        _client.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

        // Prepare SaveUserInfoCommand with ProfileUrl and ProfileUrlOverrideOnLogin = false
        var userInfoDto = new
        {
            firstName = "John",
            lastName = "Doe",
            profileUrl = "https://example.com/photo.jpg",
            birthDate = DateTime.UtcNow.AddYears(-25),
            profileUrlOverrideOnLogin = false
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/users/info", userInfoDto);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        // Verify the ProfileUrlOverrideOnLogin flag is set to false in the database
        var userInfo = await _context.UserInfo
            .FirstOrDefaultAsync(ui => ui.UserId == userId);

        userInfo.Should().NotBeNull();
        userInfo!.ProfileUrlOverrideOnLogin.Should().BeFalse();
        userInfo.ProfileUrl.Should().Be("https://example.com/photo.jpg");
    }

    [Fact]
    public async Task SaveUserInfo_WithoutProfileUrlOverride_DefaultsToTrue()
    {
        // Arrange
        var token = await GetAuthTokenAsync("+1234567891");
        var userId = await GetCurrentUserIdAsync(token);

        _client.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

        // Prepare SaveUserInfoCommand without ProfileUrlOverrideOnLogin (should default to true)
        var userInfoDto = new
        {
            firstName = "Jane",
            lastName = "Smith",
            birthDate = DateTime.UtcNow.AddYears(-30)
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/users/info", userInfoDto);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        // Verify the ProfileUrlOverrideOnLogin flag defaults to true
        var userInfo = await _context.UserInfo
            .FirstOrDefaultAsync(ui => ui.UserId == userId);

        userInfo.Should().NotBeNull();
        userInfo!.ProfileUrlOverrideOnLogin.Should().BeTrue();
    }

    [Fact]
    public async Task SaveUserInfo_UpdateExisting_CanChangeProfileUrlOverrideFlag()
    {
        // Arrange
        var token = await GetAuthTokenAsync("+1234567892");
        var userId = await GetCurrentUserIdAsync(token);

        _client.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

        // First create user info with default flag (true)
        var initialUserInfoDto = new
        {
            firstName = "Bob",
            lastName = "Johnson",
            birthDate = DateTime.UtcNow.AddYears(-28)
        };

        await _client.PostAsJsonAsync("/api/users/info", initialUserInfoDto);

        // Verify initial state
        var initialUserInfo = await _context.UserInfo
            .FirstOrDefaultAsync(ui => ui.UserId == userId);
        initialUserInfo!.ProfileUrlOverrideOnLogin.Should().BeTrue();

        // Act - Update user info with profileUrlOverrideOnLogin = false
        var updatedUserInfoDto = new
        {
            firstName = "Bob",
            lastName = "Johnson",
            profileUrl = "https://example.com/bob.jpg",
            birthDate = DateTime.UtcNow.AddYears(-28),
            profileUrlOverrideOnLogin = false
        };

        var response = await _client.PostAsJsonAsync("/api/users/info", updatedUserInfoDto);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        // Verify the flag was updated to false
        // Use AsNoTracking to ensure we get fresh data from the database
        var updatedUserInfo = await _context.UserInfo
            .AsNoTracking()
            .FirstOrDefaultAsync(ui => ui.UserId == userId);

        updatedUserInfo.Should().NotBeNull();
        updatedUserInfo!.ProfileUrlOverrideOnLogin.Should().BeFalse();
    }

    [Fact]
    public async Task UploadPhoto_NoAuthentication_ReturnsUnauthorized()
    {
        // Arrange - Don't set authentication header
        var imageBytes = Convert.FromBase64String(
            "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mNk+M9QDwADhgGAWjR9awAAAABJRU5ErkJggg==");

        var content = new MultipartFormDataContent();
        var imageContent = new ByteArrayContent(imageBytes);
        imageContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("image/png");
        content.Add(imageContent, "file", "test.png");

        // Act
        var response = await _client.PostAsync("/api/user-photos", content);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task UploadPhoto_EmptyFile_ReturnsBadRequest()
    {
        // Arrange
        var token = await GetAuthTokenAsync("+1234567892");
        _client.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

        var content = new MultipartFormDataContent();
        var imageContent = new ByteArrayContent(Array.Empty<byte>());
        imageContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("image/png");
        content.Add(imageContent, "file", "test.png");

        // Act
        var response = await _client.PostAsync("/api/user-photos", content);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task UploadPhoto_FileTooLarge_ReturnsBadRequest()
    {
        // Arrange
        var token = await GetAuthTokenAsync("+1234567893");
        _client.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

        // Create a file larger than 512KB
        var largeFileBytes = new byte[600_000];
        new Random().NextBytes(largeFileBytes);

        var content = new MultipartFormDataContent();
        var imageContent = new ByteArrayContent(largeFileBytes);
        imageContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("image/png");
        content.Add(imageContent, "file", "test.png");

        // Act
        var response = await _client.PostAsync("/api/user-photos", content);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }
}
