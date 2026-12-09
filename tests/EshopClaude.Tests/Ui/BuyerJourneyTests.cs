using System.Text.RegularExpressions;
using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;

namespace EshopClaude.Tests.Ui;

/// <summary>
/// The buyer journey through the real UI (PROJECT.md section 9): browse, add, change quantity,
/// remove, check out, see the order. It selects by <c>data-testid</c> only, so a redesign that keeps
/// those hooks keeps this test green.
/// </summary>
[Collection(AppHostCollection.Name)]
public sealed class BuyerJourneyTests(AppHostFixture fixture) : UiTestBase(fixture)
{
    private const int TShirtId = 1;
    private const int BackpackId = 2;
    private const string TShirt = "Classic Cotton T-Shirt";
    private const string Backpack = "Canvas Backpack";

    [Fact]
    public async Task Buyer_can_browse_add_change_quantity_check_out_and_see_the_order()
    {
        await ResetBasketAsync();
        var page = await NewPageAsync();

        // 1. Browse: the seeded catalog renders as product cards with a name and a price.
        await GotoAsync(page, "/");
        var cards = page.GetByTestId("product-card");
        await Expect(cards).ToHaveCountAsync(8);
        await Expect(cards.Filter(new() { HasText = TShirt }).GetByTestId("product-price")).ToContainTextAsync(Amount(19.99m));

        // 2. Add the t-shirt twice and the backpack once. Each click is confirmed against Basket
        //    before the next one, because the page shows no feedback yet.
        var tShirtAdd = cards.Filter(new() { HasText = TShirt }).GetByTestId("add-to-cart");
        var backpackAdd = cards.Filter(new() { HasText = Backpack }).GetByTestId("add-to-cart");

        await tShirtAdd.ClickAsync();
        await WaitForBasketQuantityAsync(TShirtId, 1);
        await tShirtAdd.ClickAsync();
        await WaitForBasketQuantityAsync(TShirtId, 2);
        await backpackAdd.ClickAsync();
        await WaitForBasketQuantityAsync(BackpackId, 1);

        // 3. Basket: two lines with the snapshot prices and a total of 39.98 + 49.90.
        await page.GetByTestId("nav-basket").ClickAsync();
        await page.WaitForURLAsync(new Regex("/basket$"));

        var lines = page.GetByTestId("basket-line");
        await Expect(lines).ToHaveCountAsync(2);

        var tShirtLine = lines.Filter(new() { HasText = TShirt });
        var backpackLine = lines.Filter(new() { HasText = Backpack });
        await Expect(tShirtLine.GetByTestId("basket-line-quantity")).ToHaveValueAsync("2");
        await Expect(tShirtLine.GetByTestId("basket-line-total")).ToContainTextAsync(Amount(39.98m));
        await Expect(backpackLine.GetByTestId("basket-line-quantity")).ToHaveValueAsync("1");
        await Expect(page.GetByTestId("basket-total")).ToContainTextAsync(Amount(89.88m));

        // Change the t-shirt to 3 (the change event fires on blur), then remove the backpack.
        var tShirtQuantity = tShirtLine.GetByTestId("basket-line-quantity");
        await tShirtQuantity.FillAsync("3");
        await tShirtQuantity.PressAsync("Tab");
        await Expect(tShirtLine.GetByTestId("basket-line-total")).ToContainTextAsync(Amount(59.97m));
        await Expect(page.GetByTestId("basket-total")).ToContainTextAsync(Amount(109.87m));

        await backpackLine.GetByTestId("basket-line-remove").ClickAsync();
        await Expect(lines).ToHaveCountAsync(1);
        await Expect(page.GetByTestId("basket-total")).ToContainTextAsync(Amount(59.97m));

        // 4. Checkout: the summary matches the basket, then the form places the order.
        await page.GetByTestId("basket-checkout").ClickAsync();
        await page.WaitForURLAsync(new Regex("/checkout$"));

        await Expect(page.GetByTestId("checkout-line")).ToHaveCountAsync(1);
        await Expect(page.GetByTestId("checkout-line-quantity")).ToHaveTextAsync("3");
        await Expect(page.GetByTestId("checkout-total")).ToContainTextAsync(Amount(59.97m));

        await page.GetByTestId("checkout-name").FillAsync("Ada Lovelace");
        await page.GetByTestId("checkout-email").FillAsync("ada@example.com");
        await page.GetByTestId("checkout-address").FillAsync("12 Analytical Way, London");
        await page.GetByTestId("checkout-submit").ClickAsync();

        // 5. The order page: redirected to /orders/{guid}, only the t-shirt x 3, status Submitted.
        await page.WaitForURLAsync(new Regex("/orders/[0-9a-fA-F-]{36}$"));
        var orderId = page.Url[(page.Url.LastIndexOf('/') + 1)..];

        await Expect(page.GetByTestId("order-id")).ToHaveTextAsync(orderId);
        await Expect(page.GetByTestId("order-status")).ToHaveTextAsync("Submitted");
        await Expect(page.GetByTestId("order-customer")).ToContainTextAsync("Ada Lovelace");
        await Expect(page.GetByTestId("order-line")).ToHaveCountAsync(1);
        await Expect(page.GetByTestId("order-line")).ToContainTextAsync(TShirt);
        await Expect(page.GetByTestId("order-total")).ToContainTextAsync(Amount(59.97m));

        // 6. The order is listed, and the basket is empty again.
        await page.GetByTestId("nav-orders").ClickAsync();
        await page.WaitForURLAsync(new Regex("/orders$"));
        await Expect(page.GetByTestId("orders-row").Filter(new() { HasText = orderId })).ToHaveCountAsync(1);

        await page.GetByTestId("nav-basket").ClickAsync();
        await Expect(page.GetByTestId("basket-empty")).ToBeVisibleAsync();
    }
}
