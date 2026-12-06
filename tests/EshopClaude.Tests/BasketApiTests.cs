using System.Net;
using System.Net.Http.Json;
using StackExchange.Redis;

namespace EshopClaude.Tests;

[Collection(AppHostCollection.Name)]
public sealed class BasketApiTests(AppHostFixture fixture)
{
    [Fact]
    public async Task Get_basket_on_fresh_run_returns_empty_basket()
    {
        await ResetBasketAsync();
        using var client = fixture.App.CreateHttpClient("basket-api");

        var response = await client.GetAsync("/basket");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var basket = await response.Content.ReadFromJsonAsync<BasketResponse>();

        Assert.NotNull(basket);
        Assert.Empty(basket.Items);
        Assert.Equal(0m, basket.Total);
    }

    [Fact]
    public async Task Add_item_twice_merges_into_one_line_with_catalog_price()
    {
        await ResetBasketAsync();
        using var client = fixture.App.CreateHttpClient("basket-api");

        var first = await client.PostAsJsonAsync("/basket/items", new { productId = 1, quantity = 1 });
        var second = await client.PostAsJsonAsync("/basket/items", new { productId = 1, quantity = 1 });

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(HttpStatusCode.OK, second.StatusCode);

        var added = await second.Content.ReadFromJsonAsync<BasketResponse>();
        var stored = await client.GetFromJsonAsync<BasketResponse>("/basket");

        AssertMergedTShirtLine(added);
        AssertMergedTShirtLine(stored);
    }

    [Fact]
    public async Task Add_item_ignores_a_price_sent_by_the_caller()
    {
        await ResetBasketAsync();
        using var client = fixture.App.CreateHttpClient("basket-api");

        var response = await client.PostAsJsonAsync(
            "/basket/items", new { productId = 1, quantity = 1, unitPrice = 0.01m });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var basket = await response.Content.ReadFromJsonAsync<BasketResponse>();

        Assert.NotNull(basket);
        Assert.Equal(19.99m, Assert.Single(basket.Items).UnitPrice);
    }

    [Fact]
    public async Task Add_unknown_product_returns_404()
    {
        await ResetBasketAsync();
        using var client = fixture.App.CreateHttpClient("basket-api");

        var response = await client.PostAsJsonAsync("/basket/items", new { productId = 9999, quantity = 1 });

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        await AssertBasketIsEmptyAsync(client);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task Add_item_with_quantity_below_one_returns_400(int quantity)
    {
        await ResetBasketAsync();
        using var client = fixture.App.CreateHttpClient("basket-api");

        var response = await client.PostAsJsonAsync("/basket/items", new { productId = 1, quantity });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        await AssertBasketIsEmptyAsync(client);
    }

    // All tests share one Redis and its single key, and there is no DELETE /basket yet (basket-api/05),
    // so every test starts by deleting the key through its own connection.
    private async Task ResetBasketAsync()
    {
        var connectionString = await fixture.App.GetConnectionStringAsync("cache");
        await using var redis = await ConnectionMultiplexer.ConnectAsync(connectionString!);
        await redis.GetDatabase().KeyDeleteAsync("basket:demo");
    }

    private static async Task AssertBasketIsEmptyAsync(HttpClient client)
    {
        var basket = await client.GetFromJsonAsync<BasketResponse>("/basket");

        Assert.NotNull(basket);
        Assert.Empty(basket.Items);
    }

    private static void AssertMergedTShirtLine(BasketResponse? basket)
    {
        Assert.NotNull(basket);

        var line = Assert.Single(basket.Items);
        Assert.Equal(1, line.ProductId);
        Assert.Equal("Classic Cotton T-Shirt", line.Name);
        Assert.Equal(19.99m, line.UnitPrice);
        Assert.Equal(2, line.Quantity);
        Assert.Equal(39.98m, basket.Total);
    }

    private sealed record BasketResponse(List<BasketItemResponse> Items, decimal Total);

    private sealed record BasketItemResponse(int ProductId, string Name, decimal UnitPrice, int Quantity);
}
