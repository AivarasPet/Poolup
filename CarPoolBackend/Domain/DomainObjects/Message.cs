using Carpool.Domain.Enum;
using Domain.DomainObjects;

namespace Carpool.Domain.DomainObjects
{
    public class Message
    {
        public Message() : base()
        {
            // Default constructor for new messages
        }
        public long Id { get; set; }

        public string? Content { get; set; }
        public int SenderId { get; set; }
        public MessageType MessageType { get; set; }
        public DateTime Timestamp { get; set; }
        public int ConversationId { get; set; }
    }
}
