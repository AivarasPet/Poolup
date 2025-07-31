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
                SystemErrorCodes.TooManyVerificationRequestsPerNumber =>
                    CarpoolApiErrorCodes.TooManyVerificationRequests,
                SystemErrorCodes.PhoneVerificationFailedToSend =>
                    CarpoolApiErrorCodes.PhoneVerificationFailedToSend,
                SystemErrorCodes.PhoneVerificationRequestHasNotBeenMade =>
                    CarpoolApiErrorCodes.PhoneVerificationRequestHasNotBeenMade,
                SystemErrorCodes.PhoneVerificationIncorrectCode =>
                    CarpoolApiErrorCodes.PhoneVerificationIncorrectCode,
                SystemErrorCodes.TooManyVerificationRequests =>
                    CarpoolApiErrorCodes.TooManyVerificationRequests,
                SystemErrorCodes.PhoneNumberWrongFormat =>
                    CarpoolApiErrorCodes.PhoneNumberWrongFormat,                
                SystemErrorCodes.FailedToAddTripReservation =>
                    CarpoolApiErrorCodes.FailedToAddTripReservation,
                SystemErrorCodes.InvalidTripLocations =>
                    CarpoolApiErrorCodes.InvalidTripLocations,
                SystemErrorCodes.AmenitiesMustBeDistinct =>
                    CarpoolApiErrorCodes.AmenitiesMustBeDistinct,                
                SystemErrorCodes.TripLocationPrioritiesMustBeUnique =>
                    CarpoolApiErrorCodes.TripLocationPrioritiesMustBeUnique,
                SystemErrorCodes.FacebookTokenInvalid =>
                    CarpoolApiErrorCodes.FacebookTokenInvalid,
                SystemErrorCodes.FacebookTokenExpired =>
                    CarpoolApiErrorCodes.FacebookTokenExpired,
                SystemErrorCodes.UserHasNoAccessToThisCar =>
                    CarpoolApiErrorCodes.UserHasNoAccessToThisCar,
                SystemErrorCodes.UserHasNoAccessToThisTrip =>
                    CarpoolApiErrorCodes.UserHasNoAccessToThisTrip,
                SystemErrorCodes.InvalidStarRating =>
                    CarpoolApiErrorCodes.InvalidStarRating,
                SystemErrorCodes.UserNotFound =>
                    CarpoolApiErrorCodes.UserNotFound,
                SystemErrorCodes.InvalidReviewData =>
                    CarpoolApiErrorCodes.InvalidReviewData,
                SystemErrorCodes.TripNotFound =>
                    CarpoolApiErrorCodes.TripNotFound,
                SystemErrorCodes.OneReservationPerTripOnly =>
                    CarpoolApiErrorCodes.OneReservationPerTripOnly,
                SystemErrorCodes.TripReservationUnauthorized =>
                    CarpoolApiErrorCodes.TripReservationUnauthorized,
                SystemErrorCodes.CannotUpdateTheSameStatusCode =>
                    CarpoolApiErrorCodes.CannotUpdateTheSameStatusCode,
                SystemErrorCodes.FailedToInsertAutoReviewAndRevoke =>
                    CarpoolApiErrorCodes.FailedToInsertAutoReviewAndRevoke,
                SystemErrorCodes.InvalidModel =>
                    CarpoolApiErrorCodes.InvalidModel,
                _ => CarpoolApiErrorCodes.UnknownError,
            };

            return carpoolErrorCode;
        }
    }
}
