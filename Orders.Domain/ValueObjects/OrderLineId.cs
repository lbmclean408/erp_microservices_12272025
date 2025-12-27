namespace Orders.Domain.ValueObjects;
public record OrderLineId
{
    public Guid Value { get; }
    private OrderLineId(Guid value) => Value = value;
    public static OrderLineId Of(Guid value)
    {
        ArgumentNullException.ThrowIfNull(value);
        if (value == Guid.Empty)
        {
            throw new DomainException("");
        }
        return new OrderLineId(value);
    }
}
