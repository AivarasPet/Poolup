using CarPool.Api.DTOs.User;
using Carpool.Application.Objects;

namespace Carpool.Application.Interfaces
{
    public interface IAppleAuthService
    {
        Task<ServiceResult<JwtToken>> VerifyAppleToken(
            string identityToken,
            string jwtSecret
        );
    }
}