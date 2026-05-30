using OutboxPattern.Application.Outbox;
using OutboxPattern.Application.Orders;
using OutboxPattern.Infrastructure;
using OutboxPattern.Infrastructure.Persistence;
using OutboxPattern.ServiceDefaults;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddOpenApi();

var app = builder.Build();

await app.Services.InitializeDatabaseAsync();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
    app.MapGet("/swagger", () => Results.Redirect("/scalar")).ExcludeFromDescription();
    app.MapGet("/swagger/", () => Results.Redirect("/scalar")).ExcludeFromDescription();
}

app.UseHttpsRedirection();
app.MapDefaultEndpoints();

var orders = app.MapGroup("/orders").WithTags("Orders");
var outbox = app.MapGroup("/outbox").WithTags("Outbox");
var tests = app.MapGroup("/test").WithTags("Test");

orders.MapPost("/", async (
    CreateOrderRequest request,
    IOrderService orderService,
    CancellationToken cancellationToken) =>
{
    var order = await orderService.CreateAsync(
        new CreateOrderCommand(
            request.CustomerName,
            request.ProductName,
            request.Quantity,
            request.UnitPrice),
        cancellationToken);

    return Results.Created($"/orders/{order.Id}", order);
});

orders.MapGet("/", async (
    IOrderService orderService,
    CancellationToken cancellationToken) =>
{
    var orders = await orderService.ListAsync(cancellationToken);

    return Results.Ok(orders);
});

orders.MapGet("/{id:guid}", async (
    Guid id,
    IOrderService orderService,
    CancellationToken cancellationToken) =>
{
    var order = await orderService.GetAsync(id, cancellationToken);

    return order is null ? Results.NotFound() : Results.Ok(order);
});

outbox.MapGet("/", async (
    IOutboxDiagnosticsService diagnosticsService,
    CancellationToken cancellationToken) =>
{
    var messages = await diagnosticsService.ListAsync(cancellationToken);

    return Results.Ok(messages);
});

tests.MapPost("/outbox/publish-failed", async (
    IOutboxDiagnosticsService diagnosticsService,
    CancellationToken cancellationToken) =>
{
    var message = await diagnosticsService.EnqueuePublishFailureAsync(cancellationToken);

    return Results.Created($"/outbox/{message.Id}", message);
});

app.Run();

internal sealed record CreateOrderRequest(
    string CustomerName,
    string ProductName,
    int Quantity,
    decimal UnitPrice);
