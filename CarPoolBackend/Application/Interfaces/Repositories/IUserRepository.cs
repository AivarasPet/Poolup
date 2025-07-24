using Carpool.Domain.DomainObjects;
using Carpool.Domain.Dto;
using Carpool.Domain.Filters;

namespace Carpool.Application.Interfaces.Repositories
{
    public interface IUserRepository
    {
        Task DeleteAsync(Guid id);

        Task<User?> GetByIdAsync(int id);

        Task<int?> GetByFacebookId(string facebookId);

        Task<User> SaveAsync(User domainObject);

        Task<UserInfo> SaveInfoAsync(UserInfo userInfo);

        Task<IEnumerable<User>> SearchAsync(UserFilter predicate);

        Task<bool> UpdateDeviceTokenAsync(int userId, string deviceToken, string deviceType);

        Task<UserPreviewDto?> GetUserPreviewAsync(int userId);

        Task<bool> SoftDeleteAsync(int userId);
    }
}
