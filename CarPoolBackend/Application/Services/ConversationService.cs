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
            _conversationRepository.GetConversations(conversationSearchPredicate);
            throw new NotImplementedException();
        }
    }
}
