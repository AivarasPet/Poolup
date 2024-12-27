using Carpool.Domain.Dto;

namespace CarPool.Api.DTOs.User
{
    public class UserViewDto
    {
        public required UserReviewAverageDto UserReviewAverage { get; set; }
        public required string Username { get; set; }
    }
}
