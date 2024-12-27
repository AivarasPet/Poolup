using CarPool.Api.Enum;

namespace CarPool.Api.DTOs
{
    public record ErrorResponse(CarpoolApiErrorCodes ErrorCode, string ErrorMessage);
}
