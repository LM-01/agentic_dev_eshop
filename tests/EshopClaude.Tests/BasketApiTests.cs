using System.Net;
using System.Net.Http.Json;

namespace EshopClaude.Tests;

[Collection(AppHostCollection.Name)]
public sealed class BasketApiTests(AppHostFixture fixture)
{
    [Fact]
    public async Task Get_basket_on_fresh_run_returns_empty_basket()
    {
        using var client = fixture.App.CreateHttpClient("basket-api");

        var response = await client.GetAsync("/basket");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var basket = await response.Content.ReadFromJsonAsync<BasketResponse>();

        Assert.NotNull(basket);
        Assert.Empty(basket.Items);
        Assert.Equal(0m, basket.Total);
    }

    private sealed record BasketResponse(List<BasketItemResponse> Items, decimal Total);

    private sealed record BasketItemResponse(int ProductId, string Name, decimal UnitPrice, int Quantity);
}
