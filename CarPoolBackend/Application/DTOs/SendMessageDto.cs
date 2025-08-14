namespace Carpool.Application.DTOs
{
    public record SendMessageDto
    {
        public string? Content { get; set; }
        public int ConversationId { get; set; }
    }
}
