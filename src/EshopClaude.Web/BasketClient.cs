namespace EshopClaude.Web;

// Web's own copy of the Basket add-item request. It carries no price or name.
public record AddItemRequest(int ProductId, int Quantity);

// Typed client for Basket.Api, reached through Aspire service discovery.
public class BasketClient(HttpClient http)
{
    // Any failure throws; nothing beyond the Aspire defaults handles it.
    public async Task AddItemAsync(int productId, int quantity, CancellationToken ct = default)
    {
        var response = await http.PostAsJsonAsync("basket/items", new AddItemRequest(productId, quantity), ct);
        response.EnsureSuccessStatusCode();
    }
}
