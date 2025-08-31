using Carpool.Domain.DomainObjects;
using Carpool.Domain.Enum;

namespace Carpool.Application.DTOs
{
    public class MessageDto
    {
        public long Id { get; set; }
        public string? Content { get; set; }
        public int SenderId { get; set; }
        public MessageType MessageType { get; set; }
        public DateTime Timestamp { get; set; }
        public int ConversationId { get; set; }
        public bool IsMine { get; set; }

        public static MessageDto FromDomain(Message message)
        {
            return new MessageDto()
            {
                Id = message.Id,
                Content = message.Content,
                MessageType = message.MessageType,
                SenderId = message.SenderId,
                Timestamp = message.Timestamp,
                ConversationId = message.ConversationId
            };
        }
    }
}
