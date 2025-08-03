using Carpool.Application.DTOs;
using Carpool.Domain.DomainObjects;
using Carpool.Application.Queries;
using Carpool.Domain.Enum;

namespace Carpool.Application.Interfaces.Repositories
{
    public interface IUserRepository
    {
        Task DeleteAsync(Guid id);

        Task<User?> GetByIdAsync(int id);

        Task<int?> GetByFacebookId(string facebookId);

        Task<User> SaveAsync(User domainObject);

        Task<UserInfo> SaveInfoAsync(UserInfo userInfo);

        Task<IEnumerable<User>> SearchAsync(GetUsersQuery predicate);

        Task<bool> UpdateDeviceTokenAsync(int userId, string deviceToken, DeviceType deviceType);

        Task<UserPreviewServiceDto?> GetUserPreviewAsync(int userId);

        Task<bool> SoftDeleteAsync(int userId);
    }
}
