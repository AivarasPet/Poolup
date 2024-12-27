using Carpool.Domain.Enum;
using CarPool.Api.Enum;

namespace CarPool.Api.Mappers
{
    public static class ApiErrorMapper
    {
        public static CarpoolApiErrorCodes Map(SystemErrorCodes systemErrorCode)
        {
            var carpoolErrorCode = systemErrorCode switch
            {
                SystemErrorCodes.DuplicateTripReviewCannotBeInserted => CarpoolApiErrorCodes.UserReviewNotFound,
                _ => CarpoolApiErrorCodes.UnknownError,
            };

            return carpoolErrorCode;
        }
    }
}
