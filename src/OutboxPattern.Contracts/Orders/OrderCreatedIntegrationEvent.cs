namespace OutboxPattern.Contracts.Orders;

public sealed record OrderCreatedIntegrationEvent(
    Guid EventId,
    Guid OrderId,
    string CustomerName,
    string ProductName,
    int Quantity,
    decimal UnitPrice,
    decimal TotalAmount,
    DateTime OccurredOnUtc);
