using Carpool.Domain.Dto;
using Carpool.Domain.SearchPredicates;

namespace Carpool.Application.Interfaces.Repositories
{
    public interface IConversationRepository
    {
        public Task<List<ConversationListItemBaseDto>> GetConversationsAsync(
            ConversationFilter conversationSearchPredicate
        );

        public Task<int> GetOrCreateTripReservationConversationAsync(int userId, int driverId);
        public Task<Dictionary<int, HashSet<int>>> GetConversationParticipants();
    }
}
