namespace EshopClaude.Basket.Api;

// The POST /basket/items body. There is no price or name: both come from Catalog, never from the caller.
public record AddItemRequest(int ProductId, int Quantity);
