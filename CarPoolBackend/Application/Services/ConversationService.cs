using Carpool.Application.DTOs;
using Carpool.Application.Interfaces;
using Carpool.Application.Interfaces.Repositories;
using Carpool.Application.Queries;

namespace Carpool.Application.Services
{
    public class ConversationService : IConversationService
    {
        private readonly IConversationRepository _conversationRepository;

        public ConversationService(IConversationRepository conversationRepository)
        {
            _conversationRepository = conversationRepository;
        }

        public async Task<PagedListDto<ConversationListItemServiceDto>> GetConversations(GetConversationsQuery conversationSearchPredicate)
            => await _conversationRepository.GetConversationsAsync(conversationSearchPredicate);

        public async Task<int> GetOrCreateConversationAsync(int userId, int driverId)
            => await _conversationRepository.GetOrCreateConversationAsync(userId, driverId);
    }
}
