using Carpool.Application.DTOs;
using Carpool.Domain.DomainObjects;
using Carpool.Application.Queries;

namespace Carpool.Application.Interfaces.Repositories
{
    public interface IMessageRepository
    {
        public Task<PagedListDto<MessageServiceDto>> GetPagedMessagesAsync(GetMessagesQuery messageFilter, int userId);
        public Task<bool> InsertMessagesAsync(IEnumerable<Message> messages);
        public Task UpdateSenderLastReadStatusAsync(IEnumerable<Message> messages);
        public Task<Message?> GetByIdAsync(long messageId);
    }
}
