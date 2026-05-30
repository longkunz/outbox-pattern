namespace OutboxPattern.Domain.Common;

public interface IDomainEvent
{
    DateTime OccurredOnUtc { get; }
}
