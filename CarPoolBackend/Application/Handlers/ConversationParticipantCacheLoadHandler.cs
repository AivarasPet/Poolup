using Carpool.Application.Interfaces;
using Carpool.Application.Interfaces.Repositories;
using Carpool.Application.Services;
using Microsoft.Extensions.DependencyInjection;
using System.Collections.Concurrent;

namespace Carpool.Application.Handlers
{
    public class ConversationParticipantCacheLoadHandler
    {
        private readonly IServiceScopeFactory _serviceScopeFactory;

        public ConversationParticipantCacheLoadHandler(IServiceScopeFactory serviceScopeFactory)
        {
            _serviceScopeFactory = serviceScopeFactory;
        }

        public async Task ExecuteAsync()
        {
            using var scope = _serviceScopeFactory.CreateScope();
            var conversationRepository = scope.ServiceProvider.GetRequiredService<IConversationRepository>();
            var cache = scope.ServiceProvider.GetRequiredService<ConversationParticipantCache>();
            var dictionary = await conversationRepository.GetConversationParticipants();
            cache.ConversationParticipants = new ConcurrentDictionary<int, HashSet<int>>(dictionary);
        }
    }
}
