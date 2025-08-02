using System.ComponentModel.DataAnnotations;

namespace Carpool.Application.Queries
{
    public class GetMessagesQuery
    {
        public int ConversationId { get; set; }
        public int CurrentPage { get; set; } = 1;

        [Range(10, 50, ErrorMessage = "Page size must be between 10 and 50")]
        public int PageSize { get; set; } = 10;
    }
}