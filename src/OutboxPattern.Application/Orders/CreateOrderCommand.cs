namespace OutboxPattern.Application.Orders;

public sealed record CreateOrderCommand(
    string CustomerName,
    string ProductName,
    int Quantity,
    decimal UnitPrice);
