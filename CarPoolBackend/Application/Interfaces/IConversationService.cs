using Carpool.Application.DTOs;
using Carpool.Application.Queries;

namespace Carpool.Application.Interfaces
{
    public interface IConversationService
    {
        public Task<PagedListDto<ConversationListItemServiceDto>> GetConversations(
            GetConversationsQuery conversationSearchPredicate
        );

        public Task<int> GetOrCreateConversationAsync(int userId, int driverId);
    }
}
