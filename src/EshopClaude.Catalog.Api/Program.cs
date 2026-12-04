using EshopClaude.Catalog.Api;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add service defaults & Aspire client integrations.
builder.AddServiceDefaults();
builder.AddNpgsqlDbContext<CatalogDbContext>("catalogdb");

var app = builder.Build();

// No migrations: create the schema and seed the products on startup, before the app serves requests.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<CatalogDbContext>();
    db.Database.EnsureCreated();
    CatalogSeed.Seed(db);
}

app.MapGet("/", () => "Catalog API is running.");

app.MapGet("/products", async (CatalogDbContext db, CancellationToken ct) =>
    await db.Products
        .AsNoTracking()
        .OrderBy(p => p.Id)
        .Select(p => new ProductDto(p.Id, p.Name, p.Description, p.Price, p.ImageUrl))
        .ToListAsync(ct));

app.MapGet("/products/{id:int}", async (int id, CatalogDbContext db, CancellationToken ct) =>
    await db.Products
        .AsNoTracking()
        .Where(p => p.Id == id)
        .Select(p => new ProductDto(p.Id, p.Name, p.Description, p.Price, p.ImageUrl))
        .FirstOrDefaultAsync(ct) is { } product
        ? Results.Ok(product)
        : Results.NotFound());

app.MapDefaultEndpoints();

app.Run();
