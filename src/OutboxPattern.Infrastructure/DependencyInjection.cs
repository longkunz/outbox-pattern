using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OutboxPattern.Application.Outbox;
using OutboxPattern.Application.Orders;
using OutboxPattern.Infrastructure.Orders;
using OutboxPattern.Infrastructure.Outbox;
using OutboxPattern.Infrastructure.Persistence;

namespace OutboxPattern.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("outboxdb")
            ?? throw new InvalidOperationException("Connection string 'outboxdb' was not found.");

        services.AddDbContext<OutboxDbContext>(options =>
            options.UseNpgsql(connectionString));

        services.AddScoped<IOrderService, OrderService>();
        services.AddScoped<IOutboxDiagnosticsService, OutboxDiagnosticsService>();
        services.AddScoped<OutboxProcessor>();

        return services;
    }
}
