using Carpool.Application.Interfaces.Repositories;
using Carpool.Domain.DomainObjects;
using Carpool.Domain.Dto;
using Carpool.Domain.Filters;
using Infrastructure.BaseDbContexts;
using Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly CarPoolDbContext _dbContext;

        public UserRepository(CarPoolDbContext dbContext)
        {
            _dbContext = dbContext;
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
                .Where(u => u.FacebookId == facebookId)
                .Select(u => u.Id)
                .FirstOrDefaultAsync();
        }

        public async Task<User> GetByIdAsync(int id)
        {
            IEnumerable<User> users = await SearchAsync(new UserFilter() { Id = id });
            return users.First();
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
                DeviceType = domainObject.DeviceType,
                DeviceTokenUpdatedAt = domainObject.DeviceTokenUpdatedAt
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
                    PhotoUrl = userInfo.PhotoUrl,
                    BirthDate = userInfo.BirthDate,
                    UserConfirmedInfo = userInfo.UserConfirmedInfo
                };

                _dbContext.UserInfo.Add(existingEntity);
            }
            else
            {
                existingEntity.FirstName = userInfo.FirstName;
                existingEntity.LastName = userInfo.LastName;
                existingEntity.ProfileUrl = userInfo.ProfileUrl;
                existingEntity.PhotoUrl = userInfo.PhotoUrl;
                existingEntity.BirthDate = userInfo.BirthDate;
                existingEntity.UserConfirmedInfo = userInfo.UserConfirmedInfo;

                _dbContext.Entry(existingEntity).State = EntityState.Modified;
            }

            await _dbContext.SaveChangesAsync();

            return userInfo;
        }

        public async Task<bool> UpdateDeviceTokenAsync(int userId, string deviceToken, string deviceType)
        {
            var user = await _dbContext.User.FindAsync(userId);
            
            if (user == null)
            {
                return false;
            }

            user.DeviceToken = deviceToken;
            user.DeviceType = deviceType;
            user.DeviceTokenUpdatedAt = DateTime.UtcNow;

            _dbContext.Entry(user).State = EntityState.Modified;
            await _dbContext.SaveChangesAsync();

            return true;
        }

        public async Task<IEnumerable<User>> SearchAsync(UserFilter predicate)
        {
            IQueryable<UserEntity> queryable = _dbContext
                .User.Include(u => u.Info)
                .Where(q =>
                    (predicate.Id == null || predicate.Id == q.Id)
                    && (predicate.PhoneNumber == null || predicate.PhoneNumber == q.PhoneNumber)
                    && (predicate.Email == null || predicate.Email == q.Email)
                );

            return await queryable
                .Select(entity => new User(entity.Id)
                {
                    PhoneNumber = entity.PhoneNumber,
                    Email = entity.Email,
                    DeviceToken = entity.DeviceToken,
                    DeviceType = entity.DeviceType,
                    DeviceTokenUpdatedAt = entity.DeviceTokenUpdatedAt,
                    Info =
                        entity.Info != null
                            ? new UserInfo
                            {
                                UserId = entity.Info.UserId,
                                FirstName = entity.Info.FirstName,
                                LastName = entity.Info.LastName,
                                ProfileUrl = entity.Info.ProfileUrl,
                                PhotoUrl = entity.Info.PhotoUrl,
                                BirthDate = entity.Info.BirthDate,
                                UserConfirmedInfo = entity.Info.UserConfirmedInfo,
                            }
                            : null,
                })
                .ToListAsync();
        }

        public async Task<UserPreviewDto?> GetUserPreviewAsync(int userId)
        {
            var userEntity = await _dbContext.User
                .Include(u => u.Info)
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (userEntity == null || userEntity.Info == null)
                return null;

            return new UserPreviewDto(
                userEntity.Id,
                new UserInfoDto
                {
                    FirstName = userEntity.Info.FirstName,
                    LastName = userEntity.Info.LastName,
                    ProfileUrl = userEntity.Info.ProfileUrl,
                    BirthDate = userEntity.Info.BirthDate
                },
                new UserRatingDto
                {
                    Average = userEntity.Rating,
                    Count = userEntity.RatingCount
                }
            );
        }
    }
}
