using Carpool.Application.Interfaces.Repositories;
using Carpool.Domain.DomainObjects;
using Carpool.Domain.Dto;
using Carpool.Domain.SearchPredicates;
using Carpool.Infrastructure.Entities;
using Dapper;
using Infrastructure.BaseDbContexts;
using Microsoft.EntityFrameworkCore;
using System.Data.SqlClient;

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
            var messages = (from cp in _context.ConversationParticipant
                            join msg in _context.Message
                            on cp.ConversationId equals msg.ConversationId
                            where cp.ConversationId == messageFilter.ConversationId
                                && cp.UserId == userId
                            orderby msg.Timestamp descending
                            select new MessageDto
                            {
                                Id = msg.Id,
                                Content = msg.Content,
                                SenderId = msg.SenderId,
                                MessageType = msg.MessageType,
                                Timestamp = msg.Timestamp
                            })
                           .Skip((messageFilter.CurrentPage - 1) * messageFilter.PageSize)
                           .Take(messageFilter.PageSize);

            return await messages.ToListAsync();
        }

        public async Task<bool> SendMessageAsync(Message message)
        {
            //TODO: Rename tables to normal format for postgres
            var query = @"
                INSERT INTO public.Message (Id, ConversationId, Timestamp, SenderId, MessageType, Content)
                SELECT @Id, @ConversationId, @Timestamp, @SenderId, @MessageType, @Content
                FROM public.ConversationParticipant
                WHERE ConversationId = @ConversationId AND UserId = @SenderId;
            ";

            // Open the connection using the existing DbContext's connection
            using (var connection = _context.Database.GetDbConnection())
            {
                if (connection.State == System.Data.ConnectionState.Closed)
                {
                    connection.Open();
                }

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
