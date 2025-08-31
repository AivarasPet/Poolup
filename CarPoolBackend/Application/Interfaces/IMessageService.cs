using Carpool.Application.DTOs;
using Carpool.Domain.DomainObjects;
using Carpool.Application.Queries;

namespace Carpool.Application.Interfaces
{
    public interface IMessageService
    {
        public Task<PagedListDto<MessageServiceDto>> GetMessagesAsync(GetMessagesQuery messageFilter, int userId);
        public Task<MessageServiceDto> SendMessageAsync(SendMessageCommand command);
        public Task<bool> InsertMessagesAsync(IEnumerable<Message> messages);
    }
}
