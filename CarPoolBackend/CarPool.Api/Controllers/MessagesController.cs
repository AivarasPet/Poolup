using CarPool.Api.DTOs.Message;
using Carpool.Application.Interfaces;
using Carpool.Domain.DomainObjects;
using Carpool.Domain.Dto;
using Carpool.Domain.SearchPredicates;
using IdGen;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CarPool.Api.Controllers
{
    [Route("messages")]
    [ApiController]
    [Authorize]
    public class MessagesController : ControllerBase
    {
        private readonly IMessageService _messageService;
        private readonly IUserTokenService _userTokenService;
        private readonly IdGenerator _idGenerator;

        public MessagesController(
            IMessageService messageService,
            IUserTokenService userTokenService,
            IdGenerator idGenerator
        )
        {
            _messageService = messageService;
            _userTokenService = userTokenService;
            _idGenerator = idGenerator;
        }

        [HttpPost]
        public async Task<ActionResult> SendMessage(SendMessageDto sendMessageDto)
        {
            Message message = new(_idGenerator.CreateId())
            {
                ConversationId = sendMessageDto.ConversationId,
                Content = sendMessageDto.Content,
                MessageType = Carpool.Domain.Enum.MessageType.Basic,
                SenderId = _userTokenService.UserId,
                Timestamp = DateTime.UtcNow,
            };

            var result = await _messageService.SendMessageAsync(message);
            return Ok(result);
        }

        [HttpGet]
        public async Task<List<MessageDto>> GetMessages([FromQuery] MessageFilter filter) =>
            await _messageService.List(filter, _userTokenService.UserId);
    }
}
