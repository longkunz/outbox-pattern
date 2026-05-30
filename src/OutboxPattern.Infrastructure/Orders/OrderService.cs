using Microsoft.EntityFrameworkCore;
using OutboxPattern.Application.Orders;
using OutboxPattern.Domain.Orders;
using OutboxPattern.Infrastructure.Persistence;

namespace OutboxPattern.Infrastructure.Orders;

internal sealed class OrderService(OutboxDbContext dbContext) : IOrderService
{
    public async Task<OrderDto> CreateAsync(CreateOrderCommand command, CancellationToken cancellationToken)
    {
        var order = Order.Create(
            command.CustomerName,
            command.ProductName,
            command.Quantity,
            command.UnitPrice);

        dbContext.Orders.Add(order);
        await dbContext.SaveChangesAsync(cancellationToken);

        return Map(order);
    }

    public async Task<OrderDto?> GetAsync(Guid id, CancellationToken cancellationToken)
    {
        return await dbContext.Orders
            .AsNoTracking()
            .Where(order => order.Id == id)
            .Select(order => Map(order))
            .SingleOrDefaultAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<OrderDto>> ListAsync(CancellationToken cancellationToken)
    {
        return await dbContext.Orders
            .AsNoTracking()
            .OrderByDescending(order => order.CreatedOnUtc)
            .Select(order => Map(order))
            .ToListAsync(cancellationToken);
    }

    private static OrderDto Map(Order order)
    {
        return new OrderDto(
            order.Id,
            order.CustomerName,
            order.ProductName,
            order.Quantity,
            order.UnitPrice,
            order.TotalAmount,
            order.Status,
            order.CreatedOnUtc);
    }
}
