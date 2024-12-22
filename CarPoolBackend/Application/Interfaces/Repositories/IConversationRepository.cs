using Carpool.Domain.Dto;
using Carpool.Domain.SearchPredicates;

namespace Carpool.Application.Interfaces.Repositories
{
    public interface IConversationRepository
    {
        public Task<List<ConversationListItemBaseDto>> GetConversationsAsync(
            ConversationSearchPredicate conversationSearchPredicate
        );

        public Task<int> GetOrCreateTripReservationConversationAsync(int userId, int driverId);
    }
}
