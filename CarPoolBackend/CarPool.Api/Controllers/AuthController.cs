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

        [HttpPost("request-otp")]
        public async Task<IActionResult> RequestOTP([FromBody] PhoneLoginDto phoneLoginDto)
        {
            var result = await _phoneAuthService.RequestOTP(phoneLoginDto);

            if (result.ErrorCode != null)
            {
                return BadRequest(ErrorResponseFactory.Get(result.ErrorCode.Value));
            }

            return Ok(result.Result);
        }

        [HttpPost("verify-otp")]
        public async Task<IActionResult> VerifyOTP(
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

        [HttpPost("login-facebook-limited")]
        public async Task<IActionResult> LoginFacebookLimited(FacebookLoginDto facebookLoginDto)
        {
            var result = await _facebookAuthService.VerifyFacebookLimitedToken(facebookLoginDto.Token, _jwtOptions.JwtSecretKey);
            if(!result.IsSuccess)
            {
                return BadRequest(ErrorResponseFactory.Get(result.ErrorCode!.Value));
            }

            return Ok(result.Result);
        }

        [HttpPost("login-facebook-basic")]
        public async Task<IActionResult> LoginFacebookBasic(FacebookLoginDto facebookLoginDto)
        {
            var result = await _facebookAuthService.VerifyFacebookBasicToken(facebookLoginDto.Token, _jwtOptions.JwtSecretKey);
            if(!result.IsSuccess)
            {
                return BadRequest(ErrorResponseFactory.Get(result.ErrorCode!.Value));
            }

            return Ok(result.Result);
        }

        [HttpPost("login-apple")]
        public async Task<IActionResult> LoginApple(AppleLoginDto appleLoginDto)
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
