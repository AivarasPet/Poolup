namespace Carpool.Domain.SearchPredicates
{
    public class MessageSearchPredicate
    {
        public int ConversationId { get; set; }
        public int UserId { get; set; }
        public DateTime Since { get; set; }
        public int Skip { get; set; }
    }
}
