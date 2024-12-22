using Carpool.Application.Interfaces;
using Carpool.Domain.DomainObjects;
using Carpool.Domain.Dto;
using IdGen;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CarPool.Api.Controllers
{
    [Route("api/conversations")]
    [ApiController]
    [Authorize]
    public class ConversationsController : ControllerBase
    {
        private readonly IConversationService _conversationService;
        private readonly IUserTokenService _userTokenService;
        private readonly IMessageService _messageService;
        private readonly IdGenerator _idGenerator;

        public ConversationsController(
            IConversationService conversationService,
            IUserTokenService userTokenService,
            IMessageService messageService,
            IdGenerator idGenerator)
        {
            _conversationService = conversationService;
            _userTokenService = userTokenService;
            _messageService = messageService;
            _idGenerator = idGenerator;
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

        [HttpPost]
        public async Task<ActionResult> StartConversation(ConversationStartDto conversationStartDto)
        {
            int conversationId = await _conversationService.GetOrCreateTripReservationConversationAsync(conversationStartDto.UserId, _userTokenService.UserId);

            Message message = new(_idGenerator.CreateId())
            {
                ConversationId = conversationId,
                Content = conversationStartDto.Message.Content,
                MessageType = Carpool.Domain.Enum.MessageType.Basic,
                SenderId = _userTokenService.UserId,
                Timestamp = DateTime.UtcNow,
            };

            await _messageService.SendMessageAsync(message);

            return Ok();
        }

    }
}
