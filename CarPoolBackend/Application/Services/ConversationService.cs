using Carpool.Application.Interfaces;
using Carpool.Application.Interfaces.Repositories;
using Carpool.Domain.Dto;
using Carpool.Domain.SearchPredicates;

namespace Carpool.Application.Services
{
    public class ConversationService : IConversationService
    {
        private readonly IConversationRepository _conversationRepository;

        public ConversationService(IConversationRepository conversationRepository)
        {
            _conversationRepository = conversationRepository;
        }

        public async Task<List<ConversationListItemDto>> GetConversations(
            ConversationSearchPredicate conversationSearchPredicate
        )
        {
            List<ConversationListItemBaseDto> conversations = await _conversationRepository.GetConversationsAsync(conversationSearchPredicate);
            return conversations.Cast<ConversationListItemDto>().ToList();
        }

        public async Task<int> GetOrCreateTripReservationConversationAsync(int userId, int driverId)
            => await _conversationRepository.GetOrCreateTripReservationConversationAsync(userId, driverId);
    }
}
