using Carpool.Application.Interfaces;
using Carpool.Application.Interfaces.Repositories;
using Carpool.Domain.Dto;
using Carpool.Domain.Filters;

namespace Carpool.Application.Services
{
    public class ConversationService : IConversationService
    {
        private readonly IConversationRepository _conversationRepository;

        public ConversationService(IConversationRepository conversationRepository)
        {
            _conversationRepository = conversationRepository;
        }

        public async Task<PagedListDto<ConversationListItemDto>> GetConversations(ConversationFilter conversationSearchPredicate)
            => await _conversationRepository.GetConversationsAsync(conversationSearchPredicate);

        public async Task<int> GetOrCreateConversationAsync(int userId, int driverId)
            => await _conversationRepository.GetOrCreateConversationAsync(userId, driverId);
    }
}
