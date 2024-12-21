using System.ComponentModel.DataAnnotations;

namespace Carpool.Domain.SearchPredicates
{
    public class MessageFilter
    {
        public int ConversationId { get; set; }
        public int CurrentPage { get; set; } = 1;

        [Range(10, 50)]
        public int PageSize { get; set; } = 10;
    }
}
