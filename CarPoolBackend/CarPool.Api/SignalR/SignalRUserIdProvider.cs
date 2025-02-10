using Microsoft.AspNetCore.SignalR;
using System.Security.Claims;

namespace CarPool.Api.SignalR
{
    public class SignalRUserIdProvider : IUserIdProvider
    {
        public string GetUserId(HubConnectionContext connection)
        {
            Claim claim = connection.User.Claims.First(q => q.Type == "userId");
            return claim.Value;
        }
    }
}
