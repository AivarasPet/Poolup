using Carpool.Domain.Enum;
using Domain.DomainObjects;

namespace Carpool.Domain.DomainObjects
{
    public class Message : BaseDomainObject<Guid>
    {
        public Message() : base() 
        {
            UpdateIdAfterDbInsert(Guid.NewGuid());
        }
        public string? Content { get; set; }
        public int SenderId { get; set; }
        public MessageType MessageType { get; set; }
        public DateTime Timestamp { get; set; }
        public int ConversationId { get; set; }
    }
}
