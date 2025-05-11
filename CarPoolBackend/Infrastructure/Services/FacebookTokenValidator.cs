using System.Text.Json;
using Application.Utils;
using Carpool.Application.Interfaces;
using Carpool.Application.Interfaces.Repositories;
using Carpool.Application.Objects;
using Carpool.Application.Services;
using Carpool.Domain.DomainObjects;
using Carpool.Domain.Dto;
using Carpool.Domain.Enum;
using Carpool.Infrastructure.Options;
using CarPool.Api.DTOs.User;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Carpool.Infrastructure.Services
{
    public class FacebookTokenValidator : IFacebookAuthService
    {
        private readonly FacebookAppOptions _facebookAppOptions;
        private readonly IUserRepository _userRepository;
        private readonly IUserService _userService;
        private readonly ILogger<FacebookTokenValidator> _logger;

        public FacebookTokenValidator(IOptions<FacebookAppOptions> facebookAppOptions, IUserRepository userRepository, ILogger<FacebookTokenValidator> logger, IUserService userService)
        {
            _facebookAppOptions = facebookAppOptions.Value;
            _userRepository = userRepository;
            _logger = logger;
            _userService = userService;
        }

        private async Task<(bool, string?)> ValidateAccessTokenAsync(string userAccessToken)
        {
            using var httpClient = new HttpClient();

            // Create the app access token
            var appAccessToken = $"{_facebookAppOptions.AppId}|{_facebookAppOptions.AppSecret}";

            // Validate the user's access token
            var response = await httpClient.GetAsync(
                $"https://graph.facebook.com/debug_token?input_token={userAccessToken}&access_token={appAccessToken}");

            if (!response.IsSuccessStatusCode)
            {
                return (false, null);
            }

            var json = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(json);

            var isValid = doc.RootElement
                             .GetProperty("data")
                             .GetProperty("is_valid")
                             .GetBoolean();

            var appIdFromToken = doc.RootElement
                                    .GetProperty("data")
                                    .GetProperty("app_id")
                                    .GetString();

            // Check if the app Id from the token matches our Facebook app's Id
            isValid = isValid && appIdFromToken == _facebookAppOptions.AppId;

            return (isValid, isValid ? doc.RootElement.GetProperty("data").GetProperty("user_id").GetString() : null);
        }

        public async Task<ServiceResult<JwtToken>> VerifyFacebookLimitedToken(string userAccessToken, string jwtSecret)
        {
            var (isValid, facebookId) = await ValidateAccessTokenAsync(userAccessToken);
            if(!isValid)
            {
                return ServiceResult<JwtToken>.Error(SystemErrorCodes.FacebookTokenInvalid);
            }

            // Consider using cache here:
            var userId = await _userRepository.GetByFacebookId(facebookId!);

            if (userId is null)
            {
                var user = await _userService.SaveAsync(new User() { FacebookId = facebookId });
                userId = user.Id;
            }

            var token = JwtUtils.GenerateJwtToken(userId.Value.ToString(), jwtSecret);
            return ServiceResult<JwtToken>.Success(token);
        }
    }

}
