using Carpool.Application.Interfaces;
using Carpool.Application.Interfaces.Repositories;
using Carpool.Domain.DomainObjects;
using Carpool.Domain.Dto;
using Carpool.Domain.Filters;

namespace Carpool.Application.Services
{
    public class MessageService : IMessageService
    {
        private readonly IMessageRepository _messageRepository;

        public MessageService(IMessageRepository messageRepository)
        {
            _messageRepository = messageRepository;
        }

        public async Task<PagedListDto<MessageDto>> List(MessageFilter messageFilter, int userId) =>
            await _messageRepository.List(messageFilter, userId);

        public async Task<bool> InsertMessagesAsync(IEnumerable<Message> messages)
            => await _messageRepository.InsertMessagesAsync(messages);
    }
}
