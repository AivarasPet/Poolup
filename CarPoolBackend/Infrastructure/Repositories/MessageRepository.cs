using Carpool.Application.Interfaces.Repositories;
using Carpool.Domain.Dto;
using Carpool.Domain.SearchPredicates;
using Infrastructure.BaseDbContexts;
using Microsoft.EntityFrameworkCore;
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
                                && msg.Timestamp > messageSearchPredicate.Since
                            orderby msg.Timestamp descending
                            select new MessageDto 
                            {
                                Id = msg.Id,
                                Content = msg.Content,
                                SenderId = msg.SenderId,
                                MessageType = msg.MessageType,
                                Timestamp = msg.Timestamp
                            })
                           .Skip((messageSearchPredicate.CurrentPage-1) * messageSearchPredicate.PageSize)
                           .Take(messageSearchPredicate.PageSize);

            return await messages.ToListAsync();
        }

    }
}
