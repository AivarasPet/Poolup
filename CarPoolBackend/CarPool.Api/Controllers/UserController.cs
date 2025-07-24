using CarPool.Api.DTOs.User;
using CarPool.Api.Mappers;
using Carpool.Application.Interfaces;
using Carpool.Domain.DomainObjects;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CarPool.Api.Controllers
{
    [Route("api/user")]
    [ApiController]
    [Authorize]
    public class UserController : ControllerBase
    {
        private readonly IUserReviewService _userReviewService;
        private readonly IUserService _userService;
        private readonly IUserTokenService _userTokenService;

        public UserController(
            IUserReviewService userReviewService,
            IUserService userService,
            IUserTokenService userTokenService
        )
        {
            _userReviewService = userReviewService;
            _userService = userService;
            _userTokenService = userTokenService;
        }

        [HttpGet()]
        public async Task<ActionResult<UserDto>> GetUserView()
        {
            var userId = _userTokenService.UserId;

            var user = await _userService.GetByIdAsync(userId);
            if (user == null)
            {
                return NotFound();
            }

            var userReviewAverage = await _userReviewService.GetUserRating(userId);

            UserDto userViewDto = new(
                Id: user.Id,
                Email: user.Email,
                PhoneNumber: user.PhoneNumber,
                Info: user.Info != null
                    ? new UserInfoSaveDto
                    {
                        FirstName = user.Info.FirstName,
                        LastName = user.Info.LastName,
                        ProfileUrl = user.Info.ProfileUrl,
                        BirthDate = user.Info.BirthDate,
                    }
                    : null,
                Rating: userReviewAverage
            );

            return Ok(userViewDto);
        }

        [HttpPost("user-info")]
        public async Task<ActionResult<UserInfoSaveDto>> SetUserInfo([FromBody] UserInfoSaveDto userInfo)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(
                    ErrorResponseFactory.Get(
                        Enum.CarpoolApiErrorCodes.InvalidModel,
                        ModelState?.ToString() ?? ""
                    )
                );
            }

            var userInfoDomain = await _userService.SaveInfoAsync(new UserInfo()
            {
                UserId = _userTokenService.UserId,
                FirstName = userInfo.FirstName,
                LastName = userInfo.LastName,
                ProfileUrl = userInfo.ProfileUrl,
                BirthDate = userInfo.BirthDate,
            });

            return Ok(userInfo);
        }

        [HttpPost("device-token")]
        public async Task<ActionResult> RegisterDeviceToken([FromBody] DeviceTokenRegistrationDto request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(
                    ErrorResponseFactory.Get(
                        Enum.CarpoolApiErrorCodes.InvalidModel,
                        ModelState?.ToString() ?? ""
                    )
                );
            }

            if (!int.TryParse(request.UserId, out int userId))
            {
                return BadRequest(
                    ErrorResponseFactory.Get(
                        Enum.CarpoolApiErrorCodes.InvalidModel,
                        "Invalid user ID"
                    )
                );
            }

            var result = await _userService.UpdateDeviceTokenAsync(userId, request.DeviceToken, request.DeviceType);
            
            if (!result)
            {
                return NotFound(
                    ErrorResponseFactory.Get(
                        Enum.CarpoolApiErrorCodes.InvalidModel,
                        "User not found"
                    )
                );
            }

            return Ok(new { message = "Device token registered successfully" });
        }

        [HttpDelete]
        public async Task<ActionResult> DeleteUser()
        {
            var userId = _userTokenService.UserId;

            var result = await _userService.SoftDeleteUserAsync(userId);

            if (!result.IsSuccess)
            {
                return BadRequest(ErrorResponseFactory.Get(result.ErrorCode!.Value));
            }

            return Ok(new { message = "User account deleted successfully" });
        }
    }
}
