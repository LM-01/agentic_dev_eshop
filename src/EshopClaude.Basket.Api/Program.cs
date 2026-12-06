using EshopClaude.Basket.Api;

var builder = WebApplication.CreateBuilder(args);

// Add service defaults & Aspire client integrations.
builder.AddServiceDefaults();
builder.AddRedisClient("cache");
builder.Services.AddSingleton<BasketStore>();
builder.Services.AddHttpClient<CatalogClient>(c => c.BaseAddress = new Uri("https+http://catalog-api"));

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

app.MapDefaultEndpoints();

app.Run();
