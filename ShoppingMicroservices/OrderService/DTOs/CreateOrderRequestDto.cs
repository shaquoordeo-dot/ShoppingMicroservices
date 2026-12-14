using System.ComponentModel.DataAnnotations;
namespace OrderService.DTOs
{
    public class CreateOrderRequestDto
    {
        [Required(ErrorMessage = "Customer name is required.")]
        [StringLength(100, MinimumLength = 3,
            ErrorMessage = "Customer name must be between 3 and 100 characters.")]
        public string CustomerName { get; set; } = string.Empty;

        [Required(ErrorMessage = "At least one order item is required.")]
        [MinLength(1, ErrorMessage = "Please add at least one order item.")]
        public List<CreateOrderItemDto> Items { get; set; } = new();
    }
}
