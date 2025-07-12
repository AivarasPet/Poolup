using Carpool.Application.Objects;
using Carpool.Domain.DomainObjects;
using Carpool.Domain.Dto;

namespace Carpool.Application.Interfaces.Repositories
{
    public interface IUserReviewRepository
    {
        public Task<List<UserReviewListItemDto>> GetListAsync(int userId);
        public Task<UserRatingDto> GetUserRating(int userId);
        public Task<ServiceResult<UserReview>> SaveAsync(UserReview domainObject);
        public Task<UserReview?> GetByIdAsync(int id);
    }
}
