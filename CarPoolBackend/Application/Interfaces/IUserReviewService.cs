using Carpool.Application.DTOs;
using Carpool.Application.Objects;
using Carpool.Domain.DomainObjects;

namespace Carpool.Application.Interfaces
{
    public interface IUserReviewService
    {
        public Task<List<UserReviewListItemServiceDto>> GetList(int userId);
        public Task<List<UserReviewListItemServiceDto>> GetReceivedReviews(int userId);
        public Task<List<UserReviewListItemServiceDto>> GetWrittenReviews(int authorId);
        public Task<List<UserReviewListItemServiceDto>> GetReviewsAboutUser(int userId);
        public Task<UserRatingServiceDto> GetUserRating(int userId);
        public Task<ServiceResult<UserReview>> SaveAsync(UserReview domainObject);
    }
}
