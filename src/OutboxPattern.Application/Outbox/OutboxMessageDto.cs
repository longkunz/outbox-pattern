namespace OutboxPattern.Application.Outbox;

public sealed record OutboxMessageDto(
    Guid Id,
    string Type,
    DateTime OccurredOnUtc,
    DateTime? ProcessedOnUtc,
    string? Error,
    int RetryCount);
