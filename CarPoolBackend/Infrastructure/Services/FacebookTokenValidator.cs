using System.Text.Json;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Cryptography;
using System.Security.Claims;
using System.Globalization;
using Microsoft.IdentityModel.Tokens;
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
        private readonly IUserPhotoService _userPhotoService;
        private readonly ILogger<FacebookTokenValidator> _logger;
        private readonly HttpClient _httpClient;

        public FacebookTokenValidator(IOptions<FacebookAppOptions> facebookAppOptions, IUserRepository userRepository, ILogger<FacebookTokenValidator> logger, IUserService userService, IUserPhotoService userPhotoService, HttpClient httpClient)
        {
            _facebookAppOptions = facebookAppOptions.Value;
            _userRepository = userRepository;
            _logger = logger;
            _userService = userService;
            _userPhotoService = userPhotoService;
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

        private async Task<(bool Success, byte[]? ImageData)> DownloadProfilePictureAsync(string pictureUrl)
        {
            try
            {
                var response = await _httpClient.GetAsync(pictureUrl);
                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning("Failed to download profile picture. Status: {StatusCode}", response.StatusCode);
                    return (false, null);
                }

                var imageData = await response.Content.ReadAsByteArrayAsync();
                return (true, imageData);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error downloading profile picture from {PictureUrl}", pictureUrl);
                return (false, null);
            }
        }

        private bool ShouldUpdateProfilePicture(List<UserPhoto> existingPhotos)
        {
            if (!existingPhotos.Any())
                return true;

            // Only update if last photo is older than 7 days
            var lastPhotoDate = existingPhotos.Max(p => p.UploadDate);
            return DateTime.UtcNow - lastPhotoDate > TimeSpan.FromDays(7);
        }

        public async Task<ServiceResult<JwtToken>> VerifyFacebookLimitedToken(string authenticationToken, string jwtSecret)
        {
            var (isValid, principal, isExpired) = await ValidateLimitedLoginTokenAsync(authenticationToken);
            
            if (!isValid || principal == null)
            {
                if (isExpired)
                {
                    return ServiceResult<JwtToken>.Error(SystemErrorCodes.FacebookTokenExpired);
                }
                return ServiceResult<JwtToken>.Error(SystemErrorCodes.FacebookTokenInvalid);
            }

            // Extract all claims
            var facebookId = principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var givenName = principal.FindFirst(ClaimTypes.GivenName)?.Value;
            var surname = principal.FindFirst(ClaimTypes.Surname)?.Value;
            var email = principal.FindFirst(ClaimTypes.Email)?.Value;
            var pictureUrl = principal.FindFirst("picture")?.Value;
            var birthdayStr = principal.FindFirst("user_birthday")?.Value;

            if (string.IsNullOrEmpty(facebookId))
            {
                return ServiceResult<JwtToken>.Error(SystemErrorCodes.FacebookTokenInvalid);
            }

            // Parse birthday
            DateTime? birthDate = null;
            if (!string.IsNullOrEmpty(birthdayStr))
            {
                if (DateTime.TryParseExact(birthdayStr, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsedDate))
                {
                    birthDate = parsedDate;
                }
            }

            // Get or create user
            var userId = await _userRepository.GetByFacebookId(facebookId);
            bool isNewUser = userId == null;

            if (isNewUser)
            {
                // Create new user with Limited Login data
                var newUser = new User 
                { 
                    FacebookId = facebookId,
                    Email = email
                };
                
                // Create UserInfo with Facebook data
                if (!string.IsNullOrEmpty(givenName) || !string.IsNullOrEmpty(surname))
                {
                    newUser.Info = new UserInfo
                    {
                        FirstName = givenName ?? "Facebook",
                        LastName = surname ?? "User",
                        BirthDate = birthDate ?? DateTime.UtcNow.AddYears(-18)
                    };
                }
                
                var savedUser = await _userService.SaveAsync(newUser);
                userId = savedUser.Id;
                
                _logger.LogInformation("Created new user from Facebook Limited Login: {FacebookId}", facebookId);
            }
            else
            {
                // Update existing user with latest Facebook data if needed
                var existingUser = await _userRepository.GetByIdAsync(userId.Value);
                if (existingUser != null)
                {
                    bool needsUpdate = false;
                    
                    // Update email if not set
                    if (string.IsNullOrEmpty(existingUser.Email) && !string.IsNullOrEmpty(email))
                    {
                        existingUser.Email = email;
                        needsUpdate = true;
                    }
                    
                    // Update name if not set
                    if (existingUser.Info == null && (!string.IsNullOrEmpty(givenName) || !string.IsNullOrEmpty(surname)))
                    {
                        existingUser.Info = new UserInfo
                        {
                            FirstName = givenName ?? "Facebook",
                            LastName = surname ?? "User",
                            BirthDate = birthDate ?? DateTime.UtcNow.AddYears(-18)
                        };
                        needsUpdate = true;
                    }
                    
                    if (needsUpdate)
                    {
                        await _userService.SaveAsync(existingUser);
                        _logger.LogInformation("Updated user data from Facebook Limited Login: {FacebookId}", facebookId);
                    }
                }
                
                _logger.LogInformation("Existing user authenticated via Facebook Limited Login: {FacebookId}", facebookId);
            }

            // Handle profile picture download
            if (!string.IsNullOrEmpty(pictureUrl) && userId.HasValue)
            {
                var existingPhotos = await _userPhotoService.GetUserPhotos(new List<int> { userId.Value });
                
                if (ShouldUpdateProfilePicture(existingPhotos))
                {
                    var (downloadSuccess, imageData) = await DownloadProfilePictureAsync(pictureUrl);
                    
                    if (downloadSuccess && imageData != null)
                    {
                        var userPhoto = new UserPhoto
                        {
                            UserId = userId.Value,
                            Photo = imageData,
                            UploadDate = DateTime.UtcNow
                        };
                        
                        var uploadResult = await _userPhotoService.UploadPhoto(userPhoto);
                        if (uploadResult.IsSuccess)
                        {
                            _logger.LogInformation("Downloaded and saved profile picture for user: {FacebookId}", facebookId);
                        }
                        else
                        {
                            _logger.LogWarning("Failed to save profile picture for user: {FacebookId}", facebookId);
                        }
                    }
                }
                else
                {
                    _logger.LogDebug("Skipping profile picture download for user {FacebookId} - recently updated", facebookId);
                }
            }

            var token = JwtUtils.GenerateJwtToken(userId.Value.ToString(), jwtSecret);
            return ServiceResult<JwtToken>.Success(token);
        }
    }

}
