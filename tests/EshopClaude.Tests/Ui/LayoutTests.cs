using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;

namespace EshopClaude.Tests.Ui;

/// <summary>
/// Layout safety net for every redesign spec: no page may scroll sideways at phone, tablet or
/// desktop width. Set <c>ESHOP_SCREENSHOT_DIR</c> to also save a full-page PNG of each page and width.
/// </summary>
[Collection(AppHostCollection.Name)]
public sealed class LayoutTests(AppHostFixture fixture) : UiTestBase(fixture)
{
    [Theory]
    [InlineData(375)]
    [InlineData(768)]
    [InlineData(1280)]
    public async Task No_page_scrolls_sideways(int width)
    {
        // State: an order exists (for /orders and /orders/{id}) and the basket is not empty
        // (for /basket and /checkout).
        await ResetBasketAsync();
        await AddToBasketAsync(productId: 1, quantity: 2);
        var orderId = await CheckoutAsync("Ada Lovelace", "ada@example.com", "12 Analytical Way, London");
        await AddToBasketAsync(productId: 2, quantity: 3);

        var page = await NewPageAsync(width);

        var overflows = new List<string>();

        foreach (var (path, ready) in new (string Path, string ReadyTestId)[]
        {
            ("/", "product-card"),
            ("/basket", "basket-line"),
            ("/checkout", "checkout-submit"),
            ("/orders", "orders-row"),
            ($"/orders/{orderId}", "order-id"),
        })
        {
            await GotoAsync(page, path);
            await Expect(page.GetByTestId(ready).First).ToBeVisibleAsync();

            await Screenshots.SaveAsync(page, path, width);

            if (width == 375 && KnownOverflowAt375.Contains(path))
            {
                continue;
            }

            var report = await page.EvaluateAsync<string>(OverflowScript);
            if (report.Length > 0)
            {
                overflows.Add($"{path} at {width}px: {report}");
            }
        }

        Assert.True(overflows.Count == 0, "Horizontal overflow:" + Environment.NewLine + string.Join(Environment.NewLine, overflows));
    }

    // Known baseline defect, recorded by chore/playwright-baseline: the starter Bootstrap tables are wider
    // than a 375px screen on these pages. The redesign specs must delete the entry they fix:
    // web/14 (Basket) removes "/basket", web/16 (Orders) removes "/orders". The list must be empty by web/18.
    private static readonly HashSet<string> KnownOverflowAt375 = ["/basket", "/orders"];

    // Returns "" when the page fits; otherwise the scroll width and the first elements past the right edge.
    private const string OverflowScript = """
        () => {
            const root = document.documentElement;
            if (root.scrollWidth <= root.clientWidth) return '';
            const wide = [...document.body.querySelectorAll('*')]
                .filter(e => e.getBoundingClientRect().right > root.clientWidth + 0.5)
                .slice(0, 5)
                .map(e => e.tagName.toLowerCase() + (e.className ? '.' + String(e.className).trim().split(/\s+/).join('.') : ''));
            return `scrollWidth ${root.scrollWidth} > clientWidth ${root.clientWidth}; first offenders: ${wide.join(', ')}`;
        }
        """;
}
