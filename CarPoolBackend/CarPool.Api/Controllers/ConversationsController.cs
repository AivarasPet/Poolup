using Carpool.Application.Interfaces;
using Carpool.Domain.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CarPool.Api.Controllers
{
    [Route("conversations")]
    [ApiController]
    [Authorize]
    public class ConversationsController : ControllerBase
    {
        private readonly IConversationService _conversationService;
        private readonly IUserTokenService _userTokenService;

        public ConversationsController(
            IConversationService conversationService,
            IUserTokenService userTokenService
        )
        {
            _conversationService = conversationService;
            _userTokenService = userTokenService;
        }

        [HttpGet]
        public async Task<ActionResult<List<ConversationListItemDto>>> GetConversations()
        {
            var results = await _conversationService.GetConversations(
                new Carpool.Domain.SearchPredicates.ConversationSearchPredicate()
                {
                    CurrentPage = 1,
                    UserId = _userTokenService.UserId,
                }
            );

            return Ok(results);
        }
    }
}
