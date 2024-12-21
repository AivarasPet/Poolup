using Carpool.Domain.Enum.Exceptions;

namespace Carpool.Domain.Exceptions
{
    public class TripReservationException : BaseException
    {
        public TripReservationExceptionType _tripReservationExceptionType { get; private set; }

        public TripReservationException(
            string message,
            TripReservationExceptionType tripReservationExceptionType
        )
            : base(message)
        {
            _tripReservationExceptionType = tripReservationExceptionType;
        }

        public TripReservationException(TripReservationExceptionType tripReservationExceptionType)
            : base()
        {
            _tripReservationExceptionType = tripReservationExceptionType;
        }
    }
}
