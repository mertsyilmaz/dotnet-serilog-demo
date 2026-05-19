using DotnetSerilogDemo.Api.Models;

namespace DotnetSerilogDemo.Api.Services;

public interface IOrderService
{
    Task<OrderResponse> CreateOrderAsync(CreateOrderRequest request);
    Task<OrderResponse?> GetOrderAsync(string orderId);
}

public class OrderService : IOrderService
{
    private readonly ILogger<OrderService> _logger;

    private static readonly Dictionary<string, OrderResponse> _orders = new();

    public OrderService(ILogger<OrderService> logger)
    {
        _logger = logger;
    }

    public async Task<OrderResponse> CreateOrderAsync(CreateOrderRequest request)
    {
        _logger.LogInformation(
            "Creating order for customer {CustomerId}, product {ProductId}, quantity {Quantity}",
            request.CustomerId,
            request.ProductId,
            request.Quantity);

        if (request.Quantity <= 0)
        {
            _logger.LogWarning(
                "Order creation failed: invalid quantity {Quantity} for customer {CustomerId}",
                request.Quantity,
                request.CustomerId);

            throw new ArgumentException("Quantity must be greater than zero.");
        }

        if (request.UnitPrice <= 0)
        {
            _logger.LogWarning(
                "Order creation failed: invalid unit price {UnitPrice} for customer {CustomerId}",
                request.UnitPrice,
                request.CustomerId);

            throw new ArgumentException("Unit price must be greater than zero.");
        }

        var orderId = $"ORD-{Guid.NewGuid().ToString("N")[..8].ToUpper()}";
        var totalAmount = request.Quantity * request.UnitPrice;

        var order = new OrderResponse(
            orderId,
            request.CustomerId,
            request.ProductId,
            request.Quantity,
            totalAmount,
            DateTime.UtcNow
        );

        _orders[orderId] = order;

        _logger.LogInformation(
            "Order {OrderId} created successfully for customer {CustomerId}, total amount {TotalAmount}",
            orderId,
            request.CustomerId,
            totalAmount);

        await Task.CompletedTask;
        return order;
    }

    public async Task<OrderResponse?> GetOrderAsync(string orderId)
    {
        _logger.LogDebug("Fetching order {OrderId}", orderId);

        _orders.TryGetValue(orderId, out var order);

        if (order is null)
        {
            _logger.LogWarning("Order {OrderId} not found", orderId);
        }
        else
        {
            _logger.LogDebug(
                "Order {OrderId} retrieved for customer {CustomerId}",
                orderId,
                order.CustomerId);
        }

        await Task.CompletedTask;
        return order;
    }
}