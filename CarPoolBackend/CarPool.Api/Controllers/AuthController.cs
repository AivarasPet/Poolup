using Application.Utils;
using Carpool.Application.Interfaces;
using Carpool.Domain.DomainObjects;
using Carpool.Domain.Dto;
using CarPool.Api.DTOs;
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
        private readonly IAuthService _authService;
        private readonly JwtOptions _jwtOptions;

        public AuthController(IUserService userService, IOptions<JwtOptions> jwtOptions, IAuthService authService)
        {
            _userService = userService;
            _jwtOptions = jwtOptions.Value;
            _authService = authService;
        }

        [HttpPost("request-otp")]
        public async Task<IActionResult> RequestOTP([FromBody] PhoneLoginDto phoneLoginDto)
        {
            var result = await _authService.RequestOTP(phoneLoginDto);

            if (result.ErrorCode != null)
            {
                return BadRequest(ErrorResponseFactory.Get(result.ErrorCode.Value));
            }

            return Ok(result.Result);
        }

        [HttpPost("verify-otp")]
        public async Task<IActionResult> VerifyOTP([FromBody] PhoneLoginVerificationDto phoneLoginDto)
        {
            var result = await _authService.VerifyOTP(phoneLoginDto, _jwtOptions.JwtSecretKey);

            if (result.ErrorCode != null)
            {
                return BadRequest(ErrorResponseFactory.Get(result.ErrorCode.Value));
            }

            return Ok(new { result.Result });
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
                return Ok(
                    new
                    {
                        userId = isUserValid.Item2.Id,
                        fullName = isUserValid.Item2.Username,
                        token,
                    }
                );
            }

            return Unauthorized();
        }
    }
}
