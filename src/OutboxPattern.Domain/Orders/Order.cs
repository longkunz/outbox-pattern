using OutboxPattern.Domain.Common;

namespace OutboxPattern.Domain.Orders;

public sealed class Order : Entity
{
    private Order()
    {
    }

    public Guid Id { get; private set; }
    public string CustomerName { get; private set; } = string.Empty;
    public string ProductName { get; private set; } = string.Empty;
    public int Quantity { get; private set; }
    public decimal UnitPrice { get; private set; }
    public OrderStatus Status { get; private set; }
    public DateTime CreatedOnUtc { get; private set; }

    public decimal TotalAmount => Quantity * UnitPrice;

    public static Order Create(string customerName, string productName, int quantity, decimal unitPrice)
    {
        if (string.IsNullOrWhiteSpace(customerName))
        {
            throw new ArgumentException("Customer name is required.", nameof(customerName));
        }

        if (string.IsNullOrWhiteSpace(productName))
        {
            throw new ArgumentException("Product name is required.", nameof(productName));
        }

        if (quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity must be greater than zero.");
        }

        if (unitPrice <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(unitPrice), "Unit price must be greater than zero.");
        }

        var now = DateTime.UtcNow;
        var order = new Order
        {
            Id = Guid.NewGuid(),
            CustomerName = customerName.Trim(),
            ProductName = productName.Trim(),
            Quantity = quantity,
            UnitPrice = unitPrice,
            Status = OrderStatus.Pending,
            CreatedOnUtc = now
        };

        order.AddDomainEvent(new OrderCreatedDomainEvent(
            order.Id,
            order.CustomerName,
            order.ProductName,
            order.Quantity,
            order.UnitPrice,
            order.TotalAmount,
            now));

        return order;
    }
}
