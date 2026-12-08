using System.Net;

namespace EshopClaude.Web;

// Web's own copy of the Basket add-item request. It carries no price or name.
public record AddItemRequest(int ProductId, int Quantity);

// Web's own copy of the Basket update-quantity body. The product id is in the route and there is no price.
public record UpdateQuantityRequest(int Quantity);

// Web's own copy of the GET /basket response. Name and unit price are Basket's snapshot.
public record BasketLine(int ProductId, string Name, decimal UnitPrice, int Quantity);

public record BasketResponse(List<BasketLine> Items, decimal Total);

// Web's own copies of the POST /basket/checkout request and response. The request carries no price or total.
public record CheckoutRequest(string Name, string Email, string Address);

public record CheckoutResponse(Guid OrderId);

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

    // Returns the updated basket, so the page never has to ask for it again.
    public async Task<BasketResponse> UpdateQuantityAsync(int productId, int quantity, CancellationToken ct = default)
    {
        var response = await http.PutAsJsonAsync($"basket/items/{productId}", new UpdateQuantityRequest(quantity), ct);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<BasketResponse>(ct) ?? new([], 0m);
    }

    // Returns the updated basket. A 404 means the line is already gone, so the current basket is
    // fetched instead of throwing - a narrow exception to PROJECT.md section 8 for this call only.
    public async Task<BasketResponse> RemoveItemAsync(int productId, CancellationToken ct = default)
    {
        var response = await http.DeleteAsync($"basket/items/{productId}", ct);

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return await GetBasketAsync(ct);
        }

        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<BasketResponse>(ct) ?? new([], 0m);
    }

    // Places the order through Basket, which owns checkout, and returns the new order id.
    // Any failure throws (Basket answers 500 when Ordering fails and keeps the basket).
    public async Task<Guid> CheckoutAsync(string name, string email, string address, CancellationToken ct = default)
    {
        var response = await http.PostAsJsonAsync("basket/checkout", new CheckoutRequest(name, email, address), ct);
        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<CheckoutResponse>(ct)
            ?? throw new InvalidOperationException("Basket returned an empty checkout response.");
        return result.OrderId;
    }

    // Clears the whole basket. DELETE /basket is idempotent (always 200), so no 404 branch.
    public async Task<BasketResponse> ClearAsync(CancellationToken ct = default)
    {
        var response = await http.DeleteAsync("basket", ct);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<BasketResponse>(ct) ?? new([], 0m);
    }
}
