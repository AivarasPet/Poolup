using Carpool.Domain.Enum.Exceptions;

namespace Carpool.Domain.Exceptions
{
    public class TripException : BaseException
    {
        public TripExceptionType TripExceptionType { get; private set; }

        public TripException(string message, TripExceptionType tripExceptionType)
            : base(message)
        {
            TripExceptionType = tripExceptionType;
        }

        public TripException(TripExceptionType tripExceptionType)
            : base()
        {
            TripExceptionType = tripExceptionType;
        }
    }
}
