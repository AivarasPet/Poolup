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
                    ? new UserInfoDto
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
        public async Task<ActionResult<UserDto>> SetUserInfo([FromBody] UserInfoDto userInfo)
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

            var userId = _userTokenService.UserId;

            var user = await _userService.GetByIdAsync(userId);
            if (user == null)
            {
                return NotFound();
            }

            user.Info = new UserInfo()
            {
                FirstName = userInfo.FirstName,
                LastName = userInfo.LastName,
                ProfileUrl = userInfo.ProfileUrl,
                BirthDate = userInfo.BirthDate,
            };

            user = await _userService.SaveAsync(user);

            var rating = await _userReviewService.GetUserRating(userId);

            UserDto userDto = new(
                Id: user.Id,
                Info: userInfo,
                PhoneNumber: user.PhoneNumber,
                Email: user.Email,
                Rating: rating
            );

            return Ok(userDto);
        }
    }
}
