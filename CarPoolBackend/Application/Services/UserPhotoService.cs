using Carpool.Application.Interfaces;
using Carpool.Application.Interfaces.Repositories;
using Carpool.Application.Objects;
using Carpool.Domain.DomainObjects;

namespace Carpool.Application.Services
{
    public class UserPhotoService(IUserPhotoRepository userPhotoRepository) : IUserPhotoService
    {
        private readonly IUserPhotoRepository _userPhotoRepository = userPhotoRepository;

        public async Task<List<UserPhoto>> GetUserPhotos(List<int> userIds)
            => await _userPhotoRepository.GetUserPhotos(userIds);

        public async Task<ServiceResult<bool>> UploadPhoto(UserPhoto userPhoto)
            => await _userPhotoRepository.UploadPhoto(userPhoto);
    }
}
