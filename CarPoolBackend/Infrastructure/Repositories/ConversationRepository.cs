using Carpool.Application.Interfaces.Repositories;
using Carpool.Domain.Dto;
using Carpool.Domain.Filters;
using Carpool.Infrastructure.Entities;
using Carpool.Infrastructure.Factories;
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

        public async Task<PagedListDto<ConversationListItemDto>> GetConversationsAsync(
            ConversationFilter conversationFilter
        )
        {
            // Step 1: Get total count first, without latest message join
            var totalCount = await _context
                .ConversationParticipant.Where(cp => cp.UserId == conversationFilter.UserId)
                .CountAsync();

            // Step 2: Get latest messages separately
            var latestMessagesQuery = _context
                .Message.Where(m =>
                    m.Timestamp
                    == _context
                        .Message.Where(m2 => m2.ConversationId == m.ConversationId)
                        .Max(m2 => m2.Timestamp)
                )
                .Select(m => new { m.ConversationId, LastMessage = m });

            // Step 3: Fetch paginated conversation data with latest messages and other participants
            var conversationsQuery =
                from cp in _context.ConversationParticipant
                join otherCp in _context.ConversationParticipant
                    on cp.ConversationId equals otherCp.ConversationId
                join lm in latestMessagesQuery
                    on cp.ConversationId equals lm.ConversationId
                    into lmGroup
                from lm in lmGroup.DefaultIfEmpty() // Use LEFT JOIN
                where cp.UserId == conversationFilter.UserId && otherCp.UserId != conversationFilter.UserId
                select new
                {
                    LastMessage =
                        lm != null
                            ? new MessageDto
                            {
                                Id = lm.LastMessage.Id,
                                Content = lm.LastMessage.Content,
                                SenderId = lm.LastMessage.SenderId,
                                MessageType = lm.LastMessage.MessageType,
                                Timestamp = lm.LastMessage.Timestamp,
                            }
                            : null,
                    ConversationId = cp.ConversationId,
                    IsSeen = lm != null && cp.LastReadMessageId >= lm.LastMessage.Id,
                    OtherParticipantId = otherCp.UserId
                };

            var tempData = await conversationsQuery
                .Skip((conversationFilter.CurrentPage - 1) * conversationFilter.PageSize)
                .Take(conversationFilter.PageSize)
                .ToListAsync();

            List<int> otherParticipantIds = tempData.Select(q => q.OtherParticipantId).ToList();
            Dictionary<int, UserPreviewDto> previews = _context
                .User.Include(q => q.Info)
                .Where(q => otherParticipantIds.Contains(q.Id))
                .Select(q => UserPreviewFactory.Create(q))
                .ToDictionary(k => k.Id, v => v);

            var data = tempData.Select(item => new ConversationListItemDto
            {
                ConversationId = item.ConversationId,
                LastMessage = item.LastMessage,
                IsSeen = item.IsSeen,
                UserPreview = previews.ContainsKey(item.OtherParticipantId) ? previews[item.OtherParticipantId] : null!
            }).ToList();

            return new PagedListDto<ConversationListItemDto>
            {
                CurrentPage = conversationFilter.CurrentPage,
                PageSize = data.Count,
                TotalCount = totalCount,
                TotalPages = (int)Math.Ceiling(totalCount / (double)conversationFilter.PageSize),
                Data = data,
            };
        }

        public async Task<int> GetOrCreateConversationAsync(int userId, int recipientId)
        {
            // Check if a conversation already exists involving both the user and driver
            int existingConversation = await _context
                .ConversationParticipant.Where(cp => cp.UserId == userId)
                .Join(
                    _context.ConversationParticipant,
                    userParticipant => userParticipant.ConversationId,
                    driverParticipant => driverParticipant.ConversationId,
                    (userParticipant, driverParticipant) =>
                        new { userParticipant, driverParticipant }
                )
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
                    LastReadMessageId = 0,
                },
                new ConversationParticipantEntity
                {
                    ConversationId = newConversation.Id,
                    UserId = recipientId,
                    LastReadMessageId = 0,
                },
            };

            _context.ConversationParticipant.AddRange(participants);
            await _context.SaveChangesAsync();

            // Return the new conversation details
            return newConversation.Id;
        }

        public async Task<int> GetOrCreateConversationForTripReservationAsync(
            int userId,
            int tripId
        )
        {
            int driverId = await _context
                .ActiveTrip.Where(t => t.Id == tripId)
                .Select(t => t.DriverId)
                .FirstOrDefaultAsync();

            // Check if a conversation already exists involving both the user and driver
            int existingConversation = await _context
                .ConversationParticipant.Where(cp => cp.UserId == userId)
                .Join(
                    _context.ConversationParticipant,
                    userParticipant => userParticipant.ConversationId,
                    driverParticipant => driverParticipant.ConversationId,
                    (userParticipant, driverParticipant) =>
                        new { userParticipant, driverParticipant }
                )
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
                    LastReadMessageId = 0,
                },
                new ConversationParticipantEntity
                {
                    ConversationId = newConversation.Id,
                    UserId = driverId,
                    LastReadMessageId = 0,
                },
            };

            _context.ConversationParticipant.AddRange(participants);
            await _context.SaveChangesAsync();

            // Return the new conversation details
            return newConversation.Id;
        }

        public async Task<Dictionary<int, HashSet<int>>> GetConversationParticipants()
        {
            var conversationParticipants = await _context
                .ConversationParticipant.GroupBy(cp => cp.ConversationId)
                .ToDictionaryAsync(
                    group => group.Key,
                    group => group.Select(cp => cp.UserId).ToHashSet()
                );

            return conversationParticipants;
        }
    }
}
