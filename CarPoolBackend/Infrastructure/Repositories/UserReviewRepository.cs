using AutoMapper;
using AutoMapper.QueryableExtensions;
using Carpool.Application.DTOs;
using Carpool.Application.Interfaces;
using Carpool.Application.Interfaces.Repositories;
using Carpool.Application.Objects;
using Carpool.Domain.DomainObjects;
using Carpool.Domain.Enum;
using Carpool.Infrastructure.Entities;
using Infrastructure.BaseDbContexts;
using Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Carpool.Infrastructure.Repositories
{
    public class UserReviewRepository : IUserReviewRepository
    {
        private readonly CarPoolDbContext _dbContext;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<UserReviewRepository> _logger;
        private readonly IMapper _mapper;

        public UserReviewRepository(CarPoolDbContext dbContext, IUnitOfWork unitOfWork, ILogger<UserReviewRepository> logger, IMapper mapper)
        {
            _dbContext = dbContext;
            _unitOfWork = unitOfWork;
            _logger = logger;
            _mapper = mapper;
        }

        public async Task<List<UserReviewListItemServiceDto>> GetListAsync(int userId)
        {
            // Get reviews first with manual mapping to avoid AutoMapper type conversion issues
            var reviews = await _dbContext
                .UserReview
                .Where(q => q.UserId == userId)
                .Select(r => new UserReviewListItemServiceDto
                {
                    Id = r.Id, // AutoMapper converts int to long automatically in Select
                    Content = r.Content,
                    Stars = r.Stars,
                    CreationDate = r.CreationDate,
                    AuthorFirstName = null, // Will be populated later
                    AuthorLastName = null   // Will be populated later
                })
                .ToListAsync();

            // Get author information separately and populate
            var authorIds = await _dbContext
                .UserReview
                .Where(q => q.UserId == userId && q.AuthorId.HasValue)
                .Select(r => r.AuthorId!.Value)
                .Distinct()
                .ToListAsync();

            var authorInfo = await _dbContext
                .User
                .Include(u => u.Info)
                .Where(u => authorIds.Contains(u.Id))
                .ToDictionaryAsync(u => u.Id, u => new { 
                    FirstName = u.Info != null ? u.Info.FirstName : "Unknown",
                    LastName = u.Info != null ? u.Info.LastName : "User"
                });

            // Populate author information
            var reviewsWithAuthors = await _dbContext
                .UserReview
                .Where(q => q.UserId == userId)
                .Select(r => new { r.Id, r.AuthorId })
                .ToListAsync();

            foreach (var review in reviews)
            {
                var reviewData = reviewsWithAuthors.FirstOrDefault(r => r.Id == review.Id);
                if (reviewData?.AuthorId.HasValue == true && authorInfo.ContainsKey(reviewData.AuthorId.Value))
                {
                    var author = authorInfo[reviewData.AuthorId.Value];
                    review.AuthorFirstName = author.FirstName;
                    review.AuthorLastName = author.LastName;
                }
            }

            return reviews;
        }

        public async Task<List<UserReviewListItemServiceDto>> GetReceivedReviewsAsync(int userId)
        {
            // This is the same as GetListAsync - reviews received by a user (reviews about them)
            return await GetListAsync(userId);
        }

        public async Task<List<UserReviewListItemServiceDto>> GetWrittenReviewsAsync(int authorId)
        {
            // Get reviews written by the author (where AuthorId = authorId)
            var reviews = await _dbContext
                .UserReview
                .Where(q => q.AuthorId == authorId)
                .Select(r => new UserReviewListItemServiceDto
                {
                    Id = r.Id,
                    Content = r.Content,
                    Stars = r.Stars,
                    CreationDate = r.CreationDate,
                    AuthorFirstName = null, // Will be populated later
                    AuthorLastName = null   // Will be populated later
                })
                .ToListAsync();

            // Get the reviewed users' information
            var reviewedUserIds = await _dbContext
                .UserReview
                .Where(q => q.AuthorId == authorId)
                .Select(r => r.UserId)
                .Distinct()
                .ToListAsync();

            var reviewedUserInfo = await _dbContext
                .User
                .Include(u => u.Info)
                .Where(u => reviewedUserIds.Contains(u.Id))
                .ToDictionaryAsync(u => u.Id, u => new { 
                    FirstName = u.Info != null ? u.Info.FirstName : "Unknown",
                    LastName = u.Info != null ? u.Info.LastName : "User"
                });

            // Populate reviewed user information (showing who was reviewed, not who wrote it)
            var reviewsWithUsers = await _dbContext
                .UserReview
                .Where(q => q.AuthorId == authorId)
                .Select(r => new { r.Id, r.UserId })
                .ToListAsync();

            foreach (var review in reviews)
            {
                var reviewData = reviewsWithUsers.FirstOrDefault(r => r.Id == review.Id);
                if (reviewData != null && reviewedUserInfo.ContainsKey(reviewData.UserId))
                {
                    var reviewedUser = reviewedUserInfo[reviewData.UserId];
                    review.AuthorFirstName = reviewedUser.FirstName;
                    review.AuthorLastName = reviewedUser.LastName;
                }
            }

            return reviews;
        }

        public async Task<List<UserReviewListItemServiceDto>> GetReviewsAboutUserAsync(int userId)
        {
            // This is the same as GetListAsync and GetReceivedReviewsAsync - reviews about a specific user
            return await GetListAsync(userId);
        }

        public async Task<UserRatingServiceDto> GetUserRating(int userId)
        {
            var averageRating = 
                await _dbContext
                    .UserReview.Where(q => q.UserId == userId)
                    .AverageAsync(x => (double?)x.Stars) ?? 0.0;

            var totalRatingCount = await _dbContext.UserReview.CountAsync(q => q.UserId == userId);

            return new UserRatingServiceDto { Average = (decimal)averageRating, Count = totalRatingCount };
        }

        public async Task<UserReview?> GetByIdAsync(int id)
        {
            var entity = await _dbContext.UserReview
                .FirstOrDefaultAsync(r => r.Id == id);

            if (entity == null)
                return null;

            return new UserReview(entity.Id, entity.UserId)
            {
                CreationDate = entity.CreationDate,
                IsDriverReview = entity.IsDriverReview,
                AuthorId = entity.AuthorId,
                Content = entity.Content,
                IsAutoGeneratedReview = entity.IsAutoGeneratedReview,
                Stars = entity.Stars,
                TripId = entity.TripId
            };
        }

        public async Task<ServiceResult<UserReview>> SaveAsync(UserReview domainObject)
        {
            var response = new ServiceResult<UserReview>();

            // Validate user exists
            var userExists = await _dbContext.User.AnyAsync(u => u.Id == domainObject.UserId);
            if (!userExists)
            {
                response.ErrorCode = SystemErrorCodes.UserNotFound;
                return response;
            }

            // Validate trip exists (check both active and archived trips)
            var activeTripExists = await _dbContext.ActiveTrip.AnyAsync(t => t.Id == domainObject.TripId);
            var archivedTripExists = await _dbContext.ArchivedTrip.AnyAsync(t => t.Id == domainObject.TripId);
            
            if (!activeTripExists && !archivedTripExists)
            {
                response.ErrorCode = SystemErrorCodes.TripNotFound;
                return response;
            }

            // Check for duplicate review (same author, same trip, reviewing same user)
            var duplicateExists = await _dbContext.UserReview.AnyAsync(r =>
                r.TripId == domainObject.TripId &&
                r.AuthorId == domainObject.AuthorId &&
                r.UserId == domainObject.UserId &&
                r.Id != domainObject.Id); // Allow updates to same review

            if (duplicateExists)
            {
                response.ErrorCode = SystemErrorCodes.DuplicateTripReviewCannotBeInserted;
                return response;
            }

            ArchivedTripEntity? tripEntity = null;
            if (!domainObject.IsAutoGeneratedReview)
            {
                tripEntity = await GetTripEntityAsync(domainObject);

                // Additional business logic validation can remain here if needed
            }

            await _unitOfWork.BeginTransactionAsync();
            try
            {
                response = await SaveUserReviewAsync(domainObject);
                var userRating = await GetUserRating(domainObject.UserId);
                await _dbContext.User
                  .Where(u => u.Id == domainObject.UserId)
                  .ExecuteUpdateAsync(setters => setters
                      .SetProperty(u => u.Rating, userRating.Average)
                      .SetProperty(u => u.RatingCount, userRating.Count));

                await _unitOfWork.CommitTransactionAsync();
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                _logger.LogError(ex, "Failed to save User rating");
                return ServiceResult<UserReview>.Error(SystemErrorCodes.UnexpectedError);
            }

            return response;
        }

        private async Task<ArchivedTripEntity?> GetTripEntityAsync(UserReview domainObject)
        {
            if (domainObject.IsDriverReview)
            {
                return await _dbContext
                    .ArchivedTrip.Where(q =>
                        q.Status == TripStatus.Completed && q.DriverId == domainObject.UserId
                    )
                    .Join(
                        _dbContext.ArchivedTripReservation,
                        trip => trip.Id,
                        reservation => reservation.TripId,
                        (trip, reservation) => new { trip, reservation }
                    )
                    .Where(joined => joined.reservation.UserId == domainObject.AuthorId)
                    .OrderByDescending(joined => joined.trip.DepartureDate)
                    .Select(joined => joined.trip)
                    .FirstOrDefaultAsync();
            }
            else
            {
                return await _dbContext
                    .ArchivedTrip.Where(q =>
                        q.Status == TripStatus.Completed && q.DriverId == domainObject.AuthorId
                    )
                    .Join(
                        _dbContext.ArchivedTripReservation,
                        trip => trip.Id,
                        reservation => reservation.TripId,
                        (trip, reservation) => new { trip, reservation }
                    )
                    .Where(joined => joined.reservation.UserId == domainObject.UserId)
                    .OrderByDescending(joined => joined.trip.DepartureDate)
                    .Select(joined => joined.trip)
                    .FirstOrDefaultAsync();
            }
        }

        private async Task<ServiceResult<UserReview>> SaveUserReviewAsync(UserReview domainObject)
        {
            var response = new ServiceResult<UserReview>();

            UserReviewEntity entity = new UserReviewEntity
            {
                Id = domainObject.Id,
                CreationDate = domainObject.CreationDate,
                IsDriverReview = domainObject.IsDriverReview,
                AuthorId = domainObject.AuthorId,
                Content = domainObject.Content,
                IsAutoGeneratedReview = domainObject.IsAutoGeneratedReview,
                Stars = domainObject.Stars,
                UserId = domainObject.UserId,
                TripId = domainObject.TripId,
            };

            if (domainObject.IsNew)
            {
                _dbContext.UserReview.Add(entity);
            }
            else
            {
                _dbContext.UserReview.Attach(entity);
                _dbContext.Entry(entity).State = EntityState.Modified;
            }

            await _dbContext.SaveChangesAsync();

            domainObject.UpdateIdAfterDbInsert(entity.Id);
            response.Result = domainObject;

            return response;
        }
    }
}
