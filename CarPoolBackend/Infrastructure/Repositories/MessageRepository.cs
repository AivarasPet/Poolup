using AutoMapper;
using AutoMapper.QueryableExtensions;
using Carpool.Application.DTOs;
using Carpool.Application.Interfaces.Repositories;
using Carpool.Domain.DomainObjects;
using Carpool.Application.Queries;
using Carpool.Infrastructure.Entities;
using Infrastructure.BaseDbContexts;
using Microsoft.EntityFrameworkCore;

namespace Carpool.Infrastructure.Repositories
{
    public class MessageRepository : IMessageRepository
    {
        private readonly CarPoolDbContext _context;
        private readonly IMapper _mapper;

        public MessageRepository(CarPoolDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<PagedListDto<MessageServiceDto>> GetPagedMessagesAsync(GetMessagesQuery messageFilter, int userId)
        {
            var messagesQuery = (
                from cp in _context.ConversationParticipant
                join msg in _context.Message on cp.ConversationId equals msg.ConversationId
                where cp.ConversationId == messageFilter.ConversationId && cp.UserId == userId
                orderby msg.Timestamp descending
                select new MessageServiceDto
                {
                    Id = msg.Id,
                    Content = msg.Content ?? string.Empty,
                    SenderId = msg.SenderId,
                    MessageType = msg.MessageType,
                    Timestamp = msg.Timestamp,
                    ConversationId = msg.ConversationId,
                    IsMine = msg.SenderId == userId
                }
            ).AsQueryable();

            var totalCount = await messagesQuery.CountAsync();
            
            var data = await messagesQuery
                .Skip((messageFilter.CurrentPage - 1) * messageFilter.PageSize)
                .Take(messageFilter.PageSize)
                .ToListAsync();

            // Update read status - mark the most recent message as read when fetching first page
            if (messageFilter.CurrentPage == 1 && data.Any())
            {
                var mostRecentMessageId = data.FirstOrDefault()?.Id; // First item is most recent due to descending order

                if (mostRecentMessageId.HasValue)
                {
                    await _context.ConversationParticipant
                        .Where(cp => cp.ConversationId == messageFilter.ConversationId && cp.UserId == userId)
                        .ExecuteUpdateAsync(setters => setters
                            .SetProperty(cp => cp.LastReadMessageId, mostRecentMessageId.Value));
                }
            }

            var totalPages = (int)Math.Ceiling((double)totalCount / messageFilter.PageSize);

            return new PagedListDto<MessageServiceDto>
            {
                CurrentPage = messageFilter.CurrentPage,
                PageSize = data.Count,
                TotalCount = totalCount,
                TotalPages = totalPages,
                Items = data
            };
        }

        public async Task<bool> InsertMessagesAsync(IEnumerable<Message> messages)
        {
            var messageEntities = messages.Select(q => new MessageEntity()
            {
                Id = q.Id,
                Content = q.Content,
                ConversationId = q.ConversationId,
                SenderId = q.SenderId,
                MessageType = q.MessageType,
                Timestamp = q.Timestamp,
            }).ToList();

            _context.Message.AddRange(messageEntities);

            var senderUpdates = messages
              .GroupBy(m => new { m.SenderId, m.ConversationId })
              .ToDictionary(
                  g => (g.Key.SenderId, g.Key.ConversationId),
                  g => g.Max(m => m.Id)
              );

            if (senderUpdates.Any())
            {
                var senderIds = senderUpdates.Keys.Select(k => k.SenderId).Distinct().ToList();
                var conversationIds = senderUpdates.Keys.Select(k => k.ConversationId).Distinct().ToList();

                var participants = await _context.ConversationParticipant
                    .Where(cp => senderIds.Contains(cp.UserId) && conversationIds.Contains(cp.ConversationId))
                    .ToListAsync();

                foreach (var participant in participants)
                {
                    var key = (participant.UserId, participant.ConversationId);
                    if (senderUpdates.TryGetValue(key, out var maxMessageId))
                    {
                        // Always update or force EF to recognize the change
                        if (participant.LastReadMessageId != maxMessageId)
                        {
                            participant.LastReadMessageId = maxMessageId;
                            _context.Entry(participant).Property(p => p.LastReadMessageId).IsModified = true;
                        }
                    }
                }
            }


            // Save both messages and conversation participant updates in one transaction
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task UpdateSenderLastReadStatusAsync(IEnumerable<Message> messages)
        {
            var senderUpdates = messages
                .GroupBy(m => new { m.SenderId, m.ConversationId })
                .ToDictionary(
                    g => (g.Key.SenderId, g.Key.ConversationId),
                    g => g.Max(m => m.Id)
                );

            if (!senderUpdates.Any())
                return;

            // Get the distinct sender/conversation pairs
            var senderIds = senderUpdates.Keys.Select(k => k.SenderId).Distinct().ToList();
            var conversationIds = senderUpdates.Keys.Select(k => k.ConversationId).Distinct().ToList();

            // Query participants where both SenderId and ConversationId are in the required sets
            var participants = await _context.ConversationParticipant
                .Where(cp => senderIds.Contains(cp.UserId) && conversationIds.Contains(cp.ConversationId))
                .ToListAsync();

            // Update in-memory tracked entities
            foreach (var participant in participants)
            {
                var key = (participant.UserId, participant.ConversationId);
                if (senderUpdates.TryGetValue(key, out var maxMessageId))
                {
                    participant.LastReadMessageId = maxMessageId;
                }
            }

            // Save conversation participant updates
            await _context.SaveChangesAsync();
        }

        public async Task<Message?> GetByIdAsync(long messageId)
        {
            var messageEntity = await _context.Message
                .FirstOrDefaultAsync(m => m.Id == messageId);

            if (messageEntity == null)
                return null;

            return new Message()
            {
                Id = messageEntity.Id,
                Content = messageEntity.Content,
                ConversationId = messageEntity.ConversationId,
                SenderId = messageEntity.SenderId,
                MessageType = messageEntity.MessageType,
                Timestamp = messageEntity.Timestamp
            };
        }
    }
}
