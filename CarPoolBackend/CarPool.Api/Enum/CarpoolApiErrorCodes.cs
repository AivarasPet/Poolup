namespace CarPool.Api.Enum
{
    public enum CarpoolApiErrorCodes
    {
        UnknownError = 1,
        UserReviewNotFound = 2,
        MaximumNumberOfCarsAdded = 3,
        PhoneVerificationRequestHasNotBeenMade = 4,
        InvalidModel = 5,
        PhoneVerificationIncorrectCode = 6,
        PhoneVerificationFailedToSend = 7,
        TooManyVerificationRequests = 8,
        PhoneNumberWrongFormat = 9,
        FailedToAddTripReservation = 10,
        PhotoUploadCannotBeEmpty = 11,
        PhotoUploadSizeLimitReached = 12,
        PhotoFetchLimitExceeded = 13,
        PhotoFetchRequiresUserIds = 14,
        InvalidTripLocations = 15,
        AmenitiesMustBeDistinct = 16,
        TripLocationPrioritiesMustBeUnique = 17,
        FacebookTokenInvalid = 18,
        FacebookTokenExpired = 19,
        UserHasNoAccessToThisCar = 20,
        UserHasNoAccessToThisTrip = 21,
        InvalidStarRating = 22,
        UserNotFound = 23,
        InvalidReviewData = 24,
        TripNotFound = 25,
    }
}
