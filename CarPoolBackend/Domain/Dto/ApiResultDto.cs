namespace Carpool.Domain.Dto
{
    public class ApiResultDto<T>
    {
        public T? Result { get; set; }
        public string? Error { get; set; }
    }
}
