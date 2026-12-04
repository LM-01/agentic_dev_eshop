namespace EshopClaude.Ordering.Api;

public class Order
{
    public Guid Id { get; set; }

    public DateTime CreatedAt { get; set; }

    public string CustomerName { get; set; } = string.Empty;

    public string CustomerEmail { get; set; } = string.Empty;

    public string ShippingAddress { get; set; } = string.Empty;

    public OrderStatus Status { get; set; }

    public List<OrderLine> Lines { get; set; } = [];

    // Computed from the lines, never stored and never taken from the caller.
    public decimal Total => Lines.Sum(l => l.UnitPrice * l.Quantity);
}
