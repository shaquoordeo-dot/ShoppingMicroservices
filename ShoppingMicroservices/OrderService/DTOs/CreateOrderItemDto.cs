using System.ComponentModel.DataAnnotations;
namespace OrderService.DTOs
{
    public class CreateOrderItemDto
    {
        [Range(1, int.MaxValue,
           ErrorMessage = "Product ID must be greater than zero.")]
        public int ProductId { get; set; }

        [Range(1, 1000,
            ErrorMessage = "Quantity must be between 1 and 1000.")]
        public int Quantity { get; set; }
    }
}
