using Carpool.Application.DTOs;
using Carpool.Application.Objects;

namespace Carpool.Application.Interfaces
{
    public interface IFacebookAuthService
    {
        Task<ServiceResult<AuthResponse>> VerifyFacebookLimitedToken(
            string userAccessToken,
            string jwtSecret
        );

        Task<ServiceResult<AuthResponse>> VerifyFacebookBasicToken(
            string userAccessToken,
            string jwtSecret
        );
    }
}
