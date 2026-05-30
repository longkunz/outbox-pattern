using Microsoft.EntityFrameworkCore;
using OutboxPattern.Application.Outbox;
using OutboxPattern.Infrastructure.Persistence;

namespace OutboxPattern.Infrastructure.Outbox;

internal sealed class OutboxDiagnosticsService(OutboxDbContext dbContext) : IOutboxDiagnosticsService
{
    public async Task<OutboxMessageDto> EnqueuePublishFailureAsync(CancellationToken cancellationToken)
    {
        var message = OutboxMessage.Create(
            OutboxMessageTypes.ForcedPublishFailure,
            """
            {"reason":"Intentional test message for publish failure handling."}
            """,
            DateTime.UtcNow);

        dbContext.OutboxMessages.Add(message);
        await dbContext.SaveChangesAsync(cancellationToken);

        return Map(message);
    }

    public async Task<IReadOnlyList<OutboxMessageDto>> ListAsync(CancellationToken cancellationToken)
    {
        return await dbContext.OutboxMessages
            .AsNoTracking()
            .OrderByDescending(message => message.OccurredOnUtc)
            .Select(message => Map(message))
            .ToListAsync(cancellationToken);
    }

    private static OutboxMessageDto Map(OutboxMessage message)
    {
        return new OutboxMessageDto(
            message.Id,
            message.Type,
            message.OccurredOnUtc,
            message.ProcessedOnUtc,
            message.Error,
            message.RetryCount);
    }
}
