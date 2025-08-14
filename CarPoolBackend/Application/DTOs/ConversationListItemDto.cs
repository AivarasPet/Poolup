namespace Carpool.Application.DTOs
{
    public class ConversationListItemDto
    {
        public int ConversationId { get; set; }

        public MessageDto? LastMessage { get; set; }

        public bool IsSeen { get; set; }

        public UserPreviewDto UserPreview { get; set; }
    }
}
