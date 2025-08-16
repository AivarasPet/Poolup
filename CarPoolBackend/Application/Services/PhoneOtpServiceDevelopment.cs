using Application.Utils;
using CarPool.Api.DTOs.User;
using Carpool.Application.Interfaces;
using Carpool.Application.Objects;
using Carpool.Domain.DomainObjects;
using Carpool.Application.DTOs;
using Carpool.Domain.Enum;
using Carpool.Application.Queries;
using Microsoft.AspNetCore.Mvc;

namespace Carpool.Application.Services
{
    public class PhoneOtpServiceDevelopment(IUserService userService) : IPhoneAuthService
    {
        private readonly IUserService _userService = userService;

        public Task<ServiceResult<bool>> RequestOTP([FromBody] PhoneLoginDto phoneLoginDto)
        {
            return Task.FromResult(ServiceResult<bool>.Success(true));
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
                new GetUsersQuery() { PhoneNumber = phoneLoginDto.PhoneNumber }
            );
            var user = users.FirstOrDefault();

            user ??= await _userService.SaveAsync(
                new User() { PhoneNumber = phoneLoginDto.PhoneNumber }
            );

            var jwtToken = JwtUtils.GenerateJwtToken(user.Id.ToString(), jwtSecret);

            // todo Remove the phone number from the cache after verification

            return ServiceResult<JwtToken>.Success(jwtToken);
        }
    }
}
