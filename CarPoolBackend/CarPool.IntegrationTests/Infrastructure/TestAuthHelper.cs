using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using Carpool.Application.DTOs;

namespace CarPool.IntegrationTests.Infrastructure;

public static class TestAuthHelper
{
    public static async Task<string> GetAuthTokenAsync(HttpClient client, string phoneNumber = "+1234567890")
    {
        // Step 1: Request OTP
        var phoneLoginRequest = new PhoneLoginDto { PhoneNumber = phoneNumber };
        var phoneLoginResponse = await client.PostAsJsonAsync("/api/auth/otp", phoneLoginRequest);
        phoneLoginResponse.EnsureSuccessStatusCode();

        // Step 2: Verify OTP (mock service accepts "1111")
        var otpRequest = new PhoneLoginVerificationDto { PhoneNumber = phoneNumber, Code = "1111" };
        var otpResponse = await client.PutAsJsonAsync("/api/auth/otp", otpRequest);
        otpResponse.EnsureSuccessStatusCode();

        var otpContent = await otpResponse.Content.ReadAsStringAsync();
        var authResponse = JsonSerializer.Deserialize<JsonElement>(otpContent, new JsonSerializerOptions 
        { 
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase 
        });

        // Try to get accessToken from the response
        if (authResponse.TryGetProperty("accessToken", out var tokenProperty))
        {
            return tokenProperty.GetString() ?? throw new InvalidOperationException("Access token is null");
        }
        
        // Fallback: try 'token' property
        if (authResponse.TryGetProperty("token", out var altTokenProperty))
        {
            return altTokenProperty.GetString() ?? throw new InvalidOperationException("Token is null");
        }
        
        throw new InvalidOperationException($"Failed to get access token from response: {otpContent}");
    }

    public static async Task<int> GetCurrentUserIdAsync(HttpClient client, string token)
    {
        client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
        
        var response = await client.GetAsync("/api/users");
        response.EnsureSuccessStatusCode();
        
        var content = await response.Content.ReadAsStringAsync();
        var userResponse = JsonSerializer.Deserialize<JsonElement>(content, new JsonSerializerOptions 
        { 
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase 
        });
        
        return userResponse.GetProperty("id").GetInt32();
    }
}