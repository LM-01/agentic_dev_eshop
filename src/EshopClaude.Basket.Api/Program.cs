using EshopClaude.Basket.Api;

var builder = WebApplication.CreateBuilder(args);

// Add service defaults & Aspire client integrations.
builder.AddServiceDefaults();
builder.AddRedisClient("cache");
builder.Services.AddSingleton<BasketStore>();

var app = builder.Build();

app.MapGet("/", () => "Basket API is running.");

// The single shared basket (key basket:demo); an empty basket when nothing is stored.
app.MapGet("/basket", async (BasketStore store, CancellationToken ct) =>
    Results.Ok(BasketDto.From(await store.LoadAsync(ct))));

app.MapDefaultEndpoints();

app.Run();
