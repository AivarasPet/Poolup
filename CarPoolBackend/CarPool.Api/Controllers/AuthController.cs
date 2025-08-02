using Application.Utils;
using CarPool.Api.DTOs;
using CarPool.Api.DTOs.User;
using CarPool.Api.Mappers;
using CarPool.Api.Options;
using Carpool.Application.Interfaces;
using Carpool.Domain.DomainObjects;
using Carpool.Domain.Dto;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Carpool.Infrastructure.Services;

namespace CarPool.Api.Controllers
{
    [Route("api/auth")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IPhoneAuthService _phoneAuthService;
        private readonly IFacebookAuthService _facebookAuthService;
        private readonly IAppleAuthService _appleAuthService;
        private readonly JwtOptions _jwtOptions;
        public AuthController(
            IOptions<JwtOptions> jwtOptions,
            IPhoneAuthService authService,
            IFacebookAuthService facebookAuthService,
            IAppleAuthService appleAuthService)
        {
            _jwtOptions = jwtOptions.Value;
            _phoneAuthService = authService;
            _facebookAuthService = facebookAuthService;
            _appleAuthService = appleAuthService;
        }

        [HttpPost("otp")]
        public async Task<IActionResult> CreateOtp([FromBody] PhoneLoginDto phoneLoginDto)
        {
            var result = await _phoneAuthService.RequestOTP(phoneLoginDto);

            if (result.ErrorCode != null)
            {
                return BadRequest(ErrorResponseFactory.Get(result.ErrorCode.Value));
            }

            return Ok(result.Result);
        }

        [HttpPut("otp")]
        public async Task<IActionResult> VerifyOtp(
            [FromBody] PhoneLoginVerificationDto phoneLoginDto
        )
        {
            var result = await _phoneAuthService.VerifyOTP(phoneLoginDto, _jwtOptions.JwtSecretKey);

            if (result.ErrorCode != null)
            {
                return BadRequest(ErrorResponseFactory.Get(result.ErrorCode.Value));
            }

            return Ok(result.Result);
        }

        [HttpPost("sessions/facebook-limited")]
        public async Task<IActionResult> CreateFacebookLimitedSession(FacebookLoginDto facebookLoginDto)
        {
            var result = await _facebookAuthService.VerifyFacebookLimitedToken(facebookLoginDto.Token, _jwtOptions.JwtSecretKey);
            if(!result.IsSuccess)
            {
                return BadRequest(ErrorResponseFactory.Get(result.ErrorCode!.Value));
            }

            return Ok(result.Result);
        }

        [HttpPost("sessions/facebook-basic")]
        public async Task<IActionResult> CreateFacebookBasicSession(FacebookLoginDto facebookLoginDto)
        {
            var result = await _facebookAuthService.VerifyFacebookBasicToken(facebookLoginDto.Token, _jwtOptions.JwtSecretKey);
            if(!result.IsSuccess)
            {
                return BadRequest(ErrorResponseFactory.Get(result.ErrorCode!.Value));
            }

            return Ok(result.Result);
        }

        [HttpPost("sessions/apple")]
        public async Task<IActionResult> CreateAppleSession(AppleLoginDto appleLoginDto)
        {
            var result = await _appleAuthService.VerifyAppleToken(appleLoginDto.IdentityToken, _jwtOptions.JwtSecretKey);
            if(!result.IsSuccess)
            {
                return BadRequest(ErrorResponseFactory.Get(result.ErrorCode!.Value));
            }

            return Ok(result.Result);
        }
    }
}
