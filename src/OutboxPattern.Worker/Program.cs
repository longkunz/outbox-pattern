using OutboxPattern.Infrastructure;
using OutboxPattern.Infrastructure.Persistence;
using OutboxPattern.ServiceDefaults;
using OutboxPattern.Worker;

var builder = Host.CreateApplicationBuilder(args);

builder.AddServiceDefaults();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddHostedService<Worker>();

var host = builder.Build();

await host.Services.InitializeDatabaseAsync();
await host.RunAsync();
