using Carpool.Domain.Dto;
using Carpool.Domain.SearchPredicates;

namespace Carpool.Application.Interfaces.Repositories
{
    public interface IConversationRepository
    {
        public Task<List<ConversationListItemBaseDto>> GetConversations(
            ConversationSearchPredicate conversationSearchPredicate
        );
    }
}
