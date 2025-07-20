using Carpool.Application.Interfaces;
using Carpool.Application.Interfaces.Repositories;
using Carpool.Domain.DomainObjects;
using Carpool.Domain.Dto;
using Carpool.Domain.Filters;

namespace Carpool.Application.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<IEnumerable<User>> SearchAsync(UserFilter predicate)
        {
            return await _userRepository.SearchAsync(predicate);
        }

        public async Task<User> SaveAsync(User domainObject)
        {
            return await _userRepository.SaveAsync(domainObject);
        }

        public async Task<User> GetByIdAsync(int id) => await _userRepository.GetByIdAsync(id);

        public async Task<UserInfo> SaveInfoAsync(UserInfo userInfo)
            => await _userRepository.SaveInfoAsync(userInfo);

        public async Task<bool> UpdateDeviceTokenAsync(int userId, string deviceToken, string deviceType)
            => await _userRepository.UpdateDeviceTokenAsync(userId, deviceToken, deviceType);

        public async Task<UserPreviewDto?> GetUserPreviewAsync(int userId)
            => await _userRepository.GetUserPreviewAsync(userId);
    }
}
