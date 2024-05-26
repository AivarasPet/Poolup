namespace Carpool.Domain.Enum
{
    public enum ReservationStatus : byte
    {
        None = 0,
        Initial = 1,
        Accepted = 2,
        Rejected = 3,
        Canceled = 4, // By the reserver
    }
}
