namespace Carpool.Domain.Dto
{
    public class ConversationStartDto
    {
        public int UserId { get; set; }
        public required string Content { get; set; }
    }
}
