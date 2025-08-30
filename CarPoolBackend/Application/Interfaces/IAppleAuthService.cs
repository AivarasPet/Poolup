using Carpool.Application.DTOs;
using Carpool.Application.Objects;

namespace Carpool.Application.Interfaces
{
    public interface IAppleAuthService
    {
        Task<ServiceResult<AuthResponse>> VerifyAppleToken(
            string identityToken,
            string jwtSecret
        );
    }
}