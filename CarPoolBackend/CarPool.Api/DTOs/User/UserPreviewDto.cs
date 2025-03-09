using Carpool.Domain.Dto;

namespace CarPool.Api.DTOs.User
{
    public record UserPreviewDto(int Id, UserInfoDto Info, UserRatingDto Rating);
}
