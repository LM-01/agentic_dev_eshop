namespace EshopClaude.Basket.Api;

// The PUT /basket/items/{productId} body. The product id comes from the route; there is no price field.
public record UpdateQuantityRequest(int Quantity);
