using Carpool.Application.Objects;
using Carpool.Domain.DomainObjects;
using Carpool.Domain.Dto;
using Carpool.Domain.Filters;

namespace Carpool.Application.Interfaces
{
    public interface IUserService
    {
        Task<IEnumerable<User>> SearchAsync(UserFilter predicate);
        Task<User> SaveAsync(User domainObject);
        Task<User?> GetByIdAsync(int id);
        Task<UserInfo> SaveInfoAsync(UserInfo userInfo);
        Task<bool> UpdateDeviceTokenAsync(int userId, string deviceToken, string deviceType);
        Task<UserPreviewDto?> GetUserPreviewAsync(int userId);
        Task<ServiceResult<bool>> SoftDeleteUserAsync(int userId);
    }
}
