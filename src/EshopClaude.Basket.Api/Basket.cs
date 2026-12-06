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

    // Set rule: replaces (does not add to) the quantity of the line for this product; its name, price and
    // position are kept. Returns null when the basket has no such line. The quantity is not validated here;
    // the endpoint does that. Returns a new basket, never mutates this one.
    public Basket? SetQuantity(int productId, int quantity)
    {
        var index = Items.FindIndex(i => i.ProductId == productId);
        if (index < 0)
        {
            return null;
        }

        var items = new List<BasketItem>(Items);
        items[index] = items[index] with { Quantity = quantity };

        return new Basket(items);
    }

    // Remove rule: drops the line for this product, keeping the other lines in order with their snapshots.
    // Returns null when the basket has no such line; removing the only line returns an empty basket, not null.
    // Returns a new basket, never mutates this one.
    public Basket? Remove(int productId)
    {
        var index = Items.FindIndex(i => i.ProductId == productId);
        if (index < 0)
        {
            return null;
        }

        var items = new List<BasketItem>(Items);
        items.RemoveAt(index);

        return new Basket(items);
    }
}
