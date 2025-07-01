using CarPool.Api.DTOs.User;
using Carpool.Application.Objects;

namespace Carpool.Application.Interfaces
{
    public interface IFacebookAuthService
    {
        Task<ServiceResult<JwtToken>> VerifyFacebookLimitedToken(
            string userAccessToken,
            string jwtSecret
        );

        Task<ServiceResult<JwtToken>> VerifyFacebookBasicToken(
            string userAccessToken,
            string jwtSecret
        );
    }
}
