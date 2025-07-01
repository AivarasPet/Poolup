using System.Text.Json;
using Carpool.Application.Interfaces.Services;
using Carpool.Application.Objects;
using Carpool.Domain.Enum;
using Carpool.Infrastructure.Options;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Carpool.Infrastructure.Services
{
    public class FacebookGraphApiService : IFacebookGraphApiService
    {
        private readonly FacebookAppOptions _facebookAppOptions;
        private readonly HttpClient _httpClient;
        private readonly ILogger<FacebookGraphApiService> _logger;

        public FacebookGraphApiService(
            IOptions<FacebookAppOptions> facebookAppOptions,
            HttpClient httpClient,
            ILogger<FacebookGraphApiService> logger)
        {
            _facebookAppOptions = facebookAppOptions.Value;
            _httpClient = httpClient;
            _logger = logger;
        }

        public async Task<ServiceResult<FacebookUserData>> GetUserDataAsync(string accessToken)
        {
            try
            {
                var url = $"https://graph.facebook.com/me?access_token={accessToken}&fields=id,name,email,picture.type(large)";
                var response = await _httpClient.GetAsync(url);
                
                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning("Failed to get user data from Facebook Graph API. Status: {StatusCode}", response.StatusCode);
                    return ServiceResult<FacebookUserData>.Error(SystemErrorCodes.FacebookTokenInvalid);
                }

                var jsonContent = await response.Content.ReadAsStringAsync();
                var userData = JsonSerializer.Deserialize<JsonElement>(jsonContent);

                var facebookId = userData.TryGetProperty("id", out var idProp) ? idProp.GetString() : null;
                var name = userData.TryGetProperty("name", out var nameProp) ? nameProp.GetString() : null;
                var email = userData.TryGetProperty("email", out var emailProp) ? emailProp.GetString() : null;
                
                string? pictureUrl = null;
                if (userData.TryGetProperty("picture", out var pictureProp) &&
                    pictureProp.TryGetProperty("data", out var pictureData) &&
                    pictureData.TryGetProperty("url", out var urlProp))
                {
                    pictureUrl = urlProp.GetString();
                }

                var result = new FacebookUserData
                {
                    FacebookId = facebookId,
                    Name = name,
                    Email = email,
                    PictureUrl = pictureUrl
                };

                return ServiceResult<FacebookUserData>.Success(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching user data from Facebook Graph API");
                return ServiceResult<FacebookUserData>.Error(SystemErrorCodes.FacebookTokenInvalid);
            }
        }

        public async Task<ServiceResult<bool>> ValidateAccessTokenAsync(string accessToken)
        {
            try
            {
                var url = $"https://graph.facebook.com/app?access_token={accessToken}";
                var response = await _httpClient.GetAsync(url);
                
                if (!response.IsSuccessStatusCode)
                {
                    return ServiceResult<bool>.Error(SystemErrorCodes.FacebookTokenInvalid);
                }

                var jsonContent = await response.Content.ReadAsStringAsync();
                var appData = JsonSerializer.Deserialize<JsonElement>(jsonContent);
                
                if (appData.TryGetProperty("id", out var appIdProp))
                {
                    var appId = appIdProp.GetString();
                    var isValid = appId == _facebookAppOptions.AppId;
                    return ServiceResult<bool>.Success(isValid);
                }

                return ServiceResult<bool>.Error(SystemErrorCodes.FacebookTokenInvalid);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error validating Facebook access token");
                return ServiceResult<bool>.Error(SystemErrorCodes.FacebookTokenInvalid);
            }
        }
    }
}