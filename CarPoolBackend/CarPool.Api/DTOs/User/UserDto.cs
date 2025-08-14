using Carpool.Application.DTOs;

namespace CarPool.Api.DTOs.User
{
    public record UserDto(
        int Id,
        string? PhoneNumber,
        string? Email,
        UserInfoSaveDto? Info,
        UserRatingDto Rating
    );
}
