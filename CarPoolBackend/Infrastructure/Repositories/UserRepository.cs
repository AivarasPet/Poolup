using AutoMapper;
using AutoMapper.QueryableExtensions;
using Carpool.Application.DTOs;
using Carpool.Application.Interfaces.Repositories;
using Carpool.Domain.DomainObjects;
using Carpool.Application.Queries;
using Carpool.Domain.Enum;
using Infrastructure.BaseDbContexts;
using Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly CarPoolDbContext _dbContext;
        private readonly IMapper _mapper;

        public UserRepository(CarPoolDbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }

        public async Task DeleteAsync(Guid id)
        {
            var entity = await _dbContext.User.FindAsync(id);
            if (entity != null)
            {
                _dbContext.User.Remove(entity);
                await _dbContext.SaveChangesAsync();
            }
        }

        public async Task<int?> GetByFacebookId(string facebookId)
        {
            return await _dbContext.User
                .Where(u => u.FacebookId == facebookId && !u.IsDeleted)
                .Select(u => u.Id)
                .FirstOrDefaultAsync();
        }

        public async Task<User?> GetByIdAsync(int id)
        {
            IEnumerable<User> users = await SearchAsync(new GetUsersQuery() { Id = id });
            return users.FirstOrDefault();
        }

        public async Task<User> SaveAsync(User domainObject)
        {
            UserEntity entity = new()
            {
                Id = domainObject.Id,
                PhoneNumber = domainObject.PhoneNumber,
                Email = domainObject.Email,
                FacebookId = domainObject.FacebookId,
                Rating = domainObject.Rating,
                RatingCount = domainObject.Count,
                DeviceToken = domainObject.DeviceToken,
                DeviceTokenUpdatedAt = domainObject.DeviceTokenUpdatedAt,
                IsDeleted = domainObject.IsDeleted,
                DeletedAt = domainObject.DeletedAt
            };

            if (domainObject.IsNew)
            {
                _dbContext.User.Add(entity);
            }
            else
            {
                _dbContext.User.Attach(entity);
                _dbContext.Entry(entity).State = EntityState.Modified;
            }

            await _dbContext.SaveChangesAsync();

            domainObject.UpdateIdAfterDbInsert(entity.Id);
            return domainObject;
        }

        public async Task<UserInfo> SaveInfoAsync(UserInfo userInfo)
        {
            var existingEntity = await _dbContext.UserInfo.FindAsync(userInfo.UserId);

            if (existingEntity == null)
            {
                existingEntity = new UserInfoEntity
                {
                    UserId = userInfo.UserId,
                    FirstName = userInfo.FirstName,
                    LastName = userInfo.LastName,
                    ProfileUrl = userInfo.ProfileUrl,
                    BirthDate = userInfo.BirthDate,
                    UserConfirmedInfo = userInfo.UserConfirmedInfo,
                    ProfileUrlOverrideOnLogin = userInfo.ProfileUrlOverrideOnLogin
                };

                _dbContext.UserInfo.Add(existingEntity);
            }
            else
            {
                existingEntity.FirstName = userInfo.FirstName;
                existingEntity.LastName = userInfo.LastName;
                existingEntity.ProfileUrl = userInfo.ProfileUrl;
                existingEntity.BirthDate = userInfo.BirthDate;
                existingEntity.UserConfirmedInfo = userInfo.UserConfirmedInfo;
                existingEntity.ProfileUrlOverrideOnLogin = userInfo.ProfileUrlOverrideOnLogin;

                _dbContext.Entry(existingEntity).State = EntityState.Modified;
            }

            await _dbContext.SaveChangesAsync();

            return userInfo;
        }

        public async Task<bool> UpdateDeviceTokenAsync(int userId, string deviceToken)
        {
            var user = await _dbContext.User.FindAsync(userId);
            
            if (user == null)
            {
                return false;
            }

            user.DeviceToken = deviceToken;
            user.DeviceTokenUpdatedAt = DateTime.UtcNow;

            _dbContext.Entry(user).State = EntityState.Modified;
            await _dbContext.SaveChangesAsync();

            return true;
        }

        public async Task<IEnumerable<User>> SearchAsync(GetUsersQuery predicate)
        {
            IQueryable<UserEntity> queryable = _dbContext
                .User.Include(u => u.Info)
                .Where(q =>
                    (predicate.Id == null || predicate.Id == q.Id)
                    && (predicate.PhoneNumber == null || predicate.PhoneNumber == q.PhoneNumber)
                    && (predicate.Email == null || predicate.Email == q.Email)
                    && !q.IsDeleted
                );

            return await queryable
                .Select(entity => new User(entity.Id)
                {
                    PhoneNumber = entity.PhoneNumber,
                    Email = entity.Email,
                    DeviceToken = entity.DeviceToken,
                    DeviceTokenUpdatedAt = entity.DeviceTokenUpdatedAt,
                    FacebookId = entity.FacebookId,
                    Rating = entity.Rating,
                    Count = entity.RatingCount,
                    IsDeleted = entity.IsDeleted,
                    DeletedAt = entity.DeletedAt,
                    Info =
                        entity.Info != null
                            ? new UserInfo
                            {
                                UserId = entity.Info.UserId,
                                FirstName = entity.Info.FirstName,
                                LastName = entity.Info.LastName,
                                ProfileUrl = entity.Info.ProfileUrl,
                                BirthDate = entity.Info.BirthDate,
                                UserConfirmedInfo = entity.Info.UserConfirmedInfo,
                                ProfileUrlOverrideOnLogin = entity.Info.ProfileUrlOverrideOnLogin
                            }
                            : null,
                })
                .ToListAsync();
        }

        public async Task<UserPreviewServiceDto?> GetUserPreviewAsync(int userId)
        {
            var userEntity = await _dbContext.User
                .Include(u => u.Info)
                .Where(u => u.Id == userId && !u.IsDeleted)
                .FirstOrDefaultAsync();

            if (userEntity == null)
                return null;

            // Manually construct the DTO to avoid AutoMapper issues
            var userInfoServiceDto = userEntity.Info != null ? new UserInfoServiceDto
            {
                Id = 0, // UserInfoEntity doesn't have Id
                UserId = userEntity.Info.UserId,
                FirstName = userEntity.Info.FirstName,
                LastName = userEntity.Info.LastName,
                ProfileUrl = userEntity.Info.ProfileUrl,
                BirthDate = userEntity.Info.BirthDate,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            } : new UserInfoServiceDto
            {
                Id = 0,
                UserId = userEntity.Id,
                FirstName = "Unknown",
                LastName = "User",
                ProfileUrl = null,
                BirthDate = DateTime.UtcNow.AddYears(-25),
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            var userRatingServiceDto = new UserRatingServiceDto
            {
                Average = userEntity.Rating,
                Count = userEntity.RatingCount
            };

            return new UserPreviewServiceDto(userEntity.Id, userInfoServiceDto, userRatingServiceDto);
        }

        public async Task<bool> SoftDeleteAsync(int userId)
        {
            var userEntity = await _dbContext.User
                .Include(u => u.Info)
                .FirstOrDefaultAsync(u => u.Id == userId && !u.IsDeleted);

            if (userEntity == null)
                return false;

            // Soft delete the user
            userEntity.IsDeleted = true;
            userEntity.DeletedAt = DateTime.UtcNow;

            // Update user info to anonymize data
            if (userEntity.Info != null)
            {
                userEntity.Info.FirstName = "Deleted";
                userEntity.Info.LastName = "User";
                userEntity.Info.ProfileUrl = null;
            }

            // Clear sensitive information
            userEntity.Email = null;
            userEntity.PhoneNumber = null;
            userEntity.FacebookId = null;
            userEntity.DeviceToken = null;
            userEntity.DeviceTokenUpdatedAt = null;

            _dbContext.Entry(userEntity).State = EntityState.Modified;
            if (userEntity.Info != null)
            {
                _dbContext.Entry(userEntity.Info).State = EntityState.Modified;
            }

            await _dbContext.SaveChangesAsync();
            return true;
        }
    }
}
