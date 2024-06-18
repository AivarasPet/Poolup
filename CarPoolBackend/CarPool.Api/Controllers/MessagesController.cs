using Carpool.Application.Interfaces;
using Carpool.Domain.DomainObjects;
using CarPool.Api.DTOs.Message;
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
        public MessagesController(IMessageService messageService, IUserTokenService userTokenService)
        {
            _messageService = messageService;
            _userTokenService = userTokenService;
        }

        [HttpPost]
        public async Task<ActionResult> SendMessage(SendMessageDto sendMessageDto)
        {
            Message message = new()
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
    }
}
