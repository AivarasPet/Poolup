using Carpool.Domain.DomainObjects;
using Carpool.Domain.Dto;

namespace Carpool.Application.Interfaces.Repositories
{
    public interface IUserReviewRepository
    {
        public Task<List<UserReviewListItemDto>> GetListAsync(int userId);
        public Task<UserReviewAverageDto> GetUserReviewAverage(int userId);
        public Task<ApiResultDto<UserReview>> SaveAsync(UserReview domainObject);
    }
}
