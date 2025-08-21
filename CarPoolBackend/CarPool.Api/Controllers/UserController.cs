using AutoMapper;
using CarPool.Api.DTOs.Responses;
using CarPool.Api.DTOs.User;
using CarPool.Api.Mappers;
using Carpool.Application.DTOs;
using Carpool.Application.DTOs.Trips;
using Carpool.Application.Interfaces;
using Carpool.Application.Queries;
using Carpool.Domain.DomainObjects;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CarPool.Api.Controllers
{
    [Route("api/users")]
    [ApiController]
    [Authorize]
    public class UserController : ControllerBase
    {
        private readonly IUserReviewService _userReviewService;
        private readonly IUserService _userService;
        private readonly IUserTokenService _userTokenService;
        private readonly IArchivedTripService _archivedTripService;
        private readonly IMapper _mapper;

        public UserController(
            IUserReviewService userReviewService,
            IUserService userService,
            IUserTokenService userTokenService,
            IArchivedTripService archivedTripService,
            IMapper mapper
        )
        {
            _userReviewService = userReviewService;
            _userService = userService;
            _userTokenService = userTokenService;
            _archivedTripService = archivedTripService;
            _mapper = mapper;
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
            var userRatingDto = _mapper.Map<Carpool.Application.DTOs.UserRatingDto>(userReviewAverage);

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
                Rating: userRatingDto
            );

            return Ok(userViewDto);
        }

        [HttpGet("{userId}")]
        public async Task<ActionResult<Carpool.Application.DTOs.UserPreviewDto>> GetUserPreview(int userId)
        {
            var userPreviewServiceDto = await _userService.GetUserPreviewAsync(userId);
            if (userPreviewServiceDto == null)
            {
                return NotFound(ErrorResponseFactory.Get(Enum.CarpoolApiErrorCodes.UserNotFound));
            }

            var userPreviewDto = _mapper.Map<Carpool.Application.DTOs.UserPreviewDto>(userPreviewServiceDto);
            return Ok(userPreviewDto);
        }

        [HttpPost("info")]
        public async Task<ActionResult<UserInfoResponseDto>> SetUserInfo([FromBody] UserInfoSaveDto userInfo)
        {
            // Convert API DTO to Application Command DTO
            var command = _mapper.Map<SaveUserInfoCommand>(userInfo);
            command.UserId = _userTokenService.UserId;

            // Call application service
            var serviceDto = await _userService.SaveInfoAsync(command);

            // Convert Application Service DTO to API Response DTO
            var apiResponse = _mapper.Map<UserInfoResponseDto>(serviceDto);

            return Ok(apiResponse);
        }

        [HttpPost("device-tokens")]
        public async Task<ActionResult> RegisterDeviceToken([FromBody] DeviceTokenRegistrationDto request)
        {
            var userId = _userTokenService.UserId;

            var result = await _userService.UpdateDeviceTokenAsync(userId, request.DeviceToken);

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

        [HttpGet("{userId}/trip-history")]
        public async Task<ActionResult<PagedResponseDto<UserTripDto>>> GetUserTripHistory(
            int userId, 
            [FromQuery] int currentPage = 1, 
            [FromQuery] int pageSize = 20)
        {
            // Validate page size
            if (pageSize < 10 || pageSize > 50)
            {
                return BadRequest(ErrorResponseFactory.Get(
                    Enum.CarpoolApiErrorCodes.InvalidModel, 
                    "Page size must be between 10 and 50"));
            }

            // Check if user exists
            var user = await _userService.GetByIdAsync(userId);
            if (user == null)
            {
                return NotFound(ErrorResponseFactory.Get(Enum.CarpoolApiErrorCodes.UserNotFound));
            }

            // Create query for the specified user
            var query = new GetArchivedTripsQuery
            {
                UserId = userId,
                CurrentPage = currentPage,
                PageSize = pageSize
            };
            
            // Call application service
            var serviceResult = await _archivedTripService.GetUserArchivedTripsPagedAsync(query);
            
            // Convert Application Service DTO to API Response DTO
            var apiResult = new PagedResponseDto<UserTripDto>
            {
                Items = _mapper.Map<List<UserTripDto>>(serviceResult.Items),
                TotalCount = serviceResult.TotalCount,
                Page = serviceResult.Page,
                PageSize = serviceResult.PageSize,
                TotalPages = serviceResult.TotalPages,
                HasNext = serviceResult.HasNext,
                HasPrevious = serviceResult.HasPrevious
            };
            
            return Ok(apiResult);
        }

        [HttpGet("{userId}/reviews")]
        public async Task<ActionResult<List<UserReviewListItemDto>>> GetUserReviews(int userId)
        {
            // Check if user exists
            var user = await _userService.GetByIdAsync(userId);
            if (user == null)
            {
                return NotFound(ErrorResponseFactory.Get(Enum.CarpoolApiErrorCodes.UserNotFound));
            }

            var userReviews = await _userReviewService.GetList(userId);
            return Ok(userReviews);
        }
    }
}
