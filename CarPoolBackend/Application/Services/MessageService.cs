using AutoMapper;
using Carpool.Application.DTOs;
using Carpool.Application.Interfaces;
using Carpool.Application.Interfaces.Repositories;
using Carpool.Application.Interfaces.Services;
using Carpool.Domain.DomainObjects;
using Carpool.Domain.Enum;
using Carpool.Application.Queries;
using IdGen;

namespace Carpool.Application.Services
{
    public class MessageService : IMessageService
    {
        private readonly IMessageRepository _messageRepository;
        private readonly IMapper _mapper;
        private readonly IBigIntIdGenerator _bigIntIdGenerator;
        private readonly IExternalEventProducer<Message> _externalEventProducer;

        public MessageService(
            IMessageRepository messageRepository,
            IMapper mapper,
            IBigIntIdGenerator bigIntIdGenerator,
            IExternalEventProducer<Message> externalEventProducer)
        {
            _messageRepository = messageRepository;
            _mapper = mapper;
            _bigIntIdGenerator = bigIntIdGenerator;
            _externalEventProducer = externalEventProducer;
        }

        public async Task<PagedListDto<MessageServiceDto>> GetMessagesAsync(GetMessagesQuery messageFilter, int userId)
        {
            return await _messageRepository.GetPagedMessagesAsync(messageFilter, userId);
        }

        public async Task<MessageServiceDto> SendMessageAsync(SendMessageCommand command)
        {
            var message = _mapper.Map<Message>(command);
            message.Id = _bigIntIdGenerator.CreateId();
            message.Timestamp = DateTime.UtcNow;

            // Publish event
            await _externalEventProducer.ProduceEventAsync(ExternalEvent.UserMessage, message);

            var serviceDto = _mapper.Map<MessageServiceDto>(message);
            serviceDto.IsMine = true; // The sender is always the current user
            
            return serviceDto;
        }

        public async Task<bool> InsertMessagesAsync(IEnumerable<Message> messages)
            => await _messageRepository.InsertMessagesAsync(messages);
    }
}
