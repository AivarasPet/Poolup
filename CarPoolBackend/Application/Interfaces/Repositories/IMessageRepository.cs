using Carpool.Domain.DomainObjects;
using Carpool.Domain.Dto;
using Carpool.Domain.SearchPredicates;

namespace Carpool.Application.Interfaces.Repositories
{
    public interface IMessageRepository
    {
        public Task<List<MessageDto>> List(MessageFilter messageFilter, int userId);
        public Task<bool> InsertMessagesAsync(IEnumerable<Message> messages);
    }
}
