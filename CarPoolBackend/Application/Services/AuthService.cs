using Application.Utils;
using Carpool.Application.Interfaces;
using Carpool.Application.Objects;
using Carpool.Domain.DomainObjects;
using Carpool.Domain.Dto;
using Carpool.Domain.Enum;
using Carpool.Domain.SearchPredicates;
using Microsoft.AspNetCore.Mvc;
using System.Text.RegularExpressions;

namespace Carpool.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserService _userService;
        private readonly IUserVerifier _userVerifier;
        private readonly IUserAuthCacheService _userAuthCacheService;
        private static TimeSpan _phoneVerificationTimeout = TimeSpan.FromMinutes(10);
        private const int _verificationRequestLimitPerNumber = 3;
        private const int _verificationRequestLimit = 20;
        private static readonly Regex LithuanianPhoneNumberRegex = new Regex(
            @"^\+?370\d{7}$",
            RegexOptions.Compiled
        );

        public AuthService(IUserService userService, IUserVerifier userVerifier, IUserAuthCacheService userAuthCacheService)
        {
            _userService = userService;
            _userVerifier = userVerifier;
            _userAuthCacheService = userAuthCacheService;
        }
        public async Task<ServiceResult<bool>> RequestOTP([FromBody] PhoneLoginDto phoneLoginDto)
        {
            if(!LithuanianPhoneNumberRegex.IsMatch(phoneLoginDto.PhoneNumber))
            {
                return ServiceResult<bool>.Error(SystemErrorCodes.PhoneNumberWrongFormat);
            }

            if (_userAuthCacheService.HasExceededRequestLimit(_verificationRequestLimit, _phoneVerificationTimeout))
            {
                return ServiceResult<bool>.Error(SystemErrorCodes.TooManyVerificationRequests);
            }

            if (_userAuthCacheService.HasExceededRequestLimit(phoneLoginDto.PhoneNumber, _verificationRequestLimitPerNumber, _phoneVerificationTimeout))
            {
                return ServiceResult<bool>.Error(SystemErrorCodes.TooManyVerificationRequestsPerNumber);
            }

            var request = await _userVerifier.SendVerificationCodeAsync(phoneLoginDto.PhoneNumber);
            if (request == null)
            {
                return ServiceResult<bool>.Error(SystemErrorCodes.PhoneVerificationFailedToSend);
            }

            _userAuthCacheService.SetVerificationRequestId(phoneLoginDto.PhoneNumber, request, _phoneVerificationTimeout);
            _userAuthCacheService.TrackRequest(phoneLoginDto.PhoneNumber);

            return ServiceResult<bool>.Success(true);
        }

        public async Task<ServiceResult<string>> VerifyOTP(PhoneLoginVerificationDto phoneLoginDto, string jwtSecret)
        {
            var verificationRequestId = _userAuthCacheService.GetVerificationRequestId(phoneLoginDto.PhoneNumber);
            if (verificationRequestId == null)
            {
                return ServiceResult<string>.Error(SystemErrorCodes.PhoneVerificationRequestHasNotBeenMade);
            }

            bool isSuccess = await _userVerifier.VerifyCodeAsync(phoneLoginDto.Code, verificationRequestId);

            if (!isSuccess)
            {
                return ServiceResult<string>.Error(SystemErrorCodes.PhoneVerificationIncorrectCode);
            }

            var users = await _userService.SearchAsync(new UserFilter() { PhoneNumber = phoneLoginDto.PhoneNumber });
            var user = users.FirstOrDefault();

            if (user == null)
            {
                user = await _userService.SaveAsync(new User()
                {
                    Password = Guid.NewGuid().ToString(), // TODO: Remove password
                    PhoneNumber = phoneLoginDto.PhoneNumber,
                    Username = phoneLoginDto.PhoneNumber // TODO: Resolve username 
                });
            }

            string token = JwtUtils.GenerateJwtToken(
                user.Id.ToString(),
                jwtSecret
            );

            // TODO: remove number from cache

            return ServiceResult<string>.Success(token);
        }
    }
}
