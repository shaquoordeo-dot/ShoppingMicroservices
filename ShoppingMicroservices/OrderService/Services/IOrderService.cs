
using OrderService.DTOs;

namespace OrderService.Services.Interfaces
{
    public interface IOrderService
    {
        Task<OrderResponseDto> CreateOrderAsync(CreateOrderRequestDto request,CancellationToken cancellationToken);
        Task<PaginationResponseDto<OrderResponseDto>> GetAllOrdersAsync(PaginationRequestDto request);
        Task<OrderResponseDto?> GetOrderByIdAsync(int id);
        Task<OrderResponseDto?> UpdateOrderStatusAsync(int id, UpdateOrderStatusRequestDto request);
        Task<bool> DeleteOrderAsync(int id);
    }
}
