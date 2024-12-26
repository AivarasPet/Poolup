using Carpool.Application.Interfaces;
using Carpool.Application.Interfaces.Repositories;
using Carpool.Application.Objects;
using Carpool.Domain.DomainObjects;
using Carpool.Domain.Dto;

namespace Carpool.Application.Services
{
    public class UserReviewService : IUserReviewService
    {
        private readonly IUserReviewRepository _userReviewRepository;

        public UserReviewService(IUserReviewRepository userReviewRepository)
        {
            _userReviewRepository = userReviewRepository;
        }

        public async Task<List<UserReviewListItemDto>> GetList(int userId)
            => await _userReviewRepository.GetListAsync(userId);

        public async Task<ServiceResult<UserReview>> SaveAsync(UserReview domainObject)
            => await _userReviewRepository.SaveAsync(domainObject);

        public async Task<UserReviewAverageDto> GetUserReviewAverage(int userId)
            => await _userReviewRepository.GetUserReviewAverage(userId);
    }
}
