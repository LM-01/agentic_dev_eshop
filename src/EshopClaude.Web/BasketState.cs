namespace EshopClaude.Web;

// Scoped to the circuit, so the layout and every page share one count.
// The count is the sum of the basket's line quantities, as Basket reports them.
public class BasketState(BasketClient client)
{
    public int Count { get; private set; }

    public event Action? Changed;

    // Reads the basket from Basket. Any failure throws (PROJECT.md section 8).
    public async Task RefreshAsync(CancellationToken ct = default)
    {
        Set(await client.GetBasketAsync(ct));
    }

    // Restores a count read during prerendering, without a call and without raising Changed.
    public void Restore(int count) => Count = count;

    // For callers that already hold the updated basket, so no second call is needed.
    public void Set(BasketResponse basket)
    {
        Count = basket.Items.Sum(line => line.Quantity);
        Changed?.Invoke();
    }
}
