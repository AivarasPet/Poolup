using Carpool.Application.Objects;
using Carpool.Domain.DomainObjects;
using Carpool.Domain.Dto;

namespace Carpool.Application.Interfaces
{
    public interface IUserReviewService
    {
        public Task<List<UserReviewListItemDto>> GetList(int userId);
        public Task<UserReviewAverageDto> GetUserReviewAverage(int userId);
        public Task<ServiceResult<UserReview>> SaveAsync(UserReview domainObject);
    }
}
