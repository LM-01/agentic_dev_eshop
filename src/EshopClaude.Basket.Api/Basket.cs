namespace EshopClaude.Basket.Api;

// The value stored in Redis under the key "basket:demo". Name and UnitPrice are snapshots taken at add time.
public record BasketItem(int ProductId, string Name, decimal UnitPrice, int Quantity);

public record Basket(List<BasketItem> Items)
{
    // A new instance each time: the list is mutable, so it must not be shared.
    public static Basket Empty => new([]);

    // Merge rule: a product already in the basket gets its quantity added to and keeps the name and
    // price snapshotted at its first add; a new product is appended. Returns a new basket, never mutates this one.
    public Basket Add(BasketItem item)
    {
        var items = new List<BasketItem>(Items);
        var index = items.FindIndex(i => i.ProductId == item.ProductId);

        if (index >= 0)
        {
            items[index] = items[index] with { Quantity = items[index].Quantity + item.Quantity };
        }
        else
        {
            items.Add(item);
        }

        return new Basket(items);
    }
}
