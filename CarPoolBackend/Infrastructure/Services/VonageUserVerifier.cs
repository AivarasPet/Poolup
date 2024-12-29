using Vonage.Verify;
using Vonage;
using Vonage.VerifyV2.StartVerification.Sms;
using Vonage.VerifyV2.StartVerification;
using Carpool.Application.Interfaces;
using Vonage.Request;

namespace Carpool.Infrastructure.Services
{
    public class VonageUserVerifier : IUserVerifier
    {
        private readonly VonageClient _vonageClient;

        public VonageUserVerifier(VonageClient vonageClient)
        {
            _vonageClient = vonageClient;
        }

        public async Task<string?> SendVerificationCodeAsync(string phoneNumber)
        {
            var request = StartVerificationRequest.Build()
                .WithBrand("CarPool")
                .WithWorkflow(SmsWorkflow.Parse(phoneNumber))
                .Create();

            var response = await _vonageClient.VerifyV2Client.StartVerificationAsync(request);
            return response.Match(
                success => success.RequestId.ToString(),
                failure => (string?)null);
        }


        public async Task<bool> VerifyCodeAsync(string code, string requestId)
        {
            var request = Vonage.VerifyV2.VerifyCode.VerifyCodeRequest.Build()
                .WithRequestId(Guid.Parse(requestId))
                .WithCode(code)
                .Create();

            var response = await _vonageClient.VerifyV2Client.VerifyCodeAsync(request);

            return response.IsSuccess;
        }
    }
}
