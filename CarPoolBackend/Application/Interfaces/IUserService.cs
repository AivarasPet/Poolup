using Carpool.Application.DTOs;
using Carpool.Application.Objects;
using Carpool.Domain.DomainObjects;
using Carpool.Application.Queries;

namespace Carpool.Application.Interfaces
{
    public interface IUserService
    {
        Task<IEnumerable<User>> SearchAsync(GetUsersQuery predicate);
        Task<User> SaveAsync(User domainObject);
        Task<User?> GetByIdAsync(int id);
        Task<UserInfoServiceDto> SaveInfoAsync(SaveUserInfoCommand command);
        Task<bool> UpdateDeviceTokenAsync(int userId, string deviceToken, string deviceType);
        Task<UserPreviewServiceDto?> GetUserPreviewAsync(int userId);
        Task<ServiceResult<bool>> SoftDeleteUserAsync(int userId);
    }
}
