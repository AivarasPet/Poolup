namespace Carpool.Domain.Enum
{
    public enum TripStatus : byte
    {
        None = 0,
        Planned = 1,
        InProgress = 2,
        Completed = 3,
        Cancelled = 4,
    }
}
