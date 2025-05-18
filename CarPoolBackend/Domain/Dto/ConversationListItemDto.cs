namespace Carpool.Domain.Dto
{
    public class ConversationListItemDto
    {
        public int ConversationId { get; set; }

        public MessageDto? LastMessage { get; set; }

        public bool IsSeen { get; set; }

        public UserPreviewDto UserPreview { get; set; }
    }
}
