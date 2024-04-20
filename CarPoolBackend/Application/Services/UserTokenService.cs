using Carpool.Application.Interfaces;

namespace Carpool.Application.Services
{
    public class UserTokenService : IUserTokenService
    {
        public Guid UserId { get; set; }
    }
}
