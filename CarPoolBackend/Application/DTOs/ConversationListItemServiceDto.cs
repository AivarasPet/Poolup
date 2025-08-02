namespace Carpool.Application.DTOs
{
    public class ConversationListItemServiceDto
    {
        public int ConversationId { get; set; }
        public MessageServiceDto? LastMessage { get; set; }
        public bool IsSeen { get; set; }
        public UserPreviewServiceDto UserPreview { get; set; } = null!;
    }
}