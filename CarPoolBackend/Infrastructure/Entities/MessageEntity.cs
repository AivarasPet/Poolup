using Carpool.Domain.Enum;

namespace Carpool.Infrastructure.Entities
{
    public class MessageEntity
    {
        public Guid Id { get; set; }
        public int ConversationId { get; set; }
        public DateTime Timestamp { get; set; }
        public int SenderId { get; set; } // UserId
        public MessageType MessageType { get; set; }
        public string? Content { get; set; }
    }
}
