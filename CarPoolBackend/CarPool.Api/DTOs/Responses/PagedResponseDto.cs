namespace CarPool.Api.DTOs.Responses
{
    public class PagedResponseDto<T>
    {
        public int PageSize { get; set; }
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
        public int TotalCount { get; set; }
        public required IEnumerable<T> Items { get; set; }
    }
}