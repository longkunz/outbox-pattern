# Outbox Pattern Demo

Demo .NET 10 showing a small Clean Architecture implementation of the outbox pattern with Aspire orchestration.

## Architecture

- `OutboxPattern.Domain`: order aggregate and domain events.
- `OutboxPattern.Application`: use case contracts and DTOs.
- `OutboxPattern.Infrastructure`: EF Core PostgreSQL persistence, domain event to integration event mapping, outbox table, and outbox processor.
- `OutboxPattern.Api`: minimal API for creating and reading orders.
- `OutboxPattern.Worker`: background service that polls unprocessed outbox messages and simulates publishing by logging the integration event.
- `OutboxPattern.AppHost`: Aspire host that starts PostgreSQL in a container and wires the API and worker to the `outboxdb` database.
- `OutboxPattern.ServiceDefaults`: shared health endpoint registration.

## Flow

1. `POST /orders` creates an order aggregate.
2. The aggregate raises `OrderCreatedDomainEvent`.
3. `OutboxDbContext.SaveChangesAsync` maps the domain event to `OrderCreatedIntegrationEvent`.
4. The order row and outbox row are committed in the same database transaction.
5. `OutboxPattern.Worker` reads pending outbox rows, logs the publish action, and marks them processed.

## Run

Requirements:

- .NET SDK 10
- Docker or Podman for Aspire container resources

Start the full demo:

```powershell
dotnet run --project .\src\OutboxPattern.AppHost\OutboxPattern.AppHost.csproj
```

Create an order through the API endpoint shown in the Aspire dashboard:

```powershell
$body = @{
  customerName = "Ada Lovelace"
  productName = "Outbox Demo"
  quantity = 2
  unitPrice = 49.5
} | ConvertTo-Json

Invoke-RestMethod -Method Post -Uri "https://localhost:<api-port>/orders" -ContentType "application/json" -Body $body
```

Then check the worker logs in the Aspire dashboard. You should see a `Published integration event` log entry and the outbox row marked as processed.

## Local Checks

```powershell
dotnet restore .\OutboxPattern.slnx --configfile .\NuGet.Config
dotnet build .\OutboxPattern.slnx --no-restore
```
