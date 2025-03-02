using Carpool.Application.Interfaces.Repositories;
using Carpool.Domain.Dto;
using Carpool.Domain.Filters;
using Carpool.Infrastructure.Entities;
using Infrastructure.BaseDbContexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Carpool.Infrastructure.Repositories
{
    public class ConversationRepository : IConversationRepository
    {
        private readonly CarPoolDbContext _context;
        private readonly ILogger<ConversationRepository> _logger;

        public ConversationRepository(
            CarPoolDbContext context,
            ILogger<ConversationRepository> logger
        )
        {
            _context = context;
            _logger = logger;
        }

        public async Task<List<ConversationListItemDto>> GetConversationsAsync(
            ConversationFilter conversationSearchPredicate
        )
        {
            // Step 1: Get the latest message for each conversation using a subquery
            var latestMessagesQuery = _context.Message
                .Where(m => m.Timestamp == _context.Message
                    .Where(m2 => m2.ConversationId == m.ConversationId)
                    .Max(m2 => m2.Timestamp))
                .Select(m => new
                {
                    m.ConversationId,
                    LastMessage = m
                });

            // Step 2: Join with ConversationParticipant and calculate IsSeen
            var conversationsQuery =
                from cp in _context.ConversationParticipant
                join lm in latestMessagesQuery on cp.ConversationId equals lm.ConversationId
                where cp.UserId == conversationSearchPredicate.UserId
                select new ConversationListItemDto
                {
                    LastMessage = new MessageDto
                    {
                        Id = lm.LastMessage.Id,
                        Content = lm.LastMessage.Content,
                        SenderId = lm.LastMessage.SenderId,
                        MessageType = lm.LastMessage.MessageType,
                        Timestamp = lm.LastMessage.Timestamp,
                    },
                    ConversationId = cp.ConversationId,
                    IsSeen = cp.LastReadMessageId >= lm.LastMessage.Id,
                };

            // Pagination
            var paginatedConversations = await conversationsQuery
                .Skip((conversationSearchPredicate.CurrentPage - 1) * conversationSearchPredicate.PageSize)
                .Take(conversationSearchPredicate.PageSize)
                .ToListAsync();

            return paginatedConversations;
        }

        public async Task<int> GetOrCreateConversationAsync(int userId, int recipientId)
        {
            // Check if a conversation already exists involving both the user and driver
            int existingConversation = await _context.ConversationParticipant
                .Where(cp => cp.UserId == userId)
                .Join(_context.ConversationParticipant,
                      userParticipant => userParticipant.ConversationId,
                      driverParticipant => driverParticipant.ConversationId,
                      (userParticipant, driverParticipant) => new { userParticipant, driverParticipant })
                .Where(joined => joined.driverParticipant.UserId == recipientId)
                .Select(joined => joined.userParticipant.ConversationId)
                .FirstOrDefaultAsync();

            // If a conversation exists, return its details
            if (existingConversation != default)
            {
                return existingConversation;
            }

            // If no conversation exists, create a new one
            var newConversation = new ConversationEntity();
            _context.Conversation.Add(newConversation);
            await _context.SaveChangesAsync();

            // Add participants to the new conversation
            var participants = new List<ConversationParticipantEntity>
            {
                new ConversationParticipantEntity
                {
                    ConversationId = newConversation.Id,
                    UserId = userId,
                    LastReadMessageId = 0
                },
                new ConversationParticipantEntity
                {
                    ConversationId = newConversation.Id,
                    UserId = recipientId,
                    LastReadMessageId = 0
                }
            };

            _context.ConversationParticipant.AddRange(participants);
            await _context.SaveChangesAsync();

            // Return the new conversation details
            return newConversation.Id;
        }
        
        public async Task<int> GetOrCreateConversationForTripReservationAsync(int userId, int tripId)
        {
            int driverId = await _context.Trip
                .Where(t => t.Id == tripId)
                .Select(t => t.DriverId)
                .FirstOrDefaultAsync();

            // Check if a conversation already exists involving both the user and driver
            int existingConversation = await _context.ConversationParticipant
                .Where(cp => cp.UserId == userId)
                .Join(_context.ConversationParticipant,
                      userParticipant => userParticipant.ConversationId,
                      driverParticipant => driverParticipant.ConversationId,
                      (userParticipant, driverParticipant) => new { userParticipant, driverParticipant })
                .Where(joined => joined.driverParticipant.UserId == driverId)
                .Select(joined => joined.userParticipant.ConversationId)
                .FirstOrDefaultAsync();

            // If a conversation exists, return its details
            if (existingConversation != default)
            {
                return existingConversation;
            }

            // If no conversation exists, create a new one
            var newConversation = new ConversationEntity();
            _context.Conversation.Add(newConversation);
            await _context.SaveChangesAsync();

            // Add participants to the new conversation
            var participants = new List<ConversationParticipantEntity>
            {
                new ConversationParticipantEntity
                {
                    ConversationId = newConversation.Id,
                    UserId = userId,
                    LastReadMessageId = 0
                },
                new ConversationParticipantEntity
                {
                    ConversationId = newConversation.Id,
                    UserId = driverId,
                    LastReadMessageId = 0
                }
            };

            _context.ConversationParticipant.AddRange(participants);
            await _context.SaveChangesAsync();

            // Return the new conversation details
            return newConversation.Id;
        }

        public async Task<Dictionary<int, HashSet<int>>> GetConversationParticipants()
        {
            var conversationParticipants = await _context.ConversationParticipant
                .GroupBy(cp => cp.ConversationId)
                .ToDictionaryAsync(
                    group => group.Key,
                    group => group.Select(cp => cp.UserId).ToHashSet()
                );

            return conversationParticipants;
        }
    }
}
