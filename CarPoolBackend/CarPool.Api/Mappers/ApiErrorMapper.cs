using CarPool.Api.Enum;
using Carpool.Domain.Enum;

namespace CarPool.Api.Mappers
{
    public static class ApiErrorMapper
    {
        public static CarpoolApiErrorCodes Map(SystemErrorCodes systemErrorCode)
        {
            var carpoolErrorCode = systemErrorCode switch
            {
                SystemErrorCodes.DuplicateTripReviewCannotBeInserted =>
                    CarpoolApiErrorCodes.UserReviewNotFound,
                SystemErrorCodes.MaximumNumberOfCarsAdded =>
                    CarpoolApiErrorCodes.MaximumNumberOfCarsAdded,
                _ => CarpoolApiErrorCodes.UnknownError,
            };

            return carpoolErrorCode;
        }
    }
}
