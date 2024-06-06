namespace Carpool.Domain.SearchPredicates
{
    public class MessageSearchPredicate
    {
        public int ConversationId { get; set; }
        public int UserId { get; set; }
        public DateTime Since { get; set; }
        public int CurrentPage { get; set; }
        public int PageSize { get; set; }
    }
}
