using Carpool.Application.DTOs;
using Carpool.Application.Interfaces.Services;
using Carpool.Application.Services;
using Infrastructure.Entities;

namespace Carpool.Infrastructure.Factories;

public class UserPreviewDtoFactory
{
    private readonly IPhotoUrlService _photoUrlService;

    public UserPreviewDtoFactory(IPhotoUrlService photoUrlService)
    {
        _photoUrlService = photoUrlService;
    }

    public UserPreviewDto Create(
        int userId,
        UserInfoEntity? userInfo,
        double rating,
        int ratingCount
    )
    {
        if (userInfo == null)
        {
            return new UserPreviewDto(
                userId,
                UserInfoDto.NonExistant(),
                new UserRatingDto((decimal)rating, ratingCount)
            );
        }

        var transformedProfileUrl = _photoUrlService.TransformPhotoUrl(userInfo.ProfileUrl, userId);

        return new UserPreviewDto(
            userId,
            new UserInfoDto(
                userInfo.FirstName,
                userInfo.LastName,
                transformedProfileUrl,
                userInfo.BirthDate
            ),
            new UserRatingDto((decimal)rating, ratingCount)
        );
    }

    public static UserPreviewDto CreateWithPhotoUrlTransform(
        int userId,
        UserInfoEntity? userInfo,
        double rating,
        int ratingCount,
        IPhotoUrlService photoUrlService
    )
    {
        var factory = new UserPreviewDtoFactory(photoUrlService);
        return factory.Create(userId, userInfo, rating, ratingCount);
    }
}
