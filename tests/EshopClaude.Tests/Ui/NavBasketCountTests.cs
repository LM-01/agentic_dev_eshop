using System.Text.RegularExpressions;
using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;

namespace EshopClaude.Tests.Ui;

/// <summary>
/// The basket count badge in the top bar (web/12): the sum of line quantities, hidden at 0, and refreshed
/// after every basket change. Selects by <c>data-testid</c> only. Set <c>ESHOP_SCREENSHOT_DIR</c> to also
/// save screenshots of the badge and the 404 view.
/// </summary>
[Collection(AppHostCollection.Name)]
public sealed class NavBasketCountTests(AppHostFixture fixture) : UiTestBase(fixture)
{
    [Fact]
    public async Task Badge_follows_every_basket_change()
    {
        await ResetBasketAsync();
        var page = await NewPageAsync();
        var badge = page.GetByTestId("nav-basket-count");

        // Empty basket: no badge.
        await GotoAsync(page, "/");
        await Expect(badge).ToHaveCountAsync(0);

        // Two adds on the first product: the badge shows the quantity sum.
        var add = page.GetByTestId("product-card").First.GetByTestId("add-to-cart");
        await add.ClickAsync();
        await Expect(badge).ToHaveTextAsync("1");
        await add.ClickAsync();
        await Expect(badge).ToHaveTextAsync("2");

        // Client-side navigation keeps the same count.
        await page.GetByTestId("nav-basket").ClickAsync();
        await page.WaitForURLAsync(new Regex("/basket$"));
        await Expect(page.GetByTestId("basket-line")).ToHaveCountAsync(1);
        await Expect(badge).ToHaveTextAsync("2");

        // Quantity change (the change event fires on blur), then remove.
        var quantity = page.GetByTestId("basket-line-quantity");
        await quantity.FillAsync("5");
        await quantity.PressAsync("Tab");
        await Expect(badge).ToHaveTextAsync("5");

        await page.GetByTestId("basket-line-remove").ClickAsync();
        await Expect(page.GetByTestId("basket-empty")).ToBeVisibleAsync();
        await Expect(badge).ToHaveCountAsync(0);

        // Back to the home page by the top bar, add again, then clear the basket.
        await page.GetByRole(AriaRole.Link, new() { Name = "Products" }).First.ClickAsync();
        await Expect(page.GetByTestId("product-card")).ToHaveCountAsync(8);
        await page.GetByTestId("product-card").First.GetByTestId("add-to-cart").ClickAsync();
        await Expect(badge).ToHaveTextAsync("1");

        await page.GetByTestId("nav-basket").ClickAsync();
        await page.GetByTestId("basket-clear").ClickAsync();
        await Expect(page.GetByTestId("basket-empty")).ToBeVisibleAsync();
        await Expect(badge).ToHaveCountAsync(0);
    }

    [Fact]
    public async Task Badge_is_gone_after_checkout()
    {
        await ResetBasketAsync();
        var page = await NewPageAsync();
        var badge = page.GetByTestId("nav-basket-count");

        await GotoAsync(page, "/");
        await page.GetByTestId("product-card").First.GetByTestId("add-to-cart").ClickAsync();
        await Expect(badge).ToHaveTextAsync("1");

        await page.GetByTestId("nav-basket").ClickAsync();
        await page.GetByTestId("basket-checkout").ClickAsync();
        await page.WaitForURLAsync(new Regex("/checkout$"));
        await Expect(badge).ToHaveTextAsync("1");

        await page.GetByTestId("checkout-name").FillAsync("Ada Lovelace");
        await page.GetByTestId("checkout-email").FillAsync("ada@example.com");
        await page.GetByTestId("checkout-address").FillAsync("12 Analytical Way, London");
        await page.GetByTestId("checkout-submit").ClickAsync();

        await page.WaitForURLAsync(new Regex("/orders/[0-9a-fA-F-]{36}$"));
        await Expect(page.GetByTestId("order-id")).ToBeVisibleAsync();
        await Expect(badge).ToHaveCountAsync(0);
    }

    [Theory]
    [InlineData(375)]
    [InlineData(1280)]
    public async Task Badge_is_visible_with_items_in_the_basket(int width)
    {
        // The basket is filled through the API, so this is a full page load with a count to show.
        await ResetBasketAsync();
        await AddToBasketAsync(productId: 1, quantity: 2);
        await AddToBasketAsync(productId: 2, quantity: 1);

        var page = await NewPageAsync(width);
        await GotoAsync(page, "/");

        await Expect(page.GetByTestId("nav-basket-count")).ToHaveTextAsync("3");
        await Expect(page.GetByTestId("nav-basket-count")).ToBeVisibleAsync();
        await Screenshots.SaveAsync(page, "/nav-basket-count", width);
    }

    [Fact]
    public async Task Unknown_address_shows_the_not_found_page()
    {
        var page = await NewPageAsync();

        await GotoAsync(page, "/nope");

        await Expect(page.GetByRole(AriaRole.Heading, new() { Name = "Page not found" })).ToBeVisibleAsync();
        await Expect(page.GetByRole(AriaRole.Link, new() { Name = "Back to products" })).ToBeVisibleAsync();
        await Screenshots.SaveAsync(page, "/not-found", 1280);
    }
}
