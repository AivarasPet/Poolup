using Carpool.Domain.Enum;

namespace CarPool.Api.DTOs.Responses
{
    public record MessageResponseDto(
        long Id,
        string? Content,
        int SenderId,
        MessageType MessageType,
        DateTime Timestamp,
        int ConversationId,
        bool IsMine
    );
}
