namespace EshopClaude.Basket.Api;

// Basket's own copy of the Ordering create-order request and response; no shared contracts project.
public record OrderRequest(string CustomerName, string CustomerEmail, string ShippingAddress, List<OrderLineRequest> Lines);

public record OrderLineRequest(int ProductId, string Name, decimal UnitPrice, int Quantity);

public record CreatedOrder(Guid Id);

// Typed client for Ordering.Api, reached through Aspire service discovery.
public class OrderingClient(HttpClient http)
{
    // Creates the order and returns its id. Any non-success status or connection failure throws.
    public async Task<Guid> CreateOrderAsync(OrderRequest request, CancellationToken ct = default)
    {
        using var response = await http.PostAsJsonAsync("orders", request, ct);

        response.EnsureSuccessStatusCode();

        var created = await response.Content.ReadFromJsonAsync<CreatedOrder>(ct);

        return created!.Id;
    }
}
