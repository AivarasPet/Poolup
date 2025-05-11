using System.Text.RegularExpressions;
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
    public class PhoneAuthService : IPhoneAuthService
    {
        private readonly IUserService _userService;
        private readonly IUserVerifier _userVerifier;
        private readonly IUserAuthCacheService _userAuthCacheService;
        private static TimeSpan _phoneVerificationTimeout = TimeSpan.FromMinutes(10);
        private const int _verificationRequestLimitPerNumber = 3;
        private const int _verificationRequestLimit = 20;

        public PhoneAuthService(
            IUserService userService,
            IUserVerifier userVerifier,
            IUserAuthCacheService userAuthCacheService
        )
        {
            _userService = userService;
            _userVerifier = userVerifier;
            _userAuthCacheService = userAuthCacheService;
        }

        public async Task<ServiceResult<bool>> RequestOTP([FromBody] PhoneLoginDto phoneLoginDto)
        {
            if (
                _userAuthCacheService.HasExceededRequestLimit(
                    _verificationRequestLimit,
                    _phoneVerificationTimeout
                )
            )
            {
                return ServiceResult<bool>.Error(SystemErrorCodes.TooManyVerificationRequests);
            }

            if (
                _userAuthCacheService.HasExceededRequestLimit(
                    phoneLoginDto.PhoneNumber,
                    _verificationRequestLimitPerNumber,
                    _phoneVerificationTimeout
                )
            )
            {
                return ServiceResult<bool>.Error(
                    SystemErrorCodes.TooManyVerificationRequestsPerNumber
                );
            }

            var request = await _userVerifier.SendVerificationCodeAsync(phoneLoginDto.PhoneNumber);
            if (request == null)
            {
                return ServiceResult<bool>.Error(SystemErrorCodes.PhoneVerificationFailedToSend);
            }

            _userAuthCacheService.SetVerificationRequestId(
                phoneLoginDto.PhoneNumber,
                request,
                _phoneVerificationTimeout
            );
            _userAuthCacheService.TrackRequest(phoneLoginDto.PhoneNumber);

            return ServiceResult<bool>.Success(true);
        }

        public async Task<ServiceResult<JwtToken>> VerifyOTP(
            PhoneLoginVerificationDto phoneLoginDto,
            string jwtSecret
        )
        {
            var verificationRequestId = _userAuthCacheService.GetVerificationRequestId(
                phoneLoginDto.PhoneNumber
            );
            if (verificationRequestId == null)
            {
                return ServiceResult<JwtToken>.Error(
                    SystemErrorCodes.PhoneVerificationRequestHasNotBeenMade
                );
            }

            bool isSuccess = await _userVerifier.VerifyCodeAsync(
                phoneLoginDto.Code,
                verificationRequestId
            );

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
                new User() { PhoneNumber = phoneLoginDto.PhoneNumber }
            );

            var jwtToken = JwtUtils.GenerateJwtToken(user.Id.ToString(), jwtSecret);

            // todo Remove the phone number from the cache after verification

            return ServiceResult<JwtToken>.Success(jwtToken);
        }

        public Task<ServiceResult<JwtToken>> VerifyFacebookLimitedToken(string userAccessToken, string jwtSecret)
        {
            throw new NotImplementedException();
        }
    }
}
