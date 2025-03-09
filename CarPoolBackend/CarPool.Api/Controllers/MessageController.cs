using Carpool.Application.Interfaces;
using Carpool.Application.Interfaces.Services;
using Carpool.Application.Services;
using Carpool.Domain.DomainObjects;
using Carpool.Domain.Dto;
using Carpool.Domain.Enum;
using Carpool.Domain.Filters;
using IdGen;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CarPool.Api.Controllers
{
    [Route("api/messages")]
    [ApiController]
    [Authorize]
    public class MessageController : ControllerBase
    {
        private readonly IMessageService _messageService;
        private readonly ConversationParticipantCache _conversationParticipantCache;
        private readonly IUserTokenService _userTokenService;
        private readonly IExternalEventProducer<Message> _externalEventProducer;
        private readonly IBigIntIdGenerator _bigintIdGenerator;

        public MessageController(
            IMessageService messageService,
            IUserTokenService userTokenService,
            IExternalEventProducer<Message> externalEventProducer,
            ConversationParticipantCache conversationParticipantCache,
            IBigIntIdGenerator bigintIdGenerator)
        {
            _messageService = messageService;
            _userTokenService = userTokenService;
            _externalEventProducer = externalEventProducer;
            _conversationParticipantCache = conversationParticipantCache;
            _bigintIdGenerator = bigintIdGenerator;
        }

        [HttpPost]
        public async Task<ActionResult> SendMessage(SendMessageDto sendMessageDto)
        {
            if(_conversationParticipantCache.ConversationParticipants.TryGetValue(sendMessageDto.ConversationId, out var participants))
            {
                if (!participants.Contains(_userTokenService.UserId))
                {
                    return Unauthorized();
                }
            }
            else
            {
                return Unauthorized();
            }

            Message message = new(_bigintIdGenerator.CreateId())
            {
                ConversationId = sendMessageDto.ConversationId,
                Content = sendMessageDto.Content,
                MessageType = MessageType.Basic,
                SenderId = _userTokenService.UserId,
                Timestamp = DateTime.UtcNow,
            };

            await _externalEventProducer.ProduceEventAsync(ExternalEvent.UserMessage, message);

            return Ok(MessageDto.FromDomain(message));
        }

        [HttpGet]
        public async Task<PagedListDto<MessageDto>> GetMessages([FromQuery] MessageFilter filter) =>
            await _messageService.List(filter, _userTokenService.UserId);
    }
}
