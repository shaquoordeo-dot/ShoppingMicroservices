
using OrderService.DTOs;
using OrderService.Models;
using OrderService.Mappers;
using OrderService.Repositories.Interfaces;
using OrderService.Services.Interfaces;
using System.Net.Http.Json;
using OrderService.Exceptions;

namespace OrderService.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _repository;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ILogger<OrderService> _logger;

        public OrderService(
            IOrderRepository repository,
            IHttpClientFactory httpClientFactory,
            IHttpContextAccessor httpContextAccessor, ILogger<OrderService> logger)
        {
            _repository = repository;
            _httpClientFactory = httpClientFactory;
            _httpContextAccessor = httpContextAccessor;
            _logger = logger;
        }

        public async Task<OrderResponseDto> CreateOrderAsync(CreateOrderRequestDto request,CancellationToken cancellationToken)
        {
            _logger.LogInformation("Creating order for customer: {CustomerName}", request.CustomerName);
            var client =
                _httpClientFactory.CreateClient("ProductService");

            // Forward the incoming JWT to ProductService
            var authorizationHeader =
                _httpContextAccessor.HttpContext?
                    .Request.Headers.Authorization.ToString();

            if (!string.IsNullOrEmpty(authorizationHeader))
            {
                client.DefaultRequestHeaders.TryAddWithoutValidation(
                    "Authorization", authorizationHeader);
            }

            var order = new Order
            {
                OrderNumber = Guid.NewGuid().ToString("N"),
                CustomerName = request.CustomerName,
                OrderDate = DateTime.UtcNow,
                Status = "Pending"
            };

            foreach (var item in request.Items)
            {
                if (item.Quantity <= 0)
                    throw new ArgumentException(
                        "Quantity must be greater than zero.");
                _logger.LogInformation("Fetching product details for ProductId: {ProductId}",item.ProductId);
                var response = await client.GetAsync($"api/products/{item.ProductId}", cancellationToken);

                if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    throw new InvalidOperationException(
                        $"Product {item.ProductId} was not found.");
                }

                if (!response.IsSuccessStatusCode)
                {
                    throw new HttpRequestException(
                        $"ProductService returned status code: {(int)response.StatusCode}");
                }

                var product = await response.Content
                    .ReadFromJsonAsync<ProductResponseDto>();

                if (product == null)
                {
                    throw new InvalidOperationException(
                        "Unable to retrieve product details.");
                }
                if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    throw new ProductNotFoundException(
                        $"Product {item.ProductId} was not found.");
                }
                var orderItem = new OrderItem
                {
                    ProductId = product.Id,
                    ProductName = product.Name,
                    Quantity = item.Quantity,
                    UnitPrice = product.Price,
                    TotalPrice = product.Price * item.Quantity
                };

                order.Items.Add(orderItem);
                order.TotalAmount += orderItem.TotalPrice;
            }

            var savedOrder =
                await _repository.CreateOrderAsync(order);
            _logger.LogInformation("Order created successfully. OrderId: {OrderId}", savedOrder.Id);

            return OrderMapper.ToResponseDto(savedOrder);
        }
        public async Task<PaginationResponseDto<OrderResponseDto>> GetAllOrdersAsync(PaginationRequestDto request)
        {
            var result = await _repository.GetAllOrdersAsync(
                                request.PageNumber,
                                request.PageSize,
                                request.SortBy,
                                request.SortOrder);

            var orders = result.Orders
                .Select(OrderMapper.ToResponseDto)
                .ToList();

            return new PaginationResponseDto<OrderResponseDto>
            {
                PageNumber = request.PageNumber,
                PageSize = request.PageSize,
                TotalRecords = result.TotalRecords,
                TotalPages = (int)Math.Ceiling(
                    (double)result.TotalRecords / request.PageSize),
                Data = orders
            };
        }

        public async Task<OrderResponseDto?> GetOrderByIdAsync(int id)
        {
            var order = await _repository.GetOrderByIdAsync(id);

            if (order == null)
                return null;

            return OrderMapper.ToResponseDto(order);
        }

        public async Task<OrderResponseDto?> UpdateOrderStatusAsync(int id, UpdateOrderStatusRequestDto request)
        {
            var allowedStatuses = new[]
            {
                "Pending",
                "Confirmed",
                "Shipped",
                "Delivered",
                "Cancelled"
            };

            var status = allowedStatuses.FirstOrDefault(
                s => s.Equals(request.Status, StringComparison.OrdinalIgnoreCase));

            if (status == null)
            {
                throw new ArgumentException("Invalid order status.");
            }

            var order = await _repository.GetOrderByIdAsync(id);

            if (order == null)
                return null;

            order.Status = status;

            var updatedOrder = await _repository.UpdateOrderAsync(id, order);

            if (updatedOrder == null)
                return null;

            return OrderMapper.ToResponseDto(updatedOrder);
        }
        public async Task<bool> DeleteOrderAsync(int id)
        {
            var existingOrder = await _repository.GetOrderByIdAsync(id);

            if (existingOrder == null)
                return false;

            return await _repository.DeleteOrderAsync(id);
        }
    }
}
