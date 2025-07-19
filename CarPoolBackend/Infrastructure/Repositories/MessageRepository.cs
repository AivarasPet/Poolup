using Carpool.Application.Interfaces.Repositories;
using Carpool.Domain.DomainObjects;
using Carpool.Domain.Dto;
using Carpool.Domain.Filters;
using Carpool.Infrastructure.Entities;
using Infrastructure.BaseDbContexts;
using Microsoft.EntityFrameworkCore;

namespace Carpool.Infrastructure.Repositories
{
    public class MessageRepository : IMessageRepository
    {
        private readonly CarPoolDbContext _context;

        public MessageRepository(CarPoolDbContext context)
        {
            _context = context;
        }

        public async Task<PagedListDto<MessageDto>> List(MessageFilter messageFilter, int userId)
        {


            var messagesQuery = (
                from cp in _context.ConversationParticipant
                join msg in _context.Message on cp.ConversationId equals msg.ConversationId
                where cp.ConversationId == messageFilter.ConversationId && cp.UserId == userId
                orderby msg.Timestamp descending
                select new MessageDto
                {
                    Id = msg.Id,
                    Content = msg.Content,
                    SenderId = msg.SenderId,
                    MessageType = msg.MessageType,
                    Timestamp = msg.Timestamp,
                }
            ).AsQueryable();

            var totalCount = await messagesQuery.CountAsync();
            var data = await messagesQuery.Skip((messageFilter.CurrentPage - 1) * messageFilter.PageSize).Take(messageFilter.PageSize).ToListAsync();

            // Read status functionality
            if (messageFilter.CurrentPage == 1)
            {
                var lastMessageId = data.LastOrDefault()?.Id;

                if (lastMessageId.HasValue)
                {
                    await _context.ConversationParticipant
                        .Where(cp => cp.ConversationId == messageFilter.ConversationId && cp.UserId == userId)
                        .ExecuteUpdateAsync(setters => setters
                            .SetProperty(cp => cp.LastReadMessageId, lastMessageId.Value));
                }
            }


            PagedListDto<MessageDto> toReturn =  new()
            {
                CurrentPage = messageFilter.CurrentPage,
                PageSize = data.Count,
                TotalCount = totalCount,
                TotalPages = (int)Math.Ceiling(totalCount / (double)messageFilter.PageSize),
                Data = data
            };

            return toReturn;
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
            });

            _context.Message.AddRange(messageEntities);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task UpdateSenderLastReadStatusAsync(IEnumerable<Message> messages)
        {
            // Group messages by sender and conversation, taking the max message ID for each group
            var senderUpdates = messages
                .GroupBy(m => new { m.SenderId, m.ConversationId })
                .Select(g => new { 
                    SenderId = g.Key.SenderId, 
                    ConversationId = g.Key.ConversationId,
                    MaxMessageId = g.Max(m => m.Id)
                });

            foreach (var update in senderUpdates)
            {
                await _context.ConversationParticipant
                    .Where(cp => cp.ConversationId == update.ConversationId && cp.UserId == update.SenderId)
                    .ExecuteUpdateAsync(setters => setters
                        .SetProperty(cp => cp.LastReadMessageId, update.MaxMessageId));
            }
        }
    }
}
