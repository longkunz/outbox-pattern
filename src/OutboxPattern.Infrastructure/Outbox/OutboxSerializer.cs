using System.Text.Json;
using OutboxPattern.Contracts.Orders;
using OutboxPattern.Domain.Common;
using OutboxPattern.Domain.Orders;

namespace OutboxPattern.Infrastructure.Outbox;

internal static class OutboxSerializer
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public static OutboxMessage CreateMessage(IDomainEvent domainEvent)
    {
        var integrationEvent = MapToIntegrationEvent(domainEvent);
        var eventType = integrationEvent.GetType().FullName ?? integrationEvent.GetType().Name;
        var content = JsonSerializer.Serialize(integrationEvent, integrationEvent.GetType(), JsonOptions);

        return OutboxMessage.Create(eventType, content, domainEvent.OccurredOnUtc);
    }

    private static object MapToIntegrationEvent(IDomainEvent domainEvent)
    {
        return domainEvent switch
        {
            OrderCreatedDomainEvent orderCreated => new OrderCreatedIntegrationEvent(
                Guid.NewGuid(),
                orderCreated.OrderId,
                orderCreated.CustomerName,
                orderCreated.ProductName,
                orderCreated.Quantity,
                orderCreated.UnitPrice,
                orderCreated.TotalAmount,
                orderCreated.OccurredOnUtc),
            _ => throw new InvalidOperationException(
                $"Domain event {domainEvent.GetType().Name} does not have an integration event mapping.")
        };
    }
}
