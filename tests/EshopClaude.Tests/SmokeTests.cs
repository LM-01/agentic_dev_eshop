using System.Net;

namespace EshopClaude.Tests;

[Collection(AppHostCollection.Name)]
public sealed class SmokeTests(AppHostFixture fixture)
{
    [Theory]
    [InlineData("catalog-api")]
    [InlineData("ordering-api")]
    [InlineData("basket-api")]
    [InlineData("webfrontend")]
    public async Task Health_endpoint_returns_healthy(string resourceName)
    {
        using var client = fixture.App.CreateHttpClient(resourceName);

        using var response = await client.GetAsync("/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("Healthy", await response.Content.ReadAsStringAsync());
    }
}
