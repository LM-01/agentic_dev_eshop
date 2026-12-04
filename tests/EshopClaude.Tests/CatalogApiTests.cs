using System.Net;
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

    [Fact]
    public async Task Get_product_by_id_returns_product_1()
    {
        using var client = fixture.App.CreateHttpClient("catalog-api");

        var product = await client.GetFromJsonAsync<ProductResponse>("/products/1");

        Assert.NotNull(product);
        Assert.Equal(1, product.Id);
        Assert.Equal("Classic Cotton T-Shirt", product.Name);
        Assert.Equal(19.99m, product.Price);
    }

    [Fact]
    public async Task Get_product_by_unknown_id_returns_404()
    {
        using var client = fixture.App.CreateHttpClient("catalog-api");

        var response = await client.GetAsync("/products/9999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    private sealed record ProductResponse(int Id, string Name, string Description, decimal Price, string ImageUrl);
}
