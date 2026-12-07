namespace EshopClaude.Web;

// Web's own copy of the Basket add-item request. It carries no price or name.
public record AddItemRequest(int ProductId, int Quantity);

// Web's own copy of the GET /basket response. Name and unit price are Basket's snapshot.
public record BasketLine(int ProductId, string Name, decimal UnitPrice, int Quantity);

public record BasketResponse(List<BasketLine> Items, decimal Total);

// Typed client for Basket.Api, reached through Aspire service discovery.
public class BasketClient(HttpClient http)
{
    // Any failure throws; nothing beyond the Aspire defaults handles it.
    public async Task AddItemAsync(int productId, int quantity, CancellationToken ct = default)
    {
        var response = await http.PostAsJsonAsync("basket/items", new AddItemRequest(productId, quantity), ct);
        response.EnsureSuccessStatusCode();
    }

    public async Task<BasketResponse> GetBasketAsync(CancellationToken ct = default)
    {
        return await http.GetFromJsonAsync<BasketResponse>("basket", ct) ?? new([], 0m);
    }
}
