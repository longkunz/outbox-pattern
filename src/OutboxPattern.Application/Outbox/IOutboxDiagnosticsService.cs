namespace OutboxPattern.Application.Outbox;

public interface IOutboxDiagnosticsService
{
    Task<OutboxMessageDto> EnqueuePublishFailureAsync(CancellationToken cancellationToken);

    Task<IReadOnlyList<OutboxMessageDto>> ListAsync(CancellationToken cancellationToken);
}
