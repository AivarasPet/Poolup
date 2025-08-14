using Carpool.Application.DTOs;

namespace CarPool.Api.DTOs.User
{
    public record UserViewDto(
        int Id,
        UserInfoSaveDto? Info,
        bool IsEmailVerified,
        bool IsPhoneVerified,
        UserReviewDto UserReviewAverage
    );
}
