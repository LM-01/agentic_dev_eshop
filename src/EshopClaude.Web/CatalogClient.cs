namespace EshopClaude.Web;

// Web's own copy of the Catalog product response.
public record CatalogProduct(int Id, string Name, string Description, decimal Price, string ImageUrl);

// Typed client for Catalog.Api, reached through Aspire service discovery.
public class CatalogClient(HttpClient http)
{
    // Any failure throws; nothing beyond the Aspire defaults handles it.
    public async Task<List<CatalogProduct>> GetProductsAsync(CancellationToken ct = default)
    {
        return await http.GetFromJsonAsync<List<CatalogProduct>>("products", ct) ?? [];
    }
}
