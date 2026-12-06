using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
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

    [Fact]
    public async Task Update_quantity_replaces_quantity_and_updates_total()
    {
        await ResetBasketAsync();
        using var client = fixture.App.CreateHttpClient("basket-api");
        await AddLineAsync(client, productId: 1, quantity: 2);
        await AddLineAsync(client, productId: 3, quantity: 1);

        var response = await client.PutAsJsonAsync("/basket/items/1", new { quantity = 5 });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var updated = await response.Content.ReadFromJsonAsync<BasketResponse>();
        var stored = await client.GetFromJsonAsync<BasketResponse>("/basket");

        AssertTShirtAt5AndMug(updated);
        AssertTShirtAt5AndMug(stored);
    }

    [Fact]
    public async Task Update_quantity_for_product_not_in_basket_returns_404()
    {
        await ResetBasketAsync();
        using var client = fixture.App.CreateHttpClient("basket-api");
        await AddLineAsync(client, productId: 1, quantity: 2);

        var response = await client.PutAsJsonAsync("/basket/items/3", new { quantity = 2 });

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        await AssertOnlyTShirtWithQuantityAsync(client, 2);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task Update_quantity_below_one_returns_400(int quantity)
    {
        await ResetBasketAsync();
        using var client = fixture.App.CreateHttpClient("basket-api");
        await AddLineAsync(client, productId: 1, quantity: 2);

        var response = await client.PutAsJsonAsync("/basket/items/1", new { quantity });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        await AssertOnlyTShirtWithQuantityAsync(client, 2);
    }

    [Fact]
    public async Task Update_quantity_below_one_for_missing_line_returns_400()
    {
        await ResetBasketAsync();
        using var client = fixture.App.CreateHttpClient("basket-api");

        // Quantity is validated before the line is looked up, so this is a 400, not a 404.
        var response = await client.PutAsJsonAsync("/basket/items/1", new { quantity = 0 });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        await AssertBasketIsEmptyAsync(client);
    }

    [Fact]
    public async Task Remove_item_removes_the_line_and_recomputes_total()
    {
        await ResetBasketAsync();
        using var client = fixture.App.CreateHttpClient("basket-api");
        await AddLineAsync(client, productId: 1, quantity: 2);
        await AddLineAsync(client, productId: 3, quantity: 1);

        var response = await client.DeleteAsync("/basket/items/3");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var updated = await response.Content.ReadFromJsonAsync<BasketResponse>();
        var stored = await client.GetFromJsonAsync<BasketResponse>("/basket");

        AssertMergedTShirtLine(updated);
        AssertMergedTShirtLine(stored);
    }

    [Fact]
    public async Task Remove_item_for_product_not_in_basket_returns_404()
    {
        await ResetBasketAsync();
        using var client = fixture.App.CreateHttpClient("basket-api");
        await AddLineAsync(client, productId: 1, quantity: 2);

        var response = await client.DeleteAsync("/basket/items/3");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        await AssertOnlyTShirtWithQuantityAsync(client, 2);
    }

    [Fact]
    public async Task Remove_last_item_leaves_empty_basket()
    {
        await ResetBasketAsync();
        using var client = fixture.App.CreateHttpClient("basket-api");
        await AddLineAsync(client, productId: 1, quantity: 2);

        var response = await client.DeleteAsync("/basket/items/1");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var updated = await response.Content.ReadFromJsonAsync<BasketResponse>();

        Assert.NotNull(updated);
        Assert.Empty(updated.Items);
        Assert.Equal(0m, updated.Total);
        await AssertBasketIsEmptyAsync(client);
    }

    [Fact]
    public async Task Clear_basket_empties_a_non_empty_basket()
    {
        await ResetBasketAsync();
        using var client = fixture.App.CreateHttpClient("basket-api");
        await AddLineAsync(client, productId: 1, quantity: 2);
        await AddLineAsync(client, productId: 3, quantity: 1);

        var response = await client.DeleteAsync("/basket");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var cleared = await response.Content.ReadFromJsonAsync<BasketResponse>();

        Assert.NotNull(cleared);
        Assert.Empty(cleared.Items);
        Assert.Equal(0m, cleared.Total);
        await AssertBasketIsEmptyAsync(client);
    }

    [Fact]
    public async Task Clear_basket_on_empty_basket_returns_200()
    {
        await ResetBasketAsync();
        using var client = fixture.App.CreateHttpClient("basket-api");

        // Idempotent: clearing when there is no basket key is a no-op that still returns 200.
        var response = await client.DeleteAsync("/basket");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var cleared = await response.Content.ReadFromJsonAsync<BasketResponse>();

        Assert.NotNull(cleared);
        Assert.Empty(cleared.Items);
        Assert.Equal(0m, cleared.Total);
        await AssertBasketIsEmptyAsync(client);
    }

    [Fact]
    public async Task Checkout_creates_order_and_empties_basket()
    {
        await ResetBasketAsync();
        using var client = fixture.App.CreateHttpClient("basket-api");
        await AddLineAsync(client, productId: 1, quantity: 2);
        await AddLineAsync(client, productId: 3, quantity: 1);

        var response = await client.PostAsJsonAsync("/basket/checkout",
            CheckoutBody("Ada Lovelace", "ada@example.com", "1 Analytical Way, London"));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var checkout = await response.Content.ReadFromJsonAsync<CheckoutResponse>();

        Assert.NotNull(checkout);
        Assert.NotEqual(Guid.Empty, checkout.OrderId);

        using var orderingClient = fixture.App.CreateHttpClient("ordering-api");
        var order = await orderingClient.GetFromJsonAsync<OrderResponse>($"/orders/{checkout.OrderId}");

        Assert.NotNull(order);
        Assert.Equal(checkout.OrderId, order.Id);
        Assert.Equal("Submitted", order.Status);
        Assert.Equal("Ada Lovelace", order.CustomerName);
        Assert.Equal("ada@example.com", order.CustomerEmail);
        Assert.Equal("1 Analytical Way, London", order.ShippingAddress);
        Assert.Equal(2, order.Lines.Count);
        Assert.Equal(new OrderLineResponse(1, "Classic Cotton T-Shirt", 19.99m, 2), order.Lines[0]);
        Assert.Equal(new OrderLineResponse(3, "Ceramic Coffee Mug", 12.50m, 1), order.Lines[1]);
        Assert.Equal(52.48m, order.Total);

        await AssertBasketIsEmptyAsync(client);
    }

    [Fact]
    public async Task Checkout_on_empty_basket_returns_400()
    {
        await ResetBasketAsync();
        using var client = fixture.App.CreateHttpClient("basket-api");

        var response = await client.PostAsJsonAsync("/basket/checkout",
            CheckoutBody("Ada Lovelace", "ada@example.com", "1 Analytical Way, London"));

        await AssertValidationErrorAsync(response, "basket");
    }

    [Theory]
    [InlineData("name")]
    [InlineData("email")]
    [InlineData("address")]
    public async Task Checkout_with_missing_field_returns_400(string field)
    {
        await ResetBasketAsync();
        using var client = fixture.App.CreateHttpClient("basket-api");
        await AddLineAsync(client, productId: 1, quantity: 2);

        var response = await client.PostAsJsonAsync("/basket/checkout", CheckoutBody(
            field == "name" ? "" : "Ada Lovelace",
            field == "email" ? "" : "ada@example.com",
            field == "address" ? "" : "1 Analytical Way, London"));

        await AssertValidationErrorAsync(response, field);
        await AssertOnlyTShirtWithQuantityAsync(client, 2);
    }

    [Fact]
    public async Task Checkout_when_ordering_rejects_the_order_returns_500_and_keeps_basket()
    {
        await ResetBasketAsync();
        using var client = fixture.App.CreateHttpClient("basket-api");
        await AddLineAsync(client, productId: 1, quantity: 2);

        // Basket checks presence only; Ordering rejects a name over 100 characters with a 400, which
        // surfaces from Basket as a 500, and the basket is not deleted.
        var response = await client.PostAsJsonAsync("/basket/checkout",
            CheckoutBody(new string('a', 101), "ada@example.com", "1 Analytical Way, London"));

        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
        await AssertOnlyTShirtWithQuantityAsync(client, 2);
    }

    // All tests share one Redis and its single key, so every test starts by deleting the key through its
    // own connection. This stays a raw Redis delete (not a call to DELETE /basket) to keep the reset path
    // independent of the endpoint under test.
    private async Task ResetBasketAsync()
    {
        var connectionString = await fixture.App.GetConnectionStringAsync("cache");
        await using var redis = await ConnectionMultiplexer.ConnectAsync(connectionString!);
        await redis.GetDatabase().KeyDeleteAsync("basket:demo");
    }

    // Builds the basket through the real endpoint; there is no other way to add a line.
    private static async Task AddLineAsync(HttpClient client, int productId, int quantity)
    {
        var response = await client.PostAsJsonAsync("/basket/items", new { productId, quantity });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    private static async Task AssertOnlyTShirtWithQuantityAsync(HttpClient client, int quantity)
    {
        var basket = await client.GetFromJsonAsync<BasketResponse>("/basket");

        Assert.NotNull(basket);

        var line = Assert.Single(basket.Items);
        Assert.Equal(1, line.ProductId);
        Assert.Equal(quantity, line.Quantity);
    }

    private static void AssertTShirtAt5AndMug(BasketResponse? basket)
    {
        Assert.NotNull(basket);
        Assert.Equal(2, basket.Items.Count);

        var tShirt = basket.Items[0];
        Assert.Equal(1, tShirt.ProductId);
        Assert.Equal(19.99m, tShirt.UnitPrice);
        Assert.Equal(5, tShirt.Quantity);

        var mug = basket.Items[1];
        Assert.Equal(3, mug.ProductId);
        Assert.Equal(12.50m, mug.UnitPrice);
        Assert.Equal(1, mug.Quantity);

        Assert.Equal(112.45m, basket.Total);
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

    private static object CheckoutBody(string name, string email, string address) => new { name, email, address };

    private static async Task AssertValidationErrorAsync(HttpResponseMessage response, string key)
    {
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.True(json.RootElement.GetProperty("errors").TryGetProperty(key, out _), $"errors has a {key} key");
    }

    private sealed record BasketResponse(List<BasketItemResponse> Items, decimal Total);

    private sealed record BasketItemResponse(int ProductId, string Name, decimal UnitPrice, int Quantity);

    private sealed record CheckoutResponse(Guid OrderId);

    private sealed record OrderResponse(
        Guid Id,
        DateTime CreatedAt,
        string CustomerName,
        string CustomerEmail,
        string ShippingAddress,
        string Status,
        decimal Total,
        List<OrderLineResponse> Lines);

    private sealed record OrderLineResponse(int ProductId, string Name, decimal UnitPrice, int Quantity);
}
