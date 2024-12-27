using Carpool.Application.Interfaces;
using Carpool.Domain.Dto;
using CarPool.Api.DTOs.User;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CarPool.Api.Controllers
{
    [Route("api/users")]
    [ApiController]
    [Authorize]
    public class UsersController : ControllerBase
    {
        private readonly IUserReviewService _userReviewService;
        private readonly IUserService _userService;

        public UsersController(IUserReviewService userReviewService, IUserService userService)
        {
            _userReviewService = userReviewService;
            _userService = userService;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<UserViewDto>> GetUserView(int id)
        {
            var user = await _userService.GetByIdAsync(id);
            var userReviewAverage = await _userReviewService.GetUserReviewAverage(id);
            
            UserViewDto userViewDto = new()
            {
               Username = user.Username,
               UserReviewAverage = userReviewAverage,
            };

            return Ok(userViewDto);
        }
    }
}
