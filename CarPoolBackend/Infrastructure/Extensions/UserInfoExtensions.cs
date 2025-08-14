using Carpool.Application.Services;
using Carpool.Application.DTOs;

namespace Carpool.Infrastructure.Extensions
{
    public static class UserInfoExtensions
    {
        public static UserInfoDto WithTransformedPhotoUrl(this UserInfoDto userInfo, int userId, IPhotoUrlService photoUrlService)
        {
            return new UserInfoDto
            {
                BirthDate = userInfo.BirthDate,
                LastName = userInfo.LastName,
                FirstName = userInfo.FirstName,
                ProfileUrl = photoUrlService.TransformPhotoUrl(userInfo.ProfileUrl, userId)
            };
        }
    }
}