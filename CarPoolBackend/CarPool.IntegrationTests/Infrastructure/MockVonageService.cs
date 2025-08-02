using Carpool.Application.Interfaces;

namespace CarPool.IntegrationTests.Infrastructure;

public class MockVonageService : IUserVerifier
{
    public Task<string?> SendVerificationCodeAsync(string phoneNumber)
    {
        // Mock implementation always returns a fake request ID
        return Task.FromResult<string?>("mock-request-id");
    }

    public Task<bool> VerifyCodeAsync(string verificationCode, string requestId)
    {
        // Mock implementation accepts "1111" as valid OTP
        return Task.FromResult(verificationCode == "1111");
    }
}