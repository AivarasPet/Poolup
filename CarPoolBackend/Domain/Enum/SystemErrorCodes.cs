namespace Carpool.Domain.Enum
{
    public enum SystemErrorCodes
    {
        None = 0,
        DuplicateTripReviewCannotBeInserted = 1,
        UserHasNoAccessToThisCar = 2,
        UserHasNoAccessToThisTrip = 3,
        OneReservationPerTripOnly = 4,
        TripReservationUnauthorized = 5,
        MaximumNumberOfCarsAdded = 6,
        TooManyVerificationRequestsPerNumber = 7,
        PhoneVerificationFailedToSend = 8,
        PhoneVerificationRequestHasNotBeenMade = 9,
        PhoneVerificationIncorrectCode = 10,
        TooManyVerificationRequests = 11,
        TripNotFound = 12,
        FailedToInsertAutoReviewAndRevoke = 13,
        CannotUpdateTheSameStatusCode = 14,
        PhoneNumberWrongFormat = 15,
        FailedToAddTripReservation = 16,
        UnexpectedError = 17,
        AmenitiesMustBeDistinct = 18,
        InvalidTripLocations = 19,
        TripLocationPrioritiesMustBeUnique = 20,
        FacebookTokenInvalid = 21,
        FacebookTokenExpired = 22,
        UserCreationFailed = 23,
        ProfilePictureDownloadFailed = 24,
        ProfilePictureUploadFailed = 25,
        ProfilePictureUpdateFailed = 26,
    }
}
