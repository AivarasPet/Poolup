using CarPool.Api.DTOs;
using CarPool.Api.Enum;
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

        public static ErrorResponse Get(CarpoolApiErrorCodes errorCode, string? message = null)
        {
            return new ErrorResponse(errorCode, message ?? errorCode.ToString());
        }
    }
}
