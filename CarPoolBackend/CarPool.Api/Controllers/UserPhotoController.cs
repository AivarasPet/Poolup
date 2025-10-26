using Carpool.Application.Interfaces;
using Carpool.Application.Interfaces.Services;
using Carpool.Domain.DomainObjects;
using CarPool.Api.DTOs.UserPhoto;
using CarPool.Api.Enum;
using CarPool.Api.Mappers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using System.Net.Mime;
using Vonage.Common.Monads;

namespace CarPool.Api.Controllers
{
    [Route("api/user-photos")]
    [ApiController]
    [Authorize]
    public class UserPhotoController(IPhotoStorageService photoStorageService, IUserService userService, IUserTokenService userTokenService) : ControllerBase
    {
        private readonly IPhotoStorageService _photoStorageService = photoStorageService;
        private readonly IUserService _userService = userService;
        private readonly IUserTokenService _userTokenService = userTokenService;

        [HttpPost]
        [ApiExplorerSettings(IgnoreApi = true)]
        public async Task<ActionResult> UploadPhoto([FromForm] IFormFile file)
        {
            const int maxPhotoSize = 512_000; // 500 KB in bytes

            if (file == null || file.Length == 0)
            {
                return BadRequest(ErrorResponseFactory.Get(CarpoolApiErrorCodes.PhotoUploadCannotBeEmpty));
            }

            if (file.Length > maxPhotoSize)
            {
                return BadRequest(ErrorResponseFactory.Get(CarpoolApiErrorCodes.PhotoUploadSizeLimitReached, $"The limit is {maxPhotoSize} bytes"));
            }

            try
            {
                using var memoryStream = new MemoryStream();
                await file.CopyToAsync(memoryStream);
                byte[] fileBytes = memoryStream.ToArray();

                var userId = _userTokenService.UserId;
                var photoUrl = await _photoStorageService.SavePhotoAsync(userId, fileBytes, file.ContentType);

                // Update user info with photo URL
                var user = await _userService.GetByIdAsync(userId);
                if (user != null)
                {
                    var command = new Carpool.Application.DTOs.SaveUserInfoCommand
                    {
                        UserId = userId,
                        FirstName = user.Info?.FirstName ?? "Unknown",
                        LastName = user.Info?.LastName ?? "User",
                        ProfileUrl = photoUrl,
                        BirthDate = user.Info?.BirthDate ?? DateTime.UtcNow.AddYears(-18),
                        ProfileUrlOverrideOnLogin = false
                    };
                    await _userService.SaveInfoAsync(command);
                }

                return Ok(photoUrl);
            }
            catch (Exception)
            {
                return BadRequest(ErrorResponseFactory.Get(CarpoolApiErrorCodes.PhotoUploadFailed));
            }
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<List<UserPhotoDto>>> GetPhotos([FromQuery] List<int> userIds)
        {
            int photoFetchLimit = 5;

            if (userIds == null || userIds.Count == 0)
            {
                return BadRequest(ErrorResponseFactory.Get(CarpoolApiErrorCodes.PhotoFetchRequiresUserIds));
            }

            if (userIds.Count > photoFetchLimit)
            {
                return BadRequest(ErrorResponseFactory.Get(CarpoolApiErrorCodes.PhotoFetchLimitExceeded));
            }

            var photos = new List<UserPhotoDto>();
            
            foreach (var userId in userIds)
            {
                var user = await _userService.GetByIdAsync(userId);
                if (user?.Info?.ProfileUrl != null)
                {
                    photos.Add(new UserPhotoDto
                    {
                        UserId = userId,
                        PhotoUrl = user.Info.ProfileUrl
                    });
                }
            }

            return Ok(photos);
        }

        [HttpGet("photo/{id}")]
        public async Task<IActionResult> GetImage(int id)
        {
            var user = await _userService.GetByIdAsync(id);
            if (user?.Info?.ProfileUrl == null)
            {
                return NotFound();
            }

            // If using external photo storage (like ImgBB), redirect to the external URL
            if (user.Info.ProfileUrl.StartsWith("http"))
            {
                return Redirect(user.Info.ProfileUrl);
            }

            // For local file storage, serve the file data
            var photoExists = await _photoStorageService.PhotoExistsAsync(id);
            if (!photoExists)
            {
                return NotFound();
            }

            var photoData = await _photoStorageService.GetPhotoDataAsync(id);
            if (photoData == null)
            {
                return NotFound();
            }

            var contentType = "image/jpeg"; // Default content type
            return File(photoData, contentType);
        }
    }
}
