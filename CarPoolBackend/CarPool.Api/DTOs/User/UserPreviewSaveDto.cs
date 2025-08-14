using Carpool.Application.DTOs;

namespace CarPool.Api.DTOs.User
{
    public record UserPreviewSaveDto(int Id, UserInfoSaveDto Info, UserRatingDto Rating);
}
