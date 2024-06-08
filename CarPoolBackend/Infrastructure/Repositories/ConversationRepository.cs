using Carpool.Application.Interfaces.Repositories;
using Carpool.Domain.Dto;
using Carpool.Domain.SearchPredicates;
using Infrastructure.BaseDbContexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Carpool.Infrastructure.Repositories
{
    public class ConversationRepository : IConversationRepository
    {
        private readonly CarPoolDbContext _context;
        private readonly ILogger<ConversationRepository> _logger;

        public ConversationRepository(CarPoolDbContext context, ILogger<ConversationRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<List<ConversationListItemBaseDto>> GetConversations(ConversationSearchPredicate conversationSearchPredicate)
        {
            // Step 1: Get the latest message for each conversation
            var latestMessages = from msg in _context.Message
                                 group msg by msg.ConversationId into msgGroup
                                 select new
                                 {
                                     ConversationId = msgGroup.Key,
                                     LastMessage = msgGroup.OrderByDescending(m => m.Timestamp).FirstOrDefault()
                                 };

            // Log the SQL for the latest messages query
            var latestMessagesSql = latestMessages.ToQueryString();
            _logger.LogInformation($"Latest Messages SQL: {latestMessagesSql}");

            // Step 2: Join with ConversationParticipant and calculate IsSeen
            var conversations = from cp in _context.ConversationParticipant
                                join lm in latestMessages
                                on cp.ConversationId equals lm.ConversationId
                                where cp.UserId == conversationSearchPredicate.UserId
                                select new ConversationListItemBaseDto
                                {
                                    LastMessage = new MessageDto
                                    {
                                        Id = lm.LastMessage.Id,
                                        Content = lm.LastMessage.Content,
                                        SenderId = lm.LastMessage.SenderId,
                                        MessageType = lm.LastMessage.MessageType,
                                        Timestamp = lm.LastMessage.Timestamp
                                    },
                                    ConversationId = cp.ConversationId,
                                    IsSeen = cp.LastReadMessageId >= lm.LastMessage.Id
                                };

            // Log the SQL for the conversations query
            var conversationsSql = conversations.ToQueryString();
            _logger.LogInformation($"Conversations SQL: {conversationsSql}");

            // Pagination
            var paginatedConversations = await conversations
                .Skip((conversationSearchPredicate.CurrentPage - 1) * conversationSearchPredicate.PageSize)
                .Take(conversationSearchPredicate.PageSize)
                .ToListAsync();

            return paginatedConversations;
        }
    }
}
