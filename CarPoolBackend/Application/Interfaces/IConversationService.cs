using Carpool.Domain.Dto;
using Carpool.Domain.Filters;

namespace Carpool.Application.Interfaces
{
    public interface IConversationService
    {
        public Task<List<ConversationListItemDto>> GetConversations(
            ConversationFilter conversationSearchPredicate
        );

        public Task<int> GetOrCreateTripReservationConversationAsync(int userId, int driverId);
    }
}
