using EshopClaude.Basket.Api;
// A bare "Basket" would resolve to the EshopClaude.Basket namespace from here.
using BasketModel = EshopClaude.Basket.Api.Basket;

namespace EshopClaude.Tests;

public sealed class BasketTests
{
    [Fact]
    public void Add_same_product_adds_quantity_and_keeps_snapshot()
    {
        var basket = BasketModel.Empty
            .Add(new BasketItem(1, "Classic Cotton T-Shirt", 19.99m, 2))
            .Add(new BasketItem(1, "Classic Cotton T-Shirt (renamed)", 25.00m, 3));

        var line = Assert.Single(basket.Items);
        Assert.Equal(5, line.Quantity);
        Assert.Equal(19.99m, line.UnitPrice);
        Assert.Equal("Classic Cotton T-Shirt", line.Name);
    }

    [Fact]
    public void Add_new_product_appends_a_line()
    {
        var basket = BasketModel.Empty
            .Add(new BasketItem(1, "Classic Cotton T-Shirt", 19.99m, 1))
            .Add(new BasketItem(2, "Canvas Tote Bag", 5.00m, 1));

        Assert.Equal([1, 2], basket.Items.Select(i => i.ProductId));
    }

    [Fact]
    public void SetQuantity_replaces_quantity_on_matching_line_only()
    {
        var basket = new BasketModel(
        [
            new BasketItem(1, "Classic Cotton T-Shirt", 19.99m, 2),
            new BasketItem(3, "Ceramic Coffee Mug", 12.50m, 1)
        ]);

        var updated = basket.SetQuantity(1, 5);

        Assert.NotNull(updated);
        Assert.Equal(2, updated.Items.Count);
        Assert.Equal(new BasketItem(1, "Classic Cotton T-Shirt", 19.99m, 5), updated.Items[0]);
        Assert.Equal(new BasketItem(3, "Ceramic Coffee Mug", 12.50m, 1), updated.Items[1]);
        // The original basket is not mutated.
        Assert.Equal(2, basket.Items[0].Quantity);
    }

    [Fact]
    public void SetQuantity_for_missing_line_returns_null()
    {
        var basket = BasketModel.Empty.Add(new BasketItem(1, "Classic Cotton T-Shirt", 19.99m, 2));

        Assert.Null(basket.SetQuantity(3, 5));
        Assert.Null(BasketModel.Empty.SetQuantity(1, 5));
    }

    [Fact]
    public void Remove_removes_matching_line_and_keeps_others()
    {
        var basket = new BasketModel(
        [
            new BasketItem(1, "Classic Cotton T-Shirt", 19.99m, 2),
            new BasketItem(3, "Ceramic Coffee Mug", 12.50m, 1)
        ]);

        var updated = basket.Remove(3);

        Assert.NotNull(updated);
        Assert.Equal(new BasketItem(1, "Classic Cotton T-Shirt", 19.99m, 2), Assert.Single(updated.Items));
        // The original basket is not mutated.
        Assert.Equal(2, basket.Items.Count);
    }

    [Fact]
    public void Remove_for_missing_line_returns_null()
    {
        var basket = BasketModel.Empty.Add(new BasketItem(1, "Classic Cotton T-Shirt", 19.99m, 2));

        Assert.Null(basket.Remove(2));
        Assert.Null(BasketModel.Empty.Remove(1));
    }
}
