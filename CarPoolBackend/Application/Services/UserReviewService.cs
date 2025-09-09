using Carpool.Application.DTOs;
using Carpool.Application.Interfaces;
using Carpool.Application.Interfaces.Repositories;
using Carpool.Application.Objects;
using Carpool.Domain.DomainObjects;
using Carpool.Domain.Enum;

namespace Carpool.Application.Services
{
    public class UserReviewService : IUserReviewService
    {
        private readonly IUserReviewRepository _userReviewRepository;
        private readonly IUserRepository _userRepository;

        public UserReviewService(
            IUserReviewRepository userReviewRepository,
            IUserRepository userRepository)
        {
            _userReviewRepository = userReviewRepository;
            _userRepository = userRepository;
        }

        public async Task<List<UserReviewListItemServiceDto>> GetList(int userId) =>
            await _userReviewRepository.GetListAsync(userId);

        public async Task<List<UserReviewListItemServiceDto>> GetReceivedReviews(int userId) =>
            await _userReviewRepository.GetReceivedReviewsAsync(userId);

        public async Task<List<UserReviewListItemServiceDto>> GetWrittenReviews(int authorId) =>
            await _userReviewRepository.GetWrittenReviewsAsync(authorId);

        public async Task<List<UserReviewListItemServiceDto>> GetReviewsAboutUser(int userId) =>
            await _userReviewRepository.GetReviewsAboutUserAsync(userId);

        public async Task<ServiceResult<UserReview>> SaveAsync(UserReview domainObject)
        {
            // Validate basic data
            if (domainObject.UserId <= 0)
                return ServiceResult<UserReview>.Error(SystemErrorCodes.InvalidReviewData);

            if (domainObject.TripId <= 0)
                return ServiceResult<UserReview>.Error(SystemErrorCodes.TripNotFound);

            if (domainObject.Stars < 1 || domainObject.Stars > 5)
                return ServiceResult<UserReview>.Error(SystemErrorCodes.InvalidStarRating);

            // Check if user exists
            var user = await _userRepository.GetByIdAsync(domainObject.UserId);
            if (user == null)
                return ServiceResult<UserReview>.Error(SystemErrorCodes.UserNotFound);

            // Repository already handles trip existence and duplicate checking
            return await _userReviewRepository.SaveAsync(domainObject);
        }

        public async Task<UserRatingServiceDto> GetUserRating(int userId) =>
            await _userReviewRepository.GetUserRating(userId);
    }
}
