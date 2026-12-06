namespace EshopClaude.Basket.Api;

// The POST /basket/checkout body. Nullable so a missing field is reported as a 400 by the endpoint.
public record CheckoutRequest(string? Name, string? Email, string? Address);

// The POST /basket/checkout response: the id of the order created in Ordering.
public record CheckoutResponse(Guid OrderId);
