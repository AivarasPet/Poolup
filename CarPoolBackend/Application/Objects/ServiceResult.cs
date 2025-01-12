using Carpool.Domain.Enum;

namespace Carpool.Application.Objects
{
    public class ServiceResult<T>
    {
        public T? Result { get; set; }
        public SystemErrorCodes? ErrorCode { get; set; }

        public bool IsSuccess => this.ErrorCode != null;

        public static ServiceResult<T> Error(SystemErrorCodes systemErrorCode)
        {
            return new ServiceResult<T>
            {
                ErrorCode = systemErrorCode,
            };
        }

        public static ServiceResult<T> Success(T result)
        {
            return new ServiceResult<T>
            {
                Result = result,
            };
        }
    }
}
