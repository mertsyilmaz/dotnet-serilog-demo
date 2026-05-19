namespace DotnetSerilogDemo.Api.Models;

public record CreateOrderRequest(
    string CustomerId,
    string ProductId,
    int Quantity,
    decimal UnitPrice
);

public record OrderResponse(
    string OrderId,
    string CustomerId,
    string ProductId,
    int Quantity,
    decimal TotalAmount,
    DateTime CreatedAt
);