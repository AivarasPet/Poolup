using Application.Utils;
using CarPool.Api.DTOs;
using Carpool.Application.Interfaces;
using Carpool.Domain.DomainObjects;
using InquiryAPI.Configuration;
using Microsoft.AspNetCore.Mvc;

namespace InquiryAPI.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly string _jwtSecretKey;

        public AuthController(AppConfiguration appConfiguration, IUserService userService)
        {
            _jwtSecretKey = appConfiguration.JwtSecretKey;
            _userService = userService;
        }

        [HttpPost]
        public async Task<IActionResult> Login([FromBody] LoginDTO loginDTO)
        {
            (bool, User) isUserValid = await _userService.ValidateCredentialsAsync(
                loginDTO.Username,
                loginDTO.Password
            );
            if (isUserValid.Item1)
            {
                var token = JwtUtils.GenerateJwtToken(
                    isUserValid.Item2.Id.ToString(),
                    _jwtSecretKey
                );
                return Ok(new { token });
            }

            return Unauthorized();
        }
    }
}
