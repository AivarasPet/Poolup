namespace Carpool.Infrastructure.Entities
{
    public class ConversationParticipantEntity
    {
        public int Id { get; set; }
        public int ConversationId { get; set; }
        public int UserId { get; set; }
        // public Guid LastReadMessageId { get; set; }
    }
}
