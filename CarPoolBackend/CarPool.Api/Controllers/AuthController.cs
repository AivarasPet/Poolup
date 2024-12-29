using Application.Utils;
using Carpool.Application.Interfaces;
using Carpool.Domain.DomainObjects;
using Carpool.Domain.Dto;
using Carpool.Domain.SearchPredicates;
using CarPool.Api.DTOs;
using CarPool.Api.Enum;
using CarPool.Api.Mappers;
using CarPool.Api.Options;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace CarPool.Api.Controllers
{
    [Route("api/auth")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly IUserVerifier _userVerifier;
        private readonly IUserAuthCacheService _userAuthCacheService;
        private readonly JwtOptions _jwtOptions;
        private static TimeSpan _phoneVerificationTimeout = TimeSpan.FromMinutes(10);
        private const int _verificationRequestLimit = 3;

        public AuthController(IUserService userService, IOptions<JwtOptions> jwtOptions, IUserVerifier userVerifier, IUserAuthCacheService userAuthCacheService)
        {
            _userService = userService;
            _jwtOptions = jwtOptions.Value;
            _userVerifier = userVerifier;
            _userAuthCacheService = userAuthCacheService;
        }

        [HttpPost("request-otp")]
        public async Task<IActionResult> RequestOTP([FromBody] PhoneLoginDto phoneLoginDto)
        {
            if (_userAuthCacheService.HasExceededRequestLimit(phoneLoginDto.PhoneNumber, _verificationRequestLimit, _phoneVerificationTimeout))
            {
                return BadRequest(ErrorResponseFactory.Get(CarpoolApiErrorCodes.TooManyVerificationRequests));
            }

            var request = await _userVerifier.SendVerificationCodeAsync(phoneLoginDto.PhoneNumber);
            if(request == null)
            {
                return BadRequest(ErrorResponseFactory.Get(CarpoolApiErrorCodes.PhoneVerificationFailedToSend));
            }

            _userAuthCacheService.SetVerificationRequestId(phoneLoginDto.PhoneNumber, request, _phoneVerificationTimeout);
            _userAuthCacheService.TrackRequest(phoneLoginDto.PhoneNumber);

            return Ok();
        }

        [HttpPost("verify-otp")]
        public async Task<IActionResult> VerifyOTP([FromBody] PhoneLoginVerificationDto phoneLoginDTO)
        {
            var verificationRequestId = _userAuthCacheService.GetVerificationRequestId(phoneLoginDTO.PhoneNumber);
            if (verificationRequestId == null)
            {
                return BadRequest(ErrorResponseFactory.Get(CarpoolApiErrorCodes.PhoneVerificationRequestHasNotBeenMade));
            }

            bool isSuccess = await _userVerifier.VerifyCodeAsync(phoneLoginDTO.Code, verificationRequestId);

            if (!isSuccess)
            {
                return BadRequest(ErrorResponseFactory.Get(CarpoolApiErrorCodes.PhoneVerificationIncorrectCode));
            }

            var users = await _userService.SearchAsync(new UserFilter() { PhoneNumber = phoneLoginDTO.PhoneNumber });
            var user = users.FirstOrDefault();

            if (user == null)
            {
                user = await _userService.SaveAsync(new User()
                {
                    Password = "temp", // TODO: Remove password
                    PhoneNumber = phoneLoginDTO.PhoneNumber,
                    Username = phoneLoginDTO.PhoneNumber // TODO: Resolve username 
                });
            }

            var token = JwtUtils.GenerateJwtToken(
                user.Id.ToString(),
                _jwtOptions.JwtSecretKey
            );

            // TODO: remove number from cache

            return Ok(new { token });
        }


        [HttpPost]
        public async Task<IActionResult> Login([FromBody] LoginDTO loginDTO)
        {
            (bool, User?) isUserValid = await _userService.ValidateCredentialsAsync(
                loginDTO.Username,
                loginDTO.Password
            );
            if (isUserValid.Item1)
            {
                var token = JwtUtils.GenerateJwtToken(
                    isUserValid.Item2!.Id.ToString(),
                    _jwtOptions.JwtSecretKey
                );
                return Ok(new { token });
            }

            return Unauthorized();
        }
    }
}
