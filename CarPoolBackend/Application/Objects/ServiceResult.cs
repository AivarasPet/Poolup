using Carpool.Domain.Enum;

namespace Carpool.Application.Objects
{
    public class ServiceResult<T>
    {
        public T? Result { get; set; }
        public SystemErrorCodes? Error { get; set; }
    }
}
