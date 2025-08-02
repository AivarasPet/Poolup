namespace Carpool.Application.DTOs
{
    public class UserReviewListItemServiceDto
    {
        public long Id { get; set; }
        public string? Content { get; set; }
        public byte Stars { get; set; }
        public DateTime CreationDate { get; set; }
        public string? AuthorFirstName { get; set; }
        public string? AuthorLastName { get; set; }
    }
}