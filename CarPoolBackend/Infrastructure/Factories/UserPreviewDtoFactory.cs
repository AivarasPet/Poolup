using Carpool.Application.Services;
using Carpool.Application.DTOs;
using Infrastructure.Entities;

namespace Carpool.Infrastructure.Factories;

public class UserPreviewDtoFactory
{
    private readonly IPhotoUrlService _photoUrlService;

    public UserPreviewDtoFactory(IPhotoUrlService photoUrlService)
    {
        _photoUrlService = photoUrlService;
    }

    public UserPreviewDto Create(int userId, UserInfoEntity? userInfo, double rating, int ratingCount)
    {
        if (userInfo == null)
        {
            return new UserPreviewDto(
                userId,
                new UserInfoDto()
                {
                    BirthDate = DateTime.UtcNow.AddYears(-25), // Default age
                    LastName = "User",
                    FirstName = "Unknown",
                    ProfileUrl = null,
                },
                new UserRatingDto()
                {
                    Average = (decimal)rating,
                    Count = ratingCount,
                }
            );
        }

        var transformedProfileUrl = _photoUrlService.TransformPhotoUrl(userInfo.ProfileUrl, userId);

        return new UserPreviewDto(
            userId,
            new UserInfoDto()
            {
                BirthDate = userInfo.BirthDate,
                LastName = userInfo.LastName,
                FirstName = userInfo.FirstName,
                ProfileUrl = transformedProfileUrl,
            },
            new UserRatingDto()
            {
                Average = (decimal)rating,
                Count = ratingCount,
            }
        );
    }

    public static UserPreviewDto CreateWithPhotoUrlTransform(int userId, UserInfoEntity? userInfo, double rating, int ratingCount, IPhotoUrlService photoUrlService)
    {
        var factory = new UserPreviewDtoFactory(photoUrlService);
        return factory.Create(userId, userInfo, rating, ratingCount);
    }
}