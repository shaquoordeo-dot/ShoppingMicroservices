
using System.ComponentModel.DataAnnotations;

namespace OrderService.DTOs
{
    public class PaginationRequestDto
    {
        [Range(1, int.MaxValue)]
        public int PageNumber { get; set; } = 1;

        [Range(1, 100)]
        public int PageSize { get; set; } = 10;
        public string SortBy { get; set; } = "Id";

        public string SortOrder { get; set; } = "asc";
    }
}
