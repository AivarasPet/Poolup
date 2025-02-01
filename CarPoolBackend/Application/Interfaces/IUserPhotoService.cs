using Carpool.Application.Objects;
using Carpool.Domain.DomainObjects;

namespace Carpool.Application.Interfaces
{
    public interface IUserPhotoService
    {
        Task<ServiceResult<bool>> UploadPhoto(UserPhoto userPhoto);
        Task<List<UserPhoto>> GetUserPhotos(List<int> userIds);
    }
}
