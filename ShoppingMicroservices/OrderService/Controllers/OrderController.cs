
using Microsoft.AspNetCore.Mvc;
using OrderService.DTOs;
using OrderService.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;

namespace OrderService.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class OrderController : ControllerBase
    {
        private readonly IOrderService _orderService;
        private readonly ILogger<OrderController> _logger;

        public OrderController(IOrderService orderService, ILogger<OrderController> logger)
        {
            _orderService = orderService;
            _logger = logger;
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrder(CreateOrderRequestDto request, CancellationToken cancellationToken)
        {
            _logger.LogInformation(
                "Received request to create an order");

            var result = await _orderService.CreateOrderAsync(
                request, cancellationToken);

            return CreatedAtAction(nameof(GetOrderById),new { id = result.Id },new ApiResponseDto<OrderResponseDto>
            {
                Success = true,
                Message = "Order created successfully.",
                Data = result
            });
        }

        [HttpGet("paged")]
        public async Task<IActionResult> GetAllOrders([FromQuery] PaginationRequestDto request)
        {
            var result = await _orderService.GetAllOrdersAsync(request);

            return Ok(new ApiResponseDto<PaginationResponseDto<OrderResponseDto>>
            {
                Success = true,
                Message = "Orders retrieved successfully.",
                Data = result
            });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetOrderById(int id)
        {
            var order = await _orderService.GetOrderByIdAsync(id);

            if (order == null)
                return NotFound();

            return Ok(new ApiResponseDto<OrderResponseDto>
            {
                Success = true,
                Message = "Order retrieved successfully.",
                Data = order
            });
        }

        [HttpPatch("{id}/status")]
        public async Task<IActionResult> UpdateOrderStatus(int id, UpdateOrderStatusRequestDto request)
        {
            var result = await _orderService.UpdateOrderStatusAsync(id, request);

            if (result == null)
                return NotFound();

            return Ok(new ApiResponseDto<OrderResponseDto>
            {
                Success = true,
                Message = "Order updated successfully.",
                Data = result
            });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteOrder(int id)
        {
            var result = await _orderService.DeleteOrderAsync(id);

            if (!result)
                return NotFound();

            return Ok(new ApiResponseDto<string>
            {
                Success = true,
                Message = "Order deleted successfully.",
                Data = null
            });
        }
    }
}
