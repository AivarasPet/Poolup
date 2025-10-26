using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Globalization;
using Microsoft.IdentityModel.Tokens;
using Application.Utils;
using Carpool.Application.Interfaces;
using Carpool.Application.Interfaces.Services;
using Carpool.Application.Objects;
using Carpool.Domain.Enum;
using Carpool.Infrastructure.Options;
using CarPool.Api.DTOs.User;
using Carpool.Application.DTOs;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Carpool.Infrastructure.Services
{
    public class FacebookTokenValidator : IFacebookAuthService
    {
        private readonly FacebookAppOptions _facebookAppOptions;
        private readonly IFacebookGraphApiService _graphApiService;
        private readonly IFacebookUserService _facebookUserService;
        private readonly IProfilePictureService _profilePictureService;
        private readonly ILogger<FacebookTokenValidator> _logger;
        private readonly HttpClient _httpClient;

        public FacebookTokenValidator(
            IOptions<FacebookAppOptions> facebookAppOptions,
            IFacebookGraphApiService graphApiService,
            IFacebookUserService facebookUserService,
            IProfilePictureService profilePictureService,
            ILogger<FacebookTokenValidator> logger,
            HttpClient httpClient)
        {
            _facebookAppOptions = facebookAppOptions.Value;
            _graphApiService = graphApiService;
            _facebookUserService = facebookUserService;
            _profilePictureService = profilePictureService;
            _logger = logger;
            _httpClient = httpClient;
        }

        private async Task<(bool Success, JsonWebKeySet? Jwks)> GetFacebookJwksAsync()
        {
            using var httpClient = new HttpClient();
            var response = await httpClient.GetAsync("https://www.facebook.com/.well-known/oauth/openid/jwks/");
            
            if (!response.IsSuccessStatusCode)
            {
                _logger.LogError("Failed to retrieve Facebook JWKS. Status: {StatusCode}", response.StatusCode);
                return (false, null);
            }
            
            var jwksJson = await response.Content.ReadAsStringAsync();
            return (true, new JsonWebKeySet(jwksJson));
        }

        private async Task<(bool IsValid, ClaimsPrincipal? Principal, bool IsExpired)> ValidateLimitedLoginTokenAsync(string authenticationToken)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            
            // First, try to read the token without validation
            if (!tokenHandler.CanReadToken(authenticationToken))
            {
                _logger.LogWarning("Invalid JWT token format");
                return (false, null, false);
            }
            
            var jsonToken = tokenHandler.ReadJwtToken(authenticationToken);
            
            // Get JWKS from Facebook
            var (jwksSuccess, jwks) = await GetFacebookJwksAsync();
            if (!jwksSuccess || jwks == null)
            {
                return (false, null, false);
            }
            
            var validationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidIssuer = "https://www.facebook.com",
                ValidateAudience = true,
                ValidAudience = _facebookAppOptions.AppId,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                IssuerSigningKeys = jwks.Keys,
                ClockSkew = TimeSpan.FromMinutes(5)
            };
            
            // Validate the token
            try
            {
                var principal = tokenHandler.ValidateToken(authenticationToken, validationParameters, out var validatedToken);
                return (true, principal, false);
            }
            catch (SecurityTokenExpiredException ex)
            {
                _logger.LogWarning("Facebook Limited Login token has expired: {Error}", ex.Message);
                return (false, null, true);
            }
            catch (SecurityTokenException ex)
            {
                _logger.LogWarning("Facebook Limited Login token validation failed: {Error}", ex.Message);
                return (false, null, false);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error during Facebook token validation");
                return (false, null, false);
            }
        }



        public async Task<ServiceResult<AuthResponse>> VerifyFacebookBasicToken(string accessToken, string jwtSecret)
        {
            var validationResult = await _graphApiService.ValidateAccessTokenAsync(accessToken);
            if (!validationResult.IsSuccess || !validationResult.Result)
            {
                return ServiceResult<AuthResponse>.Error(validationResult.ErrorCode ?? SystemErrorCodes.FacebookTokenInvalid);
            }

            var userDataResult = await _graphApiService.GetUserDataAsync(accessToken);
            if (!userDataResult.IsSuccess || string.IsNullOrEmpty(userDataResult.Result?.FacebookId))
            {
                return ServiceResult<AuthResponse>.Error(userDataResult.ErrorCode ?? SystemErrorCodes.FacebookTokenInvalid);
            }

            var userData = userDataResult.Result;
            var (firstName, lastName) = ParseName(userData.Name);

            var userResult = await _facebookUserService.GetOrCreateUserFromFacebookDataAsync(
                userData.FacebookId!, userData.Email, firstName, lastName);
            
            if (!userResult.IsSuccess)
            {
                return ServiceResult<AuthResponse>.Error(userResult.ErrorCode!.Value);
            }

            if (userResult.Result!.ProfileUrlOverrideOnLogin)
            {
                await _profilePictureService.UpdateProfilePictureIfNeededAsync(
                    userResult.Result.UserId, userData.PictureUrl);
            }

            var token = JwtUtils.GenerateJwtToken(userResult.Result.UserId.ToString(), jwtSecret);
            var authResponse = new AuthResponse(
                token.AccessToken,
                token.RefreshToken, 
                token.AccessTokenExpiresAt,
                token.RefreshTokenExpiresAt,
                userResult.Result.IsNewUser
            );
            return ServiceResult<AuthResponse>.Success(authResponse);
        }

        private static (string? firstName, string? lastName) ParseName(string? fullName)
        {
            if (string.IsNullOrEmpty(fullName))
                return (null, null);

            var nameParts = fullName.Split(' ', 2);
            var firstName = nameParts.Length > 0 ? nameParts[0] : null;
            var lastName = nameParts.Length > 1 ? nameParts[1] : null;
            return (firstName, lastName);
        }

        public async Task<ServiceResult<AuthResponse>> VerifyFacebookLimitedToken(string authenticationToken, string jwtSecret)
        {
            var (isValid, principal, isExpired) = await ValidateLimitedLoginTokenAsync(authenticationToken);
            
            if (!isValid || principal == null)
            {
                return ServiceResult<AuthResponse>.Error(isExpired ? 
                    SystemErrorCodes.FacebookTokenExpired : 
                    SystemErrorCodes.FacebookTokenInvalid);
            }

            var claims = ExtractClaimsFromPrincipal(principal);
            if (string.IsNullOrEmpty(claims.FacebookId))
            {
                return ServiceResult<AuthResponse>.Error(SystemErrorCodes.FacebookTokenInvalid);
            }

            var userResult = await _facebookUserService.GetOrCreateUserFromFacebookDataAsync(
                claims.FacebookId, claims.Email, claims.FirstName, claims.LastName, claims.BirthDate);
            
            if (!userResult.IsSuccess)
            {
                return ServiceResult<AuthResponse>.Error(userResult.ErrorCode!.Value);
            }

            if (userResult.Result!.ProfileUrlOverrideOnLogin)
            {
                await _profilePictureService.UpdateProfilePictureIfNeededAsync(
                    userResult.Result.UserId, claims.PictureUrl);
            }

            var token = JwtUtils.GenerateJwtToken(userResult.Result.UserId.ToString(), jwtSecret);
            var authResponse = new AuthResponse(
                token.AccessToken,
                token.RefreshToken, 
                token.AccessTokenExpiresAt,
                token.RefreshTokenExpiresAt,
                userResult.Result.IsNewUser
            );
            return ServiceResult<AuthResponse>.Success(authResponse);
        }

        private static LimitedLoginClaims ExtractClaimsFromPrincipal(ClaimsPrincipal principal)
        {
            var facebookId = principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var givenName = principal.FindFirst(ClaimTypes.GivenName)?.Value;
            var surname = principal.FindFirst(ClaimTypes.Surname)?.Value;
            var email = principal.FindFirst(ClaimTypes.Email)?.Value;
            var pictureUrl = principal.FindFirst("picture")?.Value;
            var birthDate = principal.FindFirst("user_birthday")?.Value;

            return new LimitedLoginClaims
            {
                FacebookId = facebookId,
                FirstName = givenName,
                LastName = surname,
                Email = email,
                PictureUrl = pictureUrl,
                BirthDate = birthDate
            };
        }

        private class LimitedLoginClaims
        {
            public string? FacebookId { get; set; }
            public string? FirstName { get; set; }
            public string? LastName { get; set; }
            public string? Email { get; set; }
            public string? PictureUrl { get; set; }
            public string? BirthDate { get; set; }
        }
    }

}
