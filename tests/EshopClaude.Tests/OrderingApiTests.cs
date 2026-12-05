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

    [Fact]
    public async Task Get_order_returns_the_created_order()
    {
        using var client = fixture.App.CreateHttpClient("ordering-api");
        var order = ValidOrderFields();
        order["total"] = 1; // must be ignored: the stored total is computed from the lines
        order["lines"] = new object[]
        {
            new { productId = 1, name = "Classic Cotton T-Shirt", unitPrice = 19.99m, quantity = 2 },
            new { productId = 3, name = "Ceramic Coffee Mug", unitPrice = 12.50m, quantity = 1 },
        };

        var created = await client.PostAsJsonAsync("/orders", order);
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        var createdBody = await created.Content.ReadFromJsonAsync<CreateOrderResponse>();
        Assert.NotNull(createdBody);

        var response = await client.GetAsync(created.Headers.Location);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<OrderResponse>();
        Assert.NotNull(body);
        Assert.Equal(createdBody.Id, body.Id);
        Assert.Equal("Ada Lovelace", body.CustomerName);
        Assert.Equal("ada@example.com", body.CustomerEmail);
        Assert.Equal("1 Analytical Way, London", body.ShippingAddress);
        Assert.Equal("Submitted", body.Status);
        Assert.InRange(body.CreatedAt, DateTime.UtcNow.AddMinutes(-5), DateTime.UtcNow.AddMinutes(5));
        Assert.Equal(2, body.Lines.Count);
        Assert.Equal(new OrderLineResponse(1, "Classic Cotton T-Shirt", 19.99m, 2), body.Lines[0]);
        Assert.Equal(new OrderLineResponse(3, "Ceramic Coffee Mug", 12.50m, 1), body.Lines[1]);
        Assert.Equal(body.Lines.Sum(l => l.UnitPrice * l.Quantity), body.Total);
        Assert.Equal(52.48m, body.Total);
    }

    [Fact]
    public async Task Get_order_with_unknown_id_returns_404()
    {
        using var client = fixture.App.CreateHttpClient("ordering-api");

        var response = await client.GetAsync($"/orders/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Get_order_with_non_guid_id_returns_404()
    {
        using var client = fixture.App.CreateHttpClient("ordering-api");

        var response = await client.GetAsync("/orders/not-a-guid");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task List_orders_includes_created_orders_newest_first()
    {
        using var client = fixture.App.CreateHttpClient("ordering-api");
        var lines = new object[]
        {
            new { productId = 1, name = "Classic Cotton T-Shirt", unitPrice = 19.99m, quantity = 2 },
            new { productId = 3, name = "Ceramic Coffee Mug", unitPrice = 12.50m, quantity = 1 },
        };

        var orderA = ValidOrderFields();
        orderA["customerName"] = "List Test A";
        orderA["lines"] = lines;
        var idA = await CreateOrderAsync(client, orderA);

        await Task.Delay(50); // make sure the two CreatedAt values differ

        var orderB = ValidOrderFields();
        orderB["customerName"] = "List Test B";
        var idB = await CreateOrderAsync(client, orderB);

        var response = await client.GetAsync("/orders");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var list = await response.Content.ReadFromJsonAsync<List<OrderResponse>>();
        Assert.NotNull(list);
        var indexA = list.FindIndex(o => o.Id == idA);
        var indexB = list.FindIndex(o => o.Id == idB);
        Assert.True(indexA >= 0, "order A is in the list");
        Assert.True(indexB >= 0, "order B is in the list");
        Assert.True(indexB < indexA, "the newer order B comes before the older order A");
        for (var i = 1; i < list.Count; i++)
        {
            Assert.True(list[i - 1].CreatedAt >= list[i].CreatedAt, "createdAt is non-increasing");
        }

        var a = list[indexA];
        Assert.Equal("Submitted", a.Status);
        Assert.Equal(52.48m, a.Total);
        Assert.Equal(2, a.Lines.Count);
        Assert.Equal(new OrderLineResponse(1, "Classic Cotton T-Shirt", 19.99m, 2), a.Lines[0]);
        Assert.Equal(new OrderLineResponse(3, "Ceramic Coffee Mug", 12.50m, 1), a.Lines[1]);
    }

    [Fact]
    public async Task List_orders_item_matches_get_order_by_id()
    {
        using var client = fixture.App.CreateHttpClient("ordering-api");
        var id = await CreateOrderAsync(client, ValidOrderFields());

        var list = await client.GetFromJsonAsync<List<OrderResponse>>("/orders");
        var single = await client.GetFromJsonAsync<OrderResponse>($"/orders/{id}");

        Assert.NotNull(list);
        Assert.NotNull(single);
        var item = Assert.Single(list, o => o.Id == id);
        Assert.Equal(single.CustomerName, item.CustomerName);
        Assert.Equal(single.CustomerEmail, item.CustomerEmail);
        Assert.Equal(single.ShippingAddress, item.ShippingAddress);
        Assert.Equal(single.CreatedAt, item.CreatedAt);
        Assert.Equal(single.Status, item.Status);
        Assert.Equal(single.Total, item.Total);
        Assert.Equal(single.Lines, item.Lines); // OrderLineResponse is a record, compared per element
    }

    private static async Task<Guid> CreateOrderAsync(HttpClient client, Dictionary<string, object> order)
    {
        var created = await client.PostAsJsonAsync("/orders", order);
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        var body = await created.Content.ReadFromJsonAsync<CreateOrderResponse>();
        Assert.NotNull(body);
        return body.Id;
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
