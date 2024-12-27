namespace Carpool.Domain.SearchPredicates
{
    public class ConversationFilter
    {
        public int UserId { get; set; }
        public int CurrentPage { get; set; }
        public int PageSize { get; set; }
    }
}
