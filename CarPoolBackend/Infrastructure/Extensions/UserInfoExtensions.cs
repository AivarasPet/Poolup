using Carpool.Application.DTOs;
using Carpool.Application.Services;
using Carpool.Application.Interfaces.Services;

namespace Carpool.Infrastructure.Extensions
{
    public static class UserInfoExtensions
    {
        public static UserInfoDto WithTransformedPhotoUrl(
            this UserInfoDto userInfo,
            int userId,
            IPhotoUrlService photoUrlService
        )
        {
            return new UserInfoDto(
                userInfo.FirstName,
                userInfo.LastName,
                photoUrlService.TransformPhotoUrl(userInfo.ProfileUrl, userId),
                userInfo.BirthDate
            );
        }
    }
}
