namespace EshopClaude.Ordering.Api;

public record OrderDto(
    Guid Id,
    DateTime CreatedAt,
    string CustomerName,
    string CustomerEmail,
    string ShippingAddress,
    string Status,
    decimal Total,
    List<OrderLineDto> Lines)
{
    public static OrderDto From(Order order) => new(
        order.Id,
        order.CreatedAt,
        order.CustomerName,
        order.CustomerEmail,
        order.ShippingAddress,
        order.Status.ToString(),
        order.Total,
        order.Lines
            .Select(l => new OrderLineDto(l.ProductId, l.ProductName, l.UnitPrice, l.Quantity))
            .ToList());
}

public record OrderLineDto(int ProductId, string Name, decimal UnitPrice, int Quantity);
