namespace Carpool.Domain.Enum.Exceptions
{
    public enum TripReservationExceptionType
    {
        None = 0,
        Unauthorized = 1,
        OneReservationPerTripOnly = 2,
    }
}
