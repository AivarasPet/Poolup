using CarPool.Api.DTOs.User;
using Carpool.Application.Objects;
using Carpool.Domain.Dto;
using Microsoft.AspNetCore.Mvc;

namespace Carpool.Application.Interfaces
{
    public interface IPhoneAuthService
    {
        Task<ServiceResult<JwtToken>> VerifyOTP(
            PhoneLoginVerificationDto phoneLoginDto,
            string jwtSecret
        );
        Task<ServiceResult<bool>> RequestOTP([FromBody] PhoneLoginDto phoneLoginDto);
    }
}
