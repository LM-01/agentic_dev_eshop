using System.Net.Http.Json;

namespace EshopClaude.Tests;

[Collection(AppHostCollection.Name)]
public sealed class CatalogApiTests(AppHostFixture fixture)
{
    [Fact]
    public async Task Get_products_returns_the_8_seeded_products()
    {
        using var client = fixture.App.CreateHttpClient("catalog-api");

        var products = await client.GetFromJsonAsync<List<ProductResponse>>("/products");

        Assert.NotNull(products);
        Assert.Equal(8, products.Count);
        Assert.All(products, p =>
        {
            Assert.False(string.IsNullOrWhiteSpace(p.Name));
            Assert.True(p.Price > 0, $"Product {p.Id} has price {p.Price}.");
        });
    }

    private sealed record ProductResponse(int Id, string Name, string Description, decimal Price, string ImageUrl);
}
