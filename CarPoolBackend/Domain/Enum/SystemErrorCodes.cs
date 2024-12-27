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
        BadRequest = 7,
    }
}
