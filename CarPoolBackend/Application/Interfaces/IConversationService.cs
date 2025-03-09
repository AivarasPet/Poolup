using Carpool.Domain.Dto;
using Carpool.Domain.Filters;

namespace Carpool.Application.Interfaces
{
    public interface IConversationService
    {
        public Task<PagedListDto<ConversationListItemDto>> GetConversations(
            ConversationFilter conversationSearchPredicate
        );

        public Task<int> GetOrCreateConversationAsync(int userId, int driverId);
    }
}
