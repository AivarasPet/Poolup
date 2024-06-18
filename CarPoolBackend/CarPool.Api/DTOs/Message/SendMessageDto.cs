namespace CarPool.Api.DTOs.Message
{
    public record SendMessageDto
    {
        public string? Content { get; set; }
        public int ConversationId { get; set; }
    }
}
