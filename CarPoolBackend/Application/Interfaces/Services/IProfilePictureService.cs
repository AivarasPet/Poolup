using Carpool.Application.Objects;

namespace Carpool.Application.Interfaces.Services
{
    public interface IProfilePictureService
    {
        Task<ServiceResult<bool>> UpdateProfilePictureIfNeededAsync(int userId, string? pictureUrl);
    }
}