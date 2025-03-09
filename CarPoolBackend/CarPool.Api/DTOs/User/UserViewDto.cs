using Carpool.Domain.Dto;

namespace CarPool.Api.DTOs.User
{
    public record UserViewDto(
        int Id,
        UserInfoDto? Info,
        bool IsEmailVerified,
        bool IsPhoneVerified,
        UserReviewDto UserReviewAverage
    );
}
