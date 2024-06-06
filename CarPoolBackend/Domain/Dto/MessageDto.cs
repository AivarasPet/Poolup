using Carpool.Domain.Enum;

namespace Carpool.Domain.Dto
{
    public class MessageDto
    {
        public Guid Id { get; set; }
        public string? Content { get; set; }
        public int SenderId { get; set; }
        public MessageType MessageType { get; set; }
        public DateTime Timestamp { get; set; }
    }
}
