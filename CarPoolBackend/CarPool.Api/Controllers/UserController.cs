using CarPool.Api.DTOs.User;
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
        public async Task<ActionResult<UserViewDto>> GetUserView()
        {
            var userId = _userTokenService.UserId;

            var user = await _userService.GetByIdAsync(userId);
            if (user == null)
            {
                return NotFound();
            }

            var userReviewAverage = await _userReviewService.GetUserReview(userId);

            UserViewDto userViewDto = new(
                Id: user.Id,
                Info: user.Info != null
                    ? new UserInfoDto(
                        FirstName: user.Info.FirstName,
                        LastName: user.Info.LastName,
                        PhoneNumber: user.Info.PhoneNumber,
                        Email: user.Info.Email,
                        ProfileUrl: user.Info.ProfileUrl,
                        BirthDate: user.Info.BirthDate
                    )
                    : null,
                IsEmailVerified: user.IsEmailVerified,
                IsPhoneVerified: user.IsPhoneVerified,
                UserReviewAverage: userReviewAverage
            );

            return Ok(userViewDto);
        }

        [HttpPost("user-info")]
        public async Task<ActionResult<UserViewDto>> SetUserInfo([FromBody] UserInfoDto userInfo)
        {
            var userId = _userTokenService.UserId;

            var user = await _userService.GetByIdAsync(userId);
            if (user == null)
            {
                return NotFound();
            }

            var userReviewAverage = await _userReviewService.GetUserReview(userId);

            user.Info = new UserInfo()
            {
                FirstName = userInfo.FirstName,
                LastName = userInfo.LastName,
                PhoneNumber = userInfo.PhoneNumber,
                Email = userInfo.Email,
                ProfileUrl = userInfo.ProfileUrl,
                BirthDate = userInfo.BirthDate,
            };

            user = await _userService.SaveAsync(user);

            UserViewDto userViewDto = new(
                Id: user.Id,
                Info: userInfo,
                IsEmailVerified: user.IsEmailVerified,
                IsPhoneVerified: user.IsPhoneVerified,
                UserReviewAverage: userReviewAverage
            );

            return Ok(userViewDto);
        }
    }
}
