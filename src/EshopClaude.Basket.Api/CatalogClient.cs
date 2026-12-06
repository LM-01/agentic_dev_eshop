using System.Net;

namespace EshopClaude.Basket.Api;

// Basket's own copy of the Catalog product response; the other Catalog fields are ignored.
public record CatalogProduct(int Id, string Name, decimal Price);

// Typed client for Catalog.Api, reached through Aspire service discovery.
public class CatalogClient(HttpClient http)
{
    // Returns null when Catalog has no such product; any other failure throws.
    public async Task<CatalogProduct?> GetProductAsync(int id, CancellationToken ct = default)
    {
        using var response = await http.GetAsync($"products/{id}", ct);

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<CatalogProduct>(ct);
    }
}
