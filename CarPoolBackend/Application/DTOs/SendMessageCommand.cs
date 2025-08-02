using System.ComponentModel.DataAnnotations;
using Carpool.Domain.Enum;

namespace Carpool.Application.DTOs
{
    public class SendMessageCommand
    {
        public int ConversationId { get; set; }
        
        [Required]
        [StringLength(1000)]
        public string Content { get; set; } = string.Empty;
        
        public int SenderId { get; set; }
        
        public MessageType MessageType { get; set; } = MessageType.Basic;
    }
}