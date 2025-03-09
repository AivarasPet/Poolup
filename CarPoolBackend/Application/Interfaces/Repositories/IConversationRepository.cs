using Carpool.Domain.Dto;
using Carpool.Domain.Filters;

namespace Carpool.Application.Interfaces.Repositories
{
    public interface IConversationRepository
    {
        public Task<PagedListDto<ConversationListItemDto>> GetConversationsAsync(
            ConversationFilter conversationSearchPredicate
        );

        public Task<int> GetOrCreateConversationAsync(int userId, int driverId);
        public Task<int> GetOrCreateConversationForTripReservationAsync(int userId, int tripId);
        public Task<Dictionary<int, HashSet<int>>> GetConversationParticipants();
    }
}
