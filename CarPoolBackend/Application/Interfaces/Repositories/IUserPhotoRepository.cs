using Carpool.Application.Objects;
using Carpool.Domain.DomainObjects;

namespace Carpool.Application.Interfaces.Repositories
{
    public interface IUserPhotoRepository
    {
        Task<ServiceResult<bool>> UploadPhoto(UserPhoto userPhoto);
        Task<List<UserPhoto>> GetUserPhotos(List<int> userIds);
    }
}
