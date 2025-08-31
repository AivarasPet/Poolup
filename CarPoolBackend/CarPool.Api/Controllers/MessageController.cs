using AutoMapper;
using CarPool.Api.DTOs.Responses;
using Carpool.Application.DTOs;
using Carpool.Application.Interfaces;
using Carpool.Application.Queries;
using Carpool.Application.Services;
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
        private readonly IMapper _mapper;

        public MessageController(
            IMessageService messageService,
            IUserTokenService userTokenService,
            ConversationParticipantCache conversationParticipantCache,
            IMapper mapper
        )
        {
            _messageService = messageService;
            _userTokenService = userTokenService;
            _conversationParticipantCache = conversationParticipantCache;
            _mapper = mapper;
        }

        [HttpPost]
        public async Task<ActionResult<MessageResponseDto>> Create(
            [FromBody] SendMessageDto sendMessageDto
        )
        {
            if (
                _conversationParticipantCache.ConversationParticipants.TryGetValue(
                    sendMessageDto.ConversationId,
                    out var participants
                )
            )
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

            // Convert API DTO to Application Command DTO
            var command = _mapper.Map<SendMessageCommand>(sendMessageDto);
            command.SenderId = _userTokenService.UserId;

            // Call application service
            var serviceDto = await _messageService.SendMessageAsync(command);

            // Convert Application Service DTO to API Response DTO
            var apiResponse = _mapper.Map<MessageResponseDto>(serviceDto);
            apiResponse = apiResponse with
            {
                IsMine = serviceDto.SenderId == _userTokenService.UserId,
            };

            return Ok(apiResponse);
        }

        [HttpGet]
        public async Task<ActionResult<PagedResponseDto<MessageResponseDto>>> GetMessages(
            [FromQuery] GetMessagesQuery filter
        )
        {
            // Call application service
            var serviceResult = await _messageService.GetMessagesAsync(
                filter,
                _userTokenService.UserId
            );

            // Convert Application Service DTO to API Response DTO using AutoMapper
            var apiResponse = _mapper.Map<PagedResponseDto<MessageResponseDto>>(serviceResult);

            // Set IsMine field for each message
            apiResponse.Items = apiResponse
                .Items.Select(message =>
                    message with
                    {
                        IsMine = message.SenderId == _userTokenService.UserId,
                    }
                )
                .ToList();

            return Ok(apiResponse);
        }
    }
}
