
using OrderService.Models;

namespace OrderService.Repositories.Interfaces
{
    public interface IOrderRepository
    {
        Task<Order> CreateOrderAsync(Order order);
        Task<(List<Order> Orders, int TotalRecords)> GetAllOrdersAsync(int pageNumber, int pageSize,string sortBy, string sortOrder);
        Task<Order?> GetOrderByIdAsync(int id);
        Task<Order?> UpdateOrderAsync(int id, Order order);
        Task<bool> DeleteOrderAsync(int id);
    }
}
