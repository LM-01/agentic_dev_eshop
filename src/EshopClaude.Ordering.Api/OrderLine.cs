namespace EshopClaude.Ordering.Api;

// Immutable snapshot of a product at order time. ProductId has no FK to Catalog.
public class OrderLine
{
    public int Id { get; set; }

    public Guid OrderId { get; set; }

    public int ProductId { get; set; }

    public string ProductName { get; set; } = string.Empty;

    public decimal UnitPrice { get; set; }

    public int Quantity { get; set; }
}
