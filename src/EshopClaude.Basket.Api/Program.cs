using EshopClaude.Basket.Api;

var builder = WebApplication.CreateBuilder(args);

// Add service defaults & Aspire client integrations.
builder.AddServiceDefaults();
builder.AddRedisClient("cache");
builder.Services.AddSingleton<BasketStore>();
builder.Services.AddHttpClient<CatalogClient>(c => c.BaseAddress = new Uri("https+http://catalog-api"));
builder.Services.AddHttpClient<OrderingClient>(c => c.BaseAddress = new Uri("https+http://ordering-api"));

var app = builder.Build();

app.MapGet("/", () => "Basket API is running.");

// The single shared basket (key basket:demo); an empty basket when nothing is stored.
app.MapGet("/basket", async (BasketStore store, CancellationToken ct) =>
    Results.Ok(BasketDto.From(await store.LoadAsync(ct))));

// Name and price are snapshotted from Catalog; the caller never supplies a price.
app.MapPost("/basket/items", async (AddItemRequest request, CatalogClient catalog, BasketStore store, CancellationToken ct) =>
{
    if (request.Quantity < 1)
    {
        return Results.ValidationProblem(new Dictionary<string, string[]>
        {
            ["quantity"] = ["Quantity must be at least 1."]
        });
    }

    var product = await catalog.GetProductAsync(request.ProductId, ct);
    if (product is null)
    {
        return Results.NotFound();
    }

    var basket = await store.LoadAsync(ct);
    var updated = basket.Add(new BasketItem(product.Id, product.Name, product.Price, request.Quantity));
    await store.SaveAsync(updated, ct);

    return Results.Ok(BasketDto.From(updated));
});

// Sets (replaces) the quantity of an existing line. No Catalog call: the name and price snapshot stays.
// Quantity is validated first, so quantity 0 on a missing line is a 400, not a 404.
app.MapPut("/basket/items/{productId:int}", async (int productId, UpdateQuantityRequest request, BasketStore store, CancellationToken ct) =>
{
    if (request.Quantity < 1)
    {
        return Results.ValidationProblem(new Dictionary<string, string[]>
        {
            ["quantity"] = ["Quantity must be at least 1."]
        });
    }

    var basket = await store.LoadAsync(ct);
    var updated = basket.SetQuantity(productId, request.Quantity);
    if (updated is null)
    {
        return Results.NotFound();
    }

    await store.SaveAsync(updated, ct);

    return Results.Ok(BasketDto.From(updated));
});

// Removes an existing line. No Catalog call and no request body: the id comes from the route, and the
// other lines keep their snapshot. A missing line is a 404; removing the last line saves an empty basket.
app.MapDelete("/basket/items/{productId:int}", async (int productId, BasketStore store, CancellationToken ct) =>
{
    var basket = await store.LoadAsync(ct);
    var updated = basket.Remove(productId);
    if (updated is null)
    {
        return Results.NotFound();
    }

    await store.SaveAsync(updated, ct);

    return Results.Ok(BasketDto.From(updated));
});

// Clears the whole basket (deletes the basket:demo key). Idempotent: a missing key is a no-op, so this
// always returns 200 with an empty basket. No request body, no route parameter, no Catalog or Ordering call.
app.MapDelete("/basket", async (BasketStore store, CancellationToken ct) =>
{
    await store.DeleteAsync(ct);

    return Results.Ok(BasketDto.From(Basket.Empty));
});

// Turns the basket into an order in Ordering. Trusts the snapshot: no Catalog call. The basket is deleted
// only after Ordering has created the order; if Ordering fails, the exception gives a 500 and the basket stays.
app.MapPost("/basket/checkout", async (CheckoutRequest request, OrderingClient ordering, BasketStore store, CancellationToken ct) =>
{
    var errors = new Dictionary<string, string[]>();
    if (string.IsNullOrWhiteSpace(request.Name))
    {
        errors["name"] = ["Name is required."];
    }
    if (string.IsNullOrWhiteSpace(request.Email))
    {
        errors["email"] = ["Email is required."];
    }
    if (string.IsNullOrWhiteSpace(request.Address))
    {
        errors["address"] = ["Address is required."];
    }
    if (errors.Count > 0)
    {
        return Results.ValidationProblem(errors);
    }

    var basket = await store.LoadAsync(ct);
    if (basket.Items.Count == 0)
    {
        return Results.ValidationProblem(new Dictionary<string, string[]>
        {
            ["basket"] = ["The basket is empty."]
        });
    }

    var order = new OrderRequest(
        request.Name!,
        request.Email!,
        request.Address!,
        basket.Items.Select(i => new OrderLineRequest(i.ProductId, i.Name, i.UnitPrice, i.Quantity)).ToList());

    var orderId = await ordering.CreateOrderAsync(order, ct);

    await store.DeleteAsync(ct);

    return Results.Ok(new CheckoutResponse(orderId));
});

app.MapDefaultEndpoints();

app.Run();
