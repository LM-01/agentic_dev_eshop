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
}
