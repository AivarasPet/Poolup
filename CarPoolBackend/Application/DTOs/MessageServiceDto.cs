using Carpool.Domain.Enum;

namespace Carpool.Application.DTOs
{
    public class MessageServiceDto
    {
        public long Id { get; set; }
        public string? Content { get; set; }
        public int SenderId { get; set; }
        public MessageType MessageType { get; set; }
        public DateTime Timestamp { get; set; }
        public int ConversationId { get; set; }
        public bool IsMine { get; set; }
    }
}