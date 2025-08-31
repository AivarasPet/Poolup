using Carpool.Application.DTOs;
using Carpool.Application.Queries;

namespace Carpool.Application.Interfaces.Repositories
{
    public interface IConversationRepository
    {
        public Task<PagedListDto<ConversationListItemServiceDto>> GetConversationsAsync(
            GetConversationsQuery conversationSearchPredicate
        );

        public Task<int> GetOrCreateConversationAsync(int userId, int driverId);
        public Task<int> GetOrCreateConversationForTripReservationAsync(int userId, int tripId);
        public Task<Dictionary<int, HashSet<int>>> GetConversationParticipants();
    }
}
