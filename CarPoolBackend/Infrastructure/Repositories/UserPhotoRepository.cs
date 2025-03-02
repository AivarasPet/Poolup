using Carpool.Application.Interfaces.Repositories;
using Carpool.Application.Objects;
using Carpool.Domain.DomainObjects;
using Carpool.Domain.Enum;
using Carpool.Infrastructure.Entities;
using Infrastructure.BaseDbContexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Carpool.Infrastructure.Repositories
{
    public class UserPhotoRepository(CarPoolDbContext dbContext, ILogger<UserPhotoRepository> logger) : IUserPhotoRepository
    {
        private readonly CarPoolDbContext _dbContext = dbContext;
        private readonly ILogger<UserPhotoRepository> _logger = logger;

        public async Task<List<UserPhoto>> GetUserPhotos(List<int> userIds)
        {
            var userPhotos = await _dbContext.UserPhoto
                .Where(up => userIds.Contains(up.UserId))
                .Select(q => new UserPhoto()
                {
                    UploadDate = q.UploadDate,
                    Photo = q.Photo,
                    UserId = q.UserId
                })
                .ToListAsync();

            return userPhotos;
        }

        public async Task<ServiceResult<bool>> UploadPhoto(UserPhoto userPhoto)
        {
            try
            {
                // Check if a photo already exists for the user
                var existingPhoto = await _dbContext.UserPhoto
                    .FirstOrDefaultAsync(up => up.UserId == userPhoto.UserId);

                if (existingPhoto != null)
                {
                    existingPhoto.Photo = userPhoto.Photo;
                    existingPhoto.UploadDate = DateTime.UtcNow;
                }
                else
                {
                    _dbContext.UserPhoto.Add(new UserPhotoEntity()
                    {
                        UploadDate = userPhoto.UploadDate,
                        Photo = userPhoto.Photo,
                        UserId = userPhoto.UserId
                    });
                }

                await _dbContext.SaveChangesAsync();

                return ServiceResult<bool>.Success(true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occured when uploading photo");
                return ServiceResult<bool>.Error(SystemErrorCodes.UnexpectedError);
            }
        }
    }
}
