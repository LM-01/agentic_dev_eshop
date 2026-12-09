using Microsoft.Playwright;

namespace EshopClaude.Tests.Ui;

/// <summary>
/// Optional screenshot helper for before and after comparisons. It does nothing unless the
/// <c>ESHOP_SCREENSHOT_DIR</c> environment variable names a folder, so normal runs write no files.
/// </summary>
public static class Screenshots
{
    public const string DirectoryVariable = "ESHOP_SCREENSHOT_DIR";

    public static async Task SaveAsync(IPage page, string path, int width)
    {
        var directory = Environment.GetEnvironmentVariable(DirectoryVariable);
        if (string.IsNullOrWhiteSpace(directory))
        {
            return;
        }

        Directory.CreateDirectory(directory);

        // "/" becomes "home"; "/orders/<guid>" becomes "orders-order".
        var name = path == "/" ? "home" : path.Trim('/').Replace('/', '-');
        if (Guid.TryParse(name[(name.LastIndexOf('-') + 1)..], out _))
        {
            name = name[..name.LastIndexOf('-')] + "-order";
        }

        await page.ScreenshotAsync(new PageScreenshotOptions
        {
            Path = Path.Combine(directory, $"{name}-{width}.png"),
            FullPage = true,
        });
    }
}
