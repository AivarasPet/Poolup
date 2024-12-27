using CarPool.Api.DTOs;
using Carpool.Domain.Enum;

namespace CarPool.Api.Mappers
{
    public static class ErrorResponseFactory
    {
        public static ErrorResponse Get(SystemErrorCodes errorCode, string? message = null)
        {
            var carpoolError = ApiErrorMapper.Map(errorCode);
            return new ErrorResponse(carpoolError, message ?? carpoolError.ToString());
        }
    }
}
