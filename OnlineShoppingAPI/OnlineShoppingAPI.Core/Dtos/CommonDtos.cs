namespace OnlineShoppingAPI.Core.Dtos
{
    /// <summary>
    /// Pagination parameters DTO
    /// </summary>
    public class PaginationDto
    {
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 20;
    }

    /// <summary>
    /// Paginated response DTO
    /// </summary>
    public class PaginatedResponseDto<T>
    {
        public List<T> Data { get; set; } = new();
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public int TotalCount { get; set; }
        public int TotalPages { get; set; }
        public bool HasPreviousPage { get; set; }
        public bool HasNextPage { get; set; }
    }

    /// <summary>
    /// API response DTO
    /// </summary>
    public class ApiResponseDto<T>
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public T Data { get; set; }
        public List<string> Errors { get; set; } = new();
    }
}
