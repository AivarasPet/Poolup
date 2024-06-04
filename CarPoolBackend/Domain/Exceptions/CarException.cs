using Carpool.Domain.Enum.Exceptions;

namespace Carpool.Domain.Exceptions
{
    public class CarException : BaseException
    {
        public CarExceptionType CarExceptionType { get; private set; }

        public CarException(string message, CarExceptionType carExceptionType)
            : base(message)
        {
            CarExceptionType = carExceptionType;
        }

        public CarException(CarExceptionType carExceptionType)
            : base()
        {
            CarExceptionType = carExceptionType;
        }
    }
}
