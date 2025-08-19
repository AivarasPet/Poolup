using Carpool.Application.DTOs;
using Infrastructure.Entities;

namespace Carpool.Infrastructure.Factories;

public class UserPreviewFactory
{
    public static UserPreviewDto Create(UserEntity entity)
    {
        return new UserPreviewDto(
            entity.Id,
            UserInfoDto.NonExistant(),
            new UserRatingDto(entity.Rating, entity.RatingCount)
        );
        // return
        //     new UserPreviewDto(
        //         entity.Id,
        //         new UserInfoDto()
        //         {
        //             BirthDate = entity.Info.BirthDate,
        //             LastName = entity.Info.LastName,
        //             FirstName = entity.Info.FirstName,
        //             ProfileUrl = entity.Info.ProfileUrl,
        //         },
        //         new UserRatingDto()
        //         {
        //             Average = entity.Rating,
        //             Count = entity.RatingCount,
        //         }
        //     );
    }
}
