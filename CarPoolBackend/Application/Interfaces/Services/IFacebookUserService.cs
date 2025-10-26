using Carpool.Application.Objects;
using Carpool.Domain.DomainObjects;

namespace Carpool.Application.Interfaces.Services
{
    public class FacebookAuthResult
    {
        public int UserId { get; set; }
        public bool IsNewUser { get; set; }
        public bool ProfileUrlOverrideOnLogin { get; set; }
    }

    public interface IFacebookUserService
    {
        Task<ServiceResult<FacebookAuthResult>> GetOrCreateUserFromFacebookDataAsync(
            string facebookId, 
            string? email, 
            string? firstName, 
            string? lastName,
            string? birthDate = null);
    }
}