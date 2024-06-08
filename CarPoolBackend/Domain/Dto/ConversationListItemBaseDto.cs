namespace Carpool.Domain.Dto
{
    public class ConversationListItemBaseDto
    {
        public int ConversationId { get; set; }
        public MessageDto? LastMessage { get; set; }
        public bool IsSeen { get; set; }
    }
}
