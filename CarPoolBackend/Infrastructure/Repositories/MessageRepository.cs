using System.Data.SqlClient;
using Carpool.Application.Interfaces.Repositories;
using Carpool.Domain.DomainObjects;
using Carpool.Domain.Dto;
using Carpool.Domain.SearchPredicates;
using Carpool.Infrastructure.Entities;
using Dapper;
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

        public async Task<List<MessageDto>> List(MessageFilter messageFilter, int userId)
        {
            var messages = (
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
            ).Skip((messageFilter.CurrentPage - 1) * messageFilter.PageSize).Take(messageFilter.PageSize);

            return await messages.ToListAsync();
        }

        public async Task<bool> InsertMessagesAsync(IEnumerable<Message> messages)
        {
            await _context.Message.AddRangeAsync(messages.Select(q => new MessageEntity()
            {
                Id = q.Id,
                Content = q.Content,
                ConversationId = q.ConversationId,
                SenderId = q.SenderId,
                MessageType = q.MessageType,
                Timestamp = q.Timestamp,
            }));

            await _context.SaveChangesAsync();

            return true;
        }
    }
}
