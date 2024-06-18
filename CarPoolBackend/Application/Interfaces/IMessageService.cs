using Carpool.Domain.DomainObjects;
using Carpool.Domain.Dto;
using Carpool.Domain.SearchPredicates;

namespace Carpool.Application.Interfaces
{
    public interface IMessageService
    {
        public Task<List<MessageDto>> List(MessageSearchPredicate messageSearchPredicate);
        public Task<bool> SendMessageAsync(Message message);
    }
}
