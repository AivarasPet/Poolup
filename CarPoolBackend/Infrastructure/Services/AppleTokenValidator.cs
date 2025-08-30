using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Application.Utils;
using CarPool.Api.DTOs.User;
using Carpool.Application.DTOs;
using Carpool.Application.Interfaces;
using Carpool.Application.Interfaces.Services;
using Carpool.Application.Objects;
using Carpool.Domain.DomainObjects;
using Carpool.Domain.Enum;
using Carpool.Infrastructure.Options;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace Carpool.Infrastructure.Services
{
    public class AppleTokenValidator : IAppleAuthService
    {
        private readonly AppleAuthOptions _appleAuthOptions;
        private readonly IFacebookUserService _facebookUserService;
        private readonly ILogger<AppleTokenValidator> _logger;
        private readonly HttpClient _httpClient;

        public AppleTokenValidator(
            IOptions<AppleAuthOptions> appleAuthOptions,
            IFacebookUserService facebookUserService,
            ILogger<AppleTokenValidator> logger,
            HttpClient httpClient)
        {
            _appleAuthOptions = appleAuthOptions.Value;
            _facebookUserService = facebookUserService;
            _logger = logger;
            _httpClient = httpClient;
        }

        public async Task<ServiceResult<AuthResponse>> VerifyAppleToken(string identityToken, string jwtSecret)
        {
            try
            {
                _logger.LogInformation("Starting Apple token verification");

                // Download Apple's public keys
                var appleKeys = await GetApplePublicKeysAsync();
                if (appleKeys == null)
                {
                    _logger.LogError("Failed to retrieve Apple public keys");
                    return ServiceResult<AuthResponse>.Error(SystemErrorCodes.FacebookTokenInvalid);
                }

                // Validate the token
                var tokenHandler = new JwtSecurityTokenHandler();
                var jwtToken = tokenHandler.ReadJwtToken(identityToken);

                // Get the key ID from the token header
                var kid = jwtToken.Header.Kid;
                if (string.IsNullOrEmpty(kid))
                {
                    _logger.LogError("Apple token missing key ID");
                    return ServiceResult<AuthResponse>.Error(SystemErrorCodes.FacebookTokenInvalid);
                }

                // Find the corresponding key
                var key = appleKeys.Keys.FirstOrDefault(k => k.Kid == kid);
                if (key == null)
                {
                    _logger.LogError($"Apple key with ID {kid} not found");
                    return ServiceResult<AuthResponse>.Error(SystemErrorCodes.FacebookTokenInvalid);
                }

                // Create the security key
                var rsa = RSA.Create();
                rsa.ImportParameters(new RSAParameters
                {
                    Modulus = Base64UrlEncoder.DecodeBytes(key.N),
                    Exponent = Base64UrlEncoder.DecodeBytes(key.E)
                });

                var securityKey = new RsaSecurityKey(rsa);

                // Validate the token
                var validationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = securityKey,
                    ValidateIssuer = true,
                    ValidIssuer = _appleAuthOptions.Issuer,
                    ValidateAudience = true,
                    ValidAudience = _appleAuthOptions.BundleId,
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.FromMinutes(5)
                };

                var principal = tokenHandler.ValidateToken(identityToken, validationParameters, out _);

                // Extract user information from the token
                var subject = principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                var email = principal.FindFirst(ClaimTypes.Email)?.Value;
                var emailVerified = principal.FindFirst("email_verified")?.Value;

                if (string.IsNullOrEmpty(subject))
                {
                    _logger.LogError("Apple token missing subject claim");
                    return ServiceResult<AuthResponse>.Error(SystemErrorCodes.FacebookTokenInvalid);
                }

                _logger.LogInformation($"Apple token validated successfully for subject: {subject}");

                // Create or retrieve user using Apple ID as Facebook ID (reusing existing service)
                var userResult = await _facebookUserService.GetOrCreateUserFromFacebookDataAsync(
                    $"apple_{subject}", // Prefix to distinguish from Facebook IDs
                    email,
                    null, // Apple doesn't provide name in the token by default
                    null  // Apple doesn't provide last name
                );

                if (!userResult.IsSuccess)
                {
                    _logger.LogError("Failed to create or retrieve user from Apple data");
                    return ServiceResult<AuthResponse>.Error(userResult.ErrorCode!.Value);
                }

                // Generate JWT token for the application
                var token = JwtUtils.GenerateJwtToken(userResult.Result!.UserId.ToString(), jwtSecret);
                var authResponse = new AuthResponse(
                    token.AccessToken,
                    token.RefreshToken, 
                    token.AccessTokenExpiresAt,
                    token.RefreshTokenExpiresAt,
                    userResult.Result.IsNewUser
                );

                _logger.LogInformation($"Apple authentication successful for user ID: {userResult.Result.UserId}");

                return ServiceResult<AuthResponse>.Success(authResponse);
            }
            catch (SecurityTokenValidationException ex)
            {
                _logger.LogError(ex, "Apple token validation failed");
                return ServiceResult<AuthResponse>.Error(SystemErrorCodes.FacebookTokenInvalid);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error during Apple token verification");
                return ServiceResult<AuthResponse>.Error(SystemErrorCodes.UnexpectedError);
            }
        }

        private async Task<AppleKeysResponse?> GetApplePublicKeysAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync("https://appleid.apple.com/auth/keys");
                response.EnsureSuccessStatusCode();

                var content = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<AppleKeysResponse>(content, new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to retrieve Apple public keys");
                return null;
            }
        }
    }

    public class AppleKeysResponse
    {
        public List<AppleKey> Keys { get; set; } = new();
    }

    public class AppleKey
    {
        public string Kty { get; set; } = string.Empty;
        public string Kid { get; set; } = string.Empty;
        public string Use { get; set; } = string.Empty;
        public string Alg { get; set; } = string.Empty;
        public string N { get; set; } = string.Empty;
        public string E { get; set; } = string.Empty;
    }
}