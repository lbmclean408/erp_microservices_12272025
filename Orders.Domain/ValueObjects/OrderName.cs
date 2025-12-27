namespace Orders.Domain.ValueObjects;
public record OrderName
{
    private const int DefaultLength = 5;
    public string Value { get; }
    private OrderName(string value) => Value = value;
    public static OrderName Of(string value)
    {
        ArgumentNullException.ThrowIfNull(value);
        if (value.Length < DefaultLength)
        {
            throw new DomainException("");
        }
        return new OrderName(value);
    }
}
