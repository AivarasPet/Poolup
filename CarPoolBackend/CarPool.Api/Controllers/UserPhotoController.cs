using Carpool.Application.Interfaces;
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
    public class UserPhotoController(IUserPhotoService userPhotoService, IUserTokenService userTokenService) : ControllerBase
    {
        private readonly IUserPhotoService _userPhotoService = userPhotoService;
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

            using var memoryStream = new MemoryStream();
            await file.CopyToAsync(memoryStream);
            byte[] fileBytes = memoryStream.ToArray();     

            var serviceResult = await _userPhotoService.UploadPhoto(new UserPhoto()
            {
                UserId = _userTokenService.UserId,
                UploadDate = DateTime.UtcNow,
                Photo = fileBytes
            });

            if (!serviceResult.IsSuccess)
            {
                return BadRequest(ErrorResponseFactory.Get(serviceResult.ErrorCode!.Value));
            }

            return Ok();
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

            var result = await _userPhotoService.GetUserPhotos(userIds);
            return Ok(result.Select(q => new UserPhoto() { Photo = q.Photo, UserId = q.UserId }).ToList());
        }

        [HttpGet("photo/{id}")]
        public async Task<IActionResult> GetImage(int id)
        {
            var result = await _userPhotoService.GetUserPhotos(new List<int> { id });

            if(result.Count == 0)
            {
                return NotFound();
            }

            var contentType = "image/jpeg"; // Change based on image type (e.g., "image/png")

            return File(result[0].Photo, contentType);
        }
    }
}
