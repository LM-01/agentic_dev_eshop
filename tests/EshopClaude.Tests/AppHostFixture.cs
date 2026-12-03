namespace EshopClaude.Tests;

/// <summary>
/// Starts the whole AppHost once per test collection and waits until every
/// project resource reports healthy. No data volumes, so each run starts clean.
/// </summary>
public sealed class AppHostFixture : IAsyncLifetime
{
    public static readonly string[] ResourceNames =
        ["catalog-api", "ordering-api", "basket-api", "webfrontend"];

    private static readonly TimeSpan StartupTimeout = TimeSpan.FromMinutes(3);

    public DistributedApplication App { get; private set; } = null!;

    public async Task InitializeAsync()
    {
        using var cts = new CancellationTokenSource(StartupTimeout);

        var builder = await DistributedApplicationTestingBuilder
            .CreateAsync<Projects.EshopClaude_AppHost>(cts.Token);

        App = await builder.BuildAsync(cts.Token);
        await App.StartAsync(cts.Token);

        foreach (var name in ResourceNames)
        {
            await App.ResourceNotifications.WaitForResourceHealthyAsync(name, cts.Token);
        }
    }

    public async Task DisposeAsync()
    {
        if (App is not null)
        {
            await App.DisposeAsync();
        }
    }
}

[CollectionDefinition(Name)]
public sealed class AppHostCollection : ICollectionFixture<AppHostFixture>
{
    public const string Name = "AppHost";
}
