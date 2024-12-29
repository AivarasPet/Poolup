namespace Carpool.Application.Interfaces
{
    public interface IUserVerifier
    {
        Task<string?> SendVerificationCodeAsync(string phoneNumber);

        Task<bool> VerifyCodeAsync(string verificationCode, string requestId);
    }
}
