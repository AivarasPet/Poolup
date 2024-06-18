using Carpool.Application.Interfaces.Repositories;
using Carpool.Domain.DomainObjects;
using Carpool.Domain.Dto;
using Carpool.Domain.Enum;
using Carpool.Domain.SearchPredicates;
using Dapper;
using Infrastructure.BaseDbContexts;
using Microsoft.EntityFrameworkCore;
using System.Data.SqlClient;
using System.Linq;

namespace Carpool.Infrastructure.Repositories
{
    public class MessageRepository : IMessageRepository
    {
        private readonly CarPoolDbContext _context;

        public MessageRepository(CarPoolDbContext context)
        {
            _context = context;
        }

        public async Task<List<MessageDto>> List(MessageSearchPredicate messageSearchPredicate)
        {
            var messages = (from cp in _context.ConversationParticipant
                            join msg in _context.Message
                            on cp.ConversationId equals msg.ConversationId
                            where cp.ConversationId == messageSearchPredicate.ConversationId
                                && cp.UserId == messageSearchPredicate.UserId
                            orderby msg.Timestamp descending
                            select new MessageDto
                            {
                                Id = msg.Id,
                                Content = msg.Content,
                                SenderId = msg.SenderId,
                                MessageType = msg.MessageType,
                                Timestamp = msg.Timestamp
                            })
                           .Skip((messageSearchPredicate.CurrentPage - 1) * messageSearchPredicate.PageSize)
                           .Take(messageSearchPredicate.PageSize);

            return await messages.ToListAsync();
        }

        public async Task<bool> SendMessageAsync(Message message)
        {
            var query = @"
                INSERT INTO Messages (Id, ConversationId, Timestamp, SenderId, MessageType, Content)
                SELECT @Id, @ConversationId, @Timestamp, @SenderId, @MessageType, @Content
                FROM ConversationParticipants
                WHERE ConversationId = @ConversationId AND UserId = 1;
            ";

            using (var connection = new SqlConnection())
            {
                var parameters = new
                {
                    Id = message.Id,
                    ConversationId = message.ConversationId,
                    Timestamp = message.Timestamp,
                    SenderId = message.SenderId,
                    MessageType = message.MessageType,
                    Content = message.Content ?? (object)DBNull.Value
                };

                var rowsAffected = await connection.ExecuteAsync(query, parameters);

                return rowsAffected > 0;
            }
        }
    }
}
