namespace Carpool.Domain.Enum
{
    public enum ReservationStatus : byte
    {
        None = 0,
        Pending = 1,
        Approved = 2,
        Declined = 3,
        Revoked = 4, // By the reserver
        Expired = 5,
    }
}
