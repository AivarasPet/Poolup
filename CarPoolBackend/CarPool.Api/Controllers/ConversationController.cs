using AutoMapper;
using Carpool.Application.Interfaces;
using Carpool.Application.Interfaces.Services;
using Carpool.Domain.DomainObjects;
using Carpool.Application.DTOs;
using Carpool.Domain.Enum;
using Carpool.Application.Queries;
using CarPool.Api.DTOs.TripReservation;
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
        private readonly IUserTokenService _userTokenService;
        private readonly IConversationService _conversationService;
        private readonly IExternalEventProducer<Message> _externalEventProducer;
        private readonly IdGenerator _idGenerator;
        private readonly ITripReservationService _tripReservationService;
        private readonly IMapper _mapper;
        private readonly IUserService _userService;
        private readonly Carpool.Application.Interfaces.Repositories.IMessageRepository _messageRepository;
        private readonly ITripService _tripService;

        public ConversationsController(
            IConversationService conversationService,
            IUserTokenService userTokenService,
            IdGenerator idGenerator,
            IExternalEventProducer<Message> externalEventProducer,
            ITripReservationService tripReservationService,
            IMapper mapper,
            IUserService userService,
            Carpool.Application.Interfaces.Repositories.IMessageRepository messageRepository,
            ITripService tripService)
        {
            _conversationService = conversationService;
            _userTokenService = userTokenService;
            _idGenerator = idGenerator;
            _externalEventProducer = externalEventProducer;
            _tripReservationService = tripReservationService;
            _mapper = mapper;
            _userService = userService;
            _messageRepository = messageRepository;
            _tripService = tripService;
        }

        [HttpGet]
        public async Task<ActionResult<PagedListDto<ConversationListItemDto>>> GetConversations([FromQuery] CarPool.Api.DTOs.Conversation.ConversationFilter filter)
        {
            var serviceResult = await _conversationService.GetConversations(new GetConversationsQuery()
            {
                CurrentPage = filter.CurrentPage,
                PageSize = filter.PageSize,
                UserId = _userTokenService.UserId,
            });
            
            var apiResult = _mapper.Map<PagedListDto<ConversationListItemDto>>(serviceResult);
            return Ok(apiResult);
        }

        [HttpPost]
        public async Task<ActionResult<ConversationListItemDto>> StartConversation(ConversationStartDto conversationStartDto)
        {
            int conversationId = await _conversationService.GetOrCreateConversationAsync(conversationStartDto.UserId, _userTokenService.UserId);

            var userPreviewService = await _userService.GetUserPreviewAsync(conversationStartDto.UserId);

            if (userPreviewService == null)
            {
                return NotFound("User not found");
            }

            // Get the last message for this conversation if it exists
            MessageDto? lastMessage = null;
            var lastMessageEntity = await _messageRepository.GetPagedMessagesAsync(new Carpool.Application.Queries.GetMessagesQuery
            {
                ConversationId = conversationId,
                CurrentPage = 1,
                PageSize = 1
            }, _userTokenService.UserId);

            if (lastMessageEntity.Items.Any())
            {
                var msg = lastMessageEntity.Items.First();
                lastMessage = new MessageDto
                {
                    Id = msg.Id,
                    Content = msg.Content,
                    SenderId = msg.SenderId,
                    MessageType = msg.MessageType,
                    Timestamp = msg.Timestamp,
                    ConversationId = msg.ConversationId,
                    IsMine = msg.SenderId == _userTokenService.UserId
                };
            }

            var conversationDto = new ConversationListItemDto
            {
                ConversationId = conversationId,
                LastMessage = lastMessage,
                IsSeen = true,
                UserPreview = _mapper.Map<UserPreviewDto>(userPreviewService)
            };

            return Ok(conversationDto);
        }

        [HttpGet("{conversationId}/most-recent-valid-reservation")]
        public async Task<ActionResult<List<MostRecentValidReservationDto>>> GetMostRecentValidReservation(int conversationId)
        {
            var reservation = await _tripReservationService.GetMostRecentValidReservationForConversationAsync(conversationId, _userTokenService.UserId);

            if (reservation == null)
            {
                return Ok(new List<MostRecentValidReservationDto>());
            }

            // Get trip details
            var tripView = await _tripService.GetViewByIdAsync(reservation.TripId);

            if (tripView == null)
            {
                return Ok(new List<MostRecentValidReservationDto>());
            }

            // Get the message content if MessageId is set
            string? messageContent = null;
            if (reservation.MessageId > 0)
            {
                var message = await _messageRepository.GetByIdAsync(reservation.MessageId);
                messageContent = message?.Content;
            }

            var reservationDto = new MostRecentValidReservationDto
            {
                Id = reservation.Id,
                Trip = new TripInfoDto
                {
                    Id = tripView.Preview.Id,
                    Price = tripView.Preview.Price,
                    Locations = tripView.Preview.Locations,
                    DepartureTime = tripView.Preview.DepartureDate
                },
                Seats = reservation.Seats,
                Message = messageContent,
                Status = reservation.Status,
                CreatedAt = reservation.ReservationDate
            };

            return Ok(new List<MostRecentValidReservationDto> { reservationDto });
        }

    }
}
