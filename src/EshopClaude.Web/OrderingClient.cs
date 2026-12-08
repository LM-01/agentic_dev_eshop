using System.Net;

namespace EshopClaude.Web;

// Web's own copy of Ordering's GET /orders/{id} response. Every amount is Ordering's; no price is sent back.
public record Order(
    Guid Id,
    DateTime CreatedAt,
    string CustomerName,
    string CustomerEmail,
    string ShippingAddress,
    string Status,
    decimal Total,
    List<OrderLine> Lines);

public record OrderLine(int ProductId, string Name, decimal UnitPrice, int Quantity);

// Typed client for Ordering.Api, reached through Aspire service discovery.
public class OrderingClient(HttpClient http)
{
    // Returns null on 404 (unknown order) - a narrow exception to PROJECT.md section 8 for this call,
    // like BasketClient.RemoveItemAsync. Any other failure throws.
    public async Task<Order?> GetOrderAsync(Guid id, CancellationToken ct = default)
    {
        var response = await http.GetAsync($"orders/{id}", ct);

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<Order>(ct);
    }

    // All orders, in the order Ordering returns them (newest first). Any failure throws (PROJECT.md section 8).
    public async Task<List<Order>> GetOrdersAsync(CancellationToken ct = default)
    {
        var response = await http.GetAsync("orders", ct);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<List<Order>>(ct) ?? [];
    }
}
