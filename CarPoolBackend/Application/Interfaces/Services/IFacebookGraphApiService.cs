using Carpool.Application.Objects;

namespace Carpool.Application.Interfaces.Services
{
    public class FacebookUserData
    {
        public string? FacebookId { get; set; }
        public string? Name { get; set; }
        public string? Email { get; set; }
        public string? PictureUrl { get; set; }
    }

    public interface IFacebookGraphApiService
    {
        Task<ServiceResult<FacebookUserData>> GetUserDataAsync(string accessToken);
        Task<ServiceResult<bool>> ValidateAccessTokenAsync(string accessToken);
    }
}