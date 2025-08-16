using System.Text.RegularExpressions;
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
    public class PhoneOtpServiceProduction : IPhoneAuthService
    {
        private readonly IUserService _userService;
        private readonly IUserVerifier _userVerifier;
        private readonly IUserAuthCacheService _userAuthCacheService;
        private static TimeSpan _phoneVerificationTimeout = TimeSpan.FromMinutes(10);
        private const int _verificationRequestLimitPerNumber = 3;
        private const int _verificationRequestLimit = 20;

        public PhoneOtpServiceProduction(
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
                new GetUsersQuery() { PhoneNumber = phoneLoginDto.PhoneNumber }
            );
            var user = users.FirstOrDefault();

            // Check if this phone number belonged to a deleted user
            if (user == null)
            {
                // Check if a deleted user exists with this phone number
                var allUsers = await _userService.SearchAsync(new GetUsersQuery()); // This excludes deleted users
                // If no active user found, check database directly for deleted users
                // For now, we'll allow new user creation, but this could be enhanced
                // to prevent immediate re-registration of deleted accounts
                
                user = await _userService.SaveAsync(
                    new User() { PhoneNumber = phoneLoginDto.PhoneNumber }
                );
            }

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
