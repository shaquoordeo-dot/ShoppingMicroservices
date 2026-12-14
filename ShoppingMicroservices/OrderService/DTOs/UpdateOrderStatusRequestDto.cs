
using System.ComponentModel.DataAnnotations;

namespace OrderService.DTOs
{
    public class UpdateOrderStatusRequestDto
    {
        [Required]
        public string Status { get; set; } = string.Empty;
    }
}
