using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Carpool.Application.DTOs;
using CarPool.IntegrationTests.Infrastructure;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Infrastructure.BaseDbContexts;

namespace CarPool.IntegrationTests.Controllers;

public class UserPersistenceTests : BaseIntegrationTest
{
    public UserPersistenceTests(CarPoolWebApplicationFactory<CarPool.Program> factory) : base(factory) { }

    [Fact]
    public async Task UserCreation_DuringAuth_ShouldPersistToDatabase()
    {
        // Arrange
        var phoneNumber = "+37060000001";
        
        // Step 1: Request OTP
        var phoneLoginRequest = new PhoneLoginDto { PhoneNumber = phoneNumber };
        var phoneLoginResponse = await _client.PostAsJsonAsync("/api/auth/otp", phoneLoginRequest);
        phoneLoginResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        // Step 2: Verify OTP (this should create the user)
        var otpRequest = new PhoneLoginVerificationDto { PhoneNumber = phoneNumber, Code = "1111" };
        var otpResponse = await _client.PutAsJsonAsync("/api/auth/otp", otpRequest);
        otpResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        var otpContent = await otpResponse.Content.ReadAsStringAsync();
        System.Console.WriteLine($"OTP response: {otpContent}");
        
        var authResponse = JsonSerializer.Deserialize<JsonElement>(otpContent, new JsonSerializerOptions 
        { 
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase 
        });

        var token = authResponse.GetProperty("accessToken").GetString();
        System.Console.WriteLine($"Token: {token}");

        // Step 3: Check if user exists in database by querying directly
        using var scope = _factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<CarPoolDbContext>();
        
        var users = context.User.Where(u => u.PhoneNumber == phoneNumber).ToList();
        System.Console.WriteLine($"Users in database: {users.Count}");
        foreach (var user in users)
        {
            System.Console.WriteLine($"User ID: {user.Id}, Phone: {user.PhoneNumber}");
        }

        // Step 4: Try to access user endpoint with token
        _client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
        var userResponse = await _client.GetAsync("/api/users");
        
        System.Console.WriteLine($"User endpoint status: {userResponse.StatusCode}");
        if (userResponse.IsSuccessStatusCode)
        {
            var userData = await userResponse.Content.ReadAsStringAsync();
            System.Console.WriteLine($"User data: {userData}");
        }
        else
        {
            var errorData = await userResponse.Content.ReadAsStringAsync();
            System.Console.WriteLine($"User endpoint error: {errorData}");
        }

        // Assert
        users.Should().HaveCount(1);
        userResponse.StatusCode.Should().Be(HttpStatusCode.OK);
    }
}