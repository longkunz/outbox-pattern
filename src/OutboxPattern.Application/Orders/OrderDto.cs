using OutboxPattern.Domain.Orders;

namespace OutboxPattern.Application.Orders;

public sealed record OrderDto(
    Guid Id,
    string CustomerName,
    string ProductName,
    int Quantity,
    decimal UnitPrice,
    decimal TotalAmount,
    OrderStatus Status,
    DateTime CreatedOnUtc);
