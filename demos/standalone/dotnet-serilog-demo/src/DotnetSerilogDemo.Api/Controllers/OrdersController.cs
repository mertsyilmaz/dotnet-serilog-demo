using DotnetSerilogDemo.Api.Models;
using DotnetSerilogDemo.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace DotnetSerilogDemo.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;
    private readonly ILogger<OrdersController> _logger;

    public OrdersController(IOrderService orderService, ILogger<OrdersController> logger)
    {
        _orderService = orderService;
        _logger = logger;
    }

    [HttpPost]
    public async Task<IActionResult> CreateOrder([FromBody] CreateOrderRequest request)
    {
        _logger.LogInformation(
            "CreateOrder endpoint called for customer {CustomerId}",
            request.CustomerId);

        var order = await _orderService.CreateOrderAsync(request);

        return CreatedAtAction(nameof(GetOrder), new { orderId = order.OrderId }, order);
    }

    [HttpGet("{orderId}")]
    public async Task<IActionResult> GetOrder(string orderId)
    {
        var order = await _orderService.GetOrderAsync(orderId);

        if (order is null)
            return NotFound(new { Message = $"Order {orderId} not found." });

        return Ok(order);
    }
}