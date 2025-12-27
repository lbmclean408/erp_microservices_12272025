
using Orders.Domain.Abstractions;

namespace Orders.Domain.Models;

public class OrderLine : Entity<OrderLineId>
{
    internal OrderLine(OrderId orderId, ProductId productId, int quantity, decimal price) 
    {
        Id = OrderLineId.Of(Guid.NewGuid());
        OrderId = orderId;
        ProductId = productId;
        Quantity = quantity;
        Price = price;
    }
    public OrderId OrderId { get; private set; } = default!;
    public ProductId ProductId { get; private set; } = default!;
    public int Quantity { get; private set; } = default!;
    public decimal Price { get; private set; } = default!;        
    }

