using System.Net;
using System.Net.Http.Json;

namespace EshopClaude.Tests;

[Collection(AppHostCollection.Name)]
public sealed class OrderingApiTests(AppHostFixture fixture)
{
    [Fact]
    public async Task Create_order_returns_201_with_id_and_location()
    {
        using var client = fixture.App.CreateHttpClient("ordering-api");

        var response = await client.PostAsJsonAsync("/orders", ValidOrderFields());

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<CreateOrderResponse>();
        Assert.NotNull(body);
        Assert.NotEqual(Guid.Empty, body.Id);
        Assert.Equal($"/orders/{body.Id}", response.Headers.Location?.OriginalString);
    }

    [Fact]
    public async Task Create_order_ignores_a_total_sent_by_the_caller()
    {
        using var client = fixture.App.CreateHttpClient("ordering-api");

        // The stored total is computed from the lines; ordering-api/03's round-trip test verifies its value.
        var order = ValidOrderFields();
        order["total"] = 1;

        var response = await client.PostAsJsonAsync("/orders", order);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Theory]
    [InlineData("customerName")]
    [InlineData("customerEmail")]
    [InlineData("shippingAddress")]
    public async Task Create_order_with_missing_customer_field_returns_400(string field)
    {
        using var client = fixture.App.CreateHttpClient("ordering-api");
        var order = ValidOrderFields();
        order[field] = " ";

        var response = await client.PostAsJsonAsync("/orders", order);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Create_order_without_lines_returns_400(bool emptyList)
    {
        using var client = fixture.App.CreateHttpClient("ordering-api");
        var order = ValidOrderFields();
        if (emptyList)
        {
            order["lines"] = Array.Empty<object>();
        }
        else
        {
            order.Remove("lines");
        }

        var response = await client.PostAsJsonAsync("/orders", order);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Create_order_with_zero_quantity_returns_400()
    {
        using var client = fixture.App.CreateHttpClient("ordering-api");
        var order = ValidOrderFields();
        order["lines"] = new[] { Line(quantity: 0) };

        var response = await client.PostAsJsonAsync("/orders", order);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Create_order_with_too_long_customer_name_returns_400()
    {
        using var client = fixture.App.CreateHttpClient("ordering-api");
        var order = ValidOrderFields();
        order["customerName"] = new string('x', 101);

        var response = await client.PostAsJsonAsync("/orders", order);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    private static object Line(int quantity = 1) =>
        new { productId = 1, name = "Classic Cotton T-Shirt", unitPrice = 19.99m, quantity };

    private static Dictionary<string, object> ValidOrderFields() => new()
    {
        ["customerName"] = "Ada Lovelace",
        ["customerEmail"] = "ada@example.com",
        ["shippingAddress"] = "1 Analytical Way, London",
        ["lines"] = new[] { Line(quantity: 2) },
    };

    private sealed record CreateOrderResponse(Guid Id);
}
