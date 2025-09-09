using Carpool.Application.DTOs;
using Carpool.Application.Objects;
using Carpool.Domain.DomainObjects;

namespace Carpool.Application.Interfaces.Repositories
{
    public interface IUserReviewRepository
    {
        public Task<List<UserReviewListItemServiceDto>> GetListAsync(int userId);
        public Task<List<UserReviewListItemServiceDto>> GetReceivedReviewsAsync(int userId);
        public Task<List<UserReviewListItemServiceDto>> GetWrittenReviewsAsync(int authorId);
        public Task<List<UserReviewListItemServiceDto>> GetReviewsAboutUserAsync(int userId);
        public Task<UserRatingServiceDto> GetUserRating(int userId);
        public Task<ServiceResult<UserReview>> SaveAsync(UserReview domainObject);
        public Task<UserReview?> GetByIdAsync(int id);
    }
}
