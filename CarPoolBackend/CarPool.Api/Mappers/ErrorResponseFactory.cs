using Carpool.Domain.Enum;
using CarPool.Api.DTOs;

namespace CarPool.Api.Mappers
{
    public static class ErrorResponseFactory
    {
        public static ErrorResponse Get(SystemErrorCodes errorCode)
        {
            var carpoolError = ApiErrorMapper.Map(errorCode);
            return new ErrorResponse(carpoolError, carpoolError.ToString());
        }
    }
}
