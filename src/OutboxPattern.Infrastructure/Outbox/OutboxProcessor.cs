using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using OutboxPattern.Infrastructure.Persistence;

namespace OutboxPattern.Infrastructure.Outbox;

public sealed class OutboxProcessor(
    OutboxDbContext dbContext,
    ILogger<OutboxProcessor> logger)
{
    private const int BatchSize = 20;
    private const int MaxRetryCount = 3;

    public async Task<int> ProcessBatchAsync(CancellationToken cancellationToken)
    {
        var messages = await dbContext.OutboxMessages
            .Where(message => message.ProcessedOnUtc == null && message.RetryCount < MaxRetryCount)
            .OrderBy(message => message.OccurredOnUtc)
            .Take(BatchSize)
            .ToListAsync(cancellationToken);

        foreach (var message in messages)
        {
            await ProcessAsync(message, cancellationToken);
        }

        await dbContext.SaveChangesAsync(cancellationToken);

        return messages.Count;
    }

    private async Task ProcessAsync(OutboxMessage message, CancellationToken cancellationToken)
    {
        try
        {
            await Task.Yield();
            cancellationToken.ThrowIfCancellationRequested();

            if (message.Type == OutboxMessageTypes.ForcedPublishFailure)
            {
                throw new InvalidOperationException("Forced publish failure for outbox diagnostics.");
            }

            logger.LogInformation(
                "Published integration event {EventType} with outbox id {OutboxMessageId}: {Content}",
                message.Type,
                message.Id,
                message.Content);

            message.MarkProcessed(DateTime.UtcNow);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            message.MarkFailed(exception.Message);

            logger.LogError(
                exception,
                "Failed to publish outbox message {OutboxMessageId}",
                message.Id);
        }
    }
}
