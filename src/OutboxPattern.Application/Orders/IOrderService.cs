namespace OutboxPattern.Application.Orders;

public interface IOrderService
{
    Task<OrderDto> CreateAsync(CreateOrderCommand command, CancellationToken cancellationToken);

    Task<OrderDto?> GetAsync(Guid id, CancellationToken cancellationToken);

    Task<IReadOnlyList<OrderDto>> ListAsync(CancellationToken cancellationToken);
}
