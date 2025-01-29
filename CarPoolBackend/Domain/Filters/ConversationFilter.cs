using System.ComponentModel.DataAnnotations;

namespace Carpool.Domain.SearchPredicates
{
    public class ConversationFilter
    {
        // TODO: Hide user id from swagger
        public int UserId { get; set; }

        [Range(1, 100, ErrorMessage = "CurrentPage must be at least 1.")]
        public int CurrentPage { get; set; } = 1;

        [Range(1, 50, ErrorMessage = "PageSize must be between 1 and 100.")]
        public int PageSize { get; set; } = 20;
    }
}
