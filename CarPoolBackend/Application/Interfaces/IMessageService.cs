using Carpool.Domain.DomainObjects;
using Carpool.Domain.Dto;
using Carpool.Domain.Filters;

namespace Carpool.Application.Interfaces
{
    public interface IMessageService
    {
        public Task<PagedListDto<MessageDto>> List(MessageFilter messageFilter, int userId);
        public Task<bool> InsertMessagesAsync(IEnumerable<Message> messages);
    }
}
