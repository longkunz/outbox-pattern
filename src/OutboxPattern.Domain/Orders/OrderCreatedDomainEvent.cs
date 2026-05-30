using OutboxPattern.Domain.Common;

namespace OutboxPattern.Domain.Orders;

public sealed record OrderCreatedDomainEvent(
    Guid OrderId,
    string CustomerName,
    string ProductName,
    int Quantity,
    decimal UnitPrice,
    decimal TotalAmount,
    DateTime OccurredOnUtc) : IDomainEvent;
