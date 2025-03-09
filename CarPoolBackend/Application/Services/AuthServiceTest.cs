using Application.Utils;
using CarPool.Api.DTOs.User;
using Carpool.Application.Interfaces;
using Carpool.Application.Objects;
using Carpool.Domain.DomainObjects;
using Carpool.Domain.Dto;
using Carpool.Domain.Enum;
using Carpool.Domain.Filters;
using Microsoft.AspNetCore.Mvc;

namespace Carpool.Application.Services
{
    public class AuthServiceTest(IUserService userService) : IAuthService
    {
        private readonly IUserService _userService = userService;

        public async Task<ServiceResult<bool>> RequestOTP([FromBody] PhoneLoginDto phoneLoginDto)
        {
            return ServiceResult<bool>.Success(true);
        }

        public async Task<ServiceResult<JwtToken>> VerifyOTP(
            PhoneLoginVerificationDto phoneLoginDto,
            string jwtSecret
        )
        {
            bool isSuccess = phoneLoginDto.Code == "1111";

            if (!isSuccess)
            {
                return ServiceResult<JwtToken>.Error(
                    SystemErrorCodes.PhoneVerificationIncorrectCode
                );
            }

            var users = await _userService.SearchAsync(
                new UserFilter() { PhoneNumber = phoneLoginDto.PhoneNumber }
            );
            var user = users.FirstOrDefault();

            user ??= await _userService.SaveAsync(
                new User()
                {
                    IsPhoneVerified = true,
                    Info = new UserInfo() { PhoneNumber = phoneLoginDto.PhoneNumber },
                }
            );

            var jwtToken = JwtUtils.GenerateJwtToken(user.Id.ToString(), jwtSecret);

            // todo Remove the phone number from the cache after verification

            return ServiceResult<JwtToken>.Success(jwtToken);
        }
    }
}
