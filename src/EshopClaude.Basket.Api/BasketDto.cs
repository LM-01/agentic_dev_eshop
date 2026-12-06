namespace EshopClaude.Basket.Api;

// The GET /basket response. Never stored; Total is computed from the items.
public record BasketDto(List<BasketItem> Items, decimal Total)
{
    public static BasketDto From(Basket basket) => new(
        basket.Items,
        basket.Items.Sum(i => i.UnitPrice * i.Quantity));
}
