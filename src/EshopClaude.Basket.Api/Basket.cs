namespace EshopClaude.Basket.Api;

// The value stored in Redis under the key "basket:demo". Name and UnitPrice are snapshots taken at add time.
public record BasketItem(int ProductId, string Name, decimal UnitPrice, int Quantity);

public record Basket(List<BasketItem> Items)
{
    // A new instance each time: the list is mutable, so it must not be shared.
    public static Basket Empty => new([]);
}
