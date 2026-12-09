using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Playwright;

namespace EshopClaude.Tests.Ui;

/// <summary>
/// Shared plumbing for browser tests: one Chromium per test class, a fresh page per test on the
/// <c>webfrontend</c> endpoint, and API helpers that set up basket state without driving the UI.
/// The basket is one shared key, so every test starts by clearing it.
/// </summary>
public abstract class UiTestBase(AppHostFixture fixture) : IAsyncLifetime
{
    private IPlaywright _playwright = null!;
    private IBrowser _browser = null!;
    private string _baseUrl = null!;

    public async Task InitializeAsync()
    {
        _playwright = await Playwright.CreateAsync();

        try
        {
            _browser = await _playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions { Headless = true });
        }
        catch (PlaywrightException ex) when (ex.Message.Contains("Executable doesn't exist"))
        {
            throw new InvalidOperationException(
                "Chromium is not installed for Playwright. Run once: " +
                "pwsh tests/EshopClaude.Tests/bin/Debug/net10.0/playwright.ps1 install chromium", ex);
        }

        _baseUrl = fixture.App.GetEndpoint("webfrontend").ToString();
    }

    public async Task DisposeAsync()
    {
        await _browser.DisposeAsync();
        _playwright.Dispose();
    }

    /// <summary>A new page in its own context. The AppHost serves a development certificate, so HTTPS errors are ignored.</summary>
    protected async Task<IPage> NewPageAsync(int width = 1280, int height = 900)
    {
        var context = await _browser.NewContextAsync(new BrowserNewContextOptions
        {
            BaseURL = _baseUrl,
            IgnoreHTTPSErrors = true,
            ViewportSize = new ViewportSize { Width = width, Height = height },
        });

        return await context.NewPageAsync();
    }

    /// <summary>
    /// Opens a path and waits until the Blazor circuit is connected. A click before that is silently lost,
    /// because the prerendered page is not interactive yet.
    /// </summary>
    protected static async Task GotoAsync(IPage page, string path)
    {
        var connected = new TaskCompletionSource();

        void OnConsole(object? sender, IConsoleMessage message)
        {
            if (message.Text.Contains("WebSocket connected", StringComparison.OrdinalIgnoreCase))
            {
                connected.TrySetResult();
            }
        }

        page.Console += OnConsole;

        try
        {
            await page.GotoAsync(path);
            await Task.WhenAny(connected.Task, Task.Delay(TimeSpan.FromSeconds(15)));
            await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        }
        finally
        {
            page.Console -= OnConsole;
        }
    }

    // ---- Basket API helpers (setup and polling only; the UI is what the tests assert) ----

    protected HttpClient CreateBasketClient() => fixture.App.CreateHttpClient("basket-api");

    protected async Task ResetBasketAsync()
    {
        using var client = CreateBasketClient();
        using var response = await client.DeleteAsync("/basket");
        response.EnsureSuccessStatusCode();
    }

    protected async Task AddToBasketAsync(int productId, int quantity)
    {
        using var client = CreateBasketClient();
        using var response = await client.PostAsJsonAsync("/basket/items", new { productId, quantity });
        response.EnsureSuccessStatusCode();
    }

    /// <summary>Places an order through Basket's checkout endpoint and returns the order id.</summary>
    protected async Task<Guid> CheckoutAsync(string name, string email, string address)
    {
        using var client = CreateBasketClient();
        using var response = await client.PostAsJsonAsync("/basket/checkout", new { name, email, address });
        response.EnsureSuccessStatusCode();

        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        return json.RootElement.GetProperty("orderId").GetGuid();
    }

    /// <summary>Quantity of a product in the basket right now, or 0 when it has no line.</summary>
    protected async Task<int> BasketQuantityAsync(int productId)
    {
        using var client = CreateBasketClient();
        using var json = JsonDocument.Parse(await client.GetStringAsync("/basket"));

        foreach (var item in json.RootElement.GetProperty("items").EnumerateArray())
        {
            if (item.GetProperty("productId").GetInt32() == productId)
            {
                return item.GetProperty("quantity").GetInt32();
            }
        }

        return 0;
    }

    /// <summary>
    /// Waits until the basket holds the expected quantity of a product. Add to cart gives no visible
    /// feedback today, so this is how a test knows the click reached Basket before it moves on.
    /// </summary>
    protected async Task WaitForBasketQuantityAsync(int productId, int expected)
    {
        var deadline = DateTime.UtcNow.AddSeconds(10);
        var last = -1;

        while (DateTime.UtcNow < deadline)
        {
            last = await BasketQuantityAsync(productId);
            if (last == expected)
            {
                return;
            }

            await Task.Delay(100);
        }

        throw new TimeoutException($"Basket never reached quantity {expected} for product {productId} (last seen {last}).");
    }

    /// <summary>
    /// Matches a decimal amount whatever the server's currency format is (<c>19.99</c> or <c>19,99</c>).
    /// </summary>
    protected static System.Text.RegularExpressions.Regex Amount(decimal value) =>
        new(value.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture).Replace(".", "[.,]"));
}
