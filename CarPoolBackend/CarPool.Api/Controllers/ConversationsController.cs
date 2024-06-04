using Carpool.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CarPool.Api.Controllers
{
    [Route("conversations")]
    [ApiController]
    [Authorize]
    public class ConversationsController
    {
        private readonly IConversationService _conversationService;
        private readonly IUserTokenService _userTokenService;
        public ConversationsController(IConversationService conversationService, IUserTokenService userTokenService)
        {
            _conversationService = conversationService;
            _userTokenService = userTokenService;
        }
    }
}
