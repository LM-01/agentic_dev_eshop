using EshopClaude.Basket.Api;
// A bare "Basket" would resolve to the EshopClaude.Basket namespace from here.
using BasketModel = EshopClaude.Basket.Api.Basket;

namespace EshopClaude.Tests;

public sealed class BasketDtoTests
{
    [Fact]
    public void Total_is_sum_of_unit_price_times_quantity()
    {
        var basket = new BasketModel(
        [
            new BasketItem(1, "Classic Cotton T-Shirt", 19.99m, 2),
            new BasketItem(2, "Canvas Tote Bag", 5.00m, 3)
        ]);

        var dto = BasketDto.From(basket);

        Assert.Equal(54.98m, dto.Total);
        Assert.Equal(2, dto.Items.Count);
    }

    [Fact]
    public void Total_of_an_empty_basket_is_zero()
    {
        var dto = BasketDto.From(BasketModel.Empty);

        Assert.Empty(dto.Items);
        Assert.Equal(0m, dto.Total);
    }
}
