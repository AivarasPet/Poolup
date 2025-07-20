using Carpool.Domain.DomainObjects;
using Carpool.Domain.Dto;
using Carpool.Domain.Filters;

namespace Carpool.Application.Interfaces.Repositories
{
    public interface IMessageRepository
    {
        public Task<PagedListDto<MessageDto>> List(MessageFilter messageFilter, int userId);
        public Task<bool> InsertMessagesAsync(IEnumerable<Message> messages);
        public Task UpdateSenderLastReadStatusAsync(IEnumerable<Message> messages);
        public Task<Message?> GetByIdAsync(long messageId);
    }
}
