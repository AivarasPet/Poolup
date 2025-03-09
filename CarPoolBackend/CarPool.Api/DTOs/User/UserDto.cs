using Carpool.Domain.Dto;

namespace CarPool.Api.DTOs.User
{
    public record UserDto(
        int Id,
        string? PhoneNumber,
        string? Email,
        UserInfoDto? Info,
        UserRatingDto Rating
    );
}
