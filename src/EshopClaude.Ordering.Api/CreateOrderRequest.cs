namespace EshopClaude.Ordering.Api;

// Properties are nullable so a missing field can be reported as a 400 instead of failing deserialization.
public record CreateOrderRequest(
    string? CustomerName,
    string? CustomerEmail,
    string? ShippingAddress,
    List<CreateOrderLineRequest>? Lines);

public record CreateOrderLineRequest(int ProductId, string? Name, decimal UnitPrice, int Quantity);
