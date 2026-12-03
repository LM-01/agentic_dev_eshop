var builder = DistributedApplication.CreateBuilder(args);

builder.AddDotnetProject("webfrontend", "../EshopClaude.Web/EshopClaude.Web.csproj")
    .WithExternalHttpEndpoints()
    .WithHttpHealthCheck("/health");

builder.AddDotnetProject("catalog-api", "../EshopClaude.Catalog.Api/EshopClaude.Catalog.Api.csproj")
    .WithHttpHealthCheck("/health");

builder.AddDotnetProject("basket-api", "../EshopClaude.Basket.Api/EshopClaude.Basket.Api.csproj")
    .WithHttpHealthCheck("/health");

builder.AddDotnetProject("ordering-api", "../EshopClaude.Ordering.Api/EshopClaude.Ordering.Api.csproj")
    .WithHttpHealthCheck("/health");

builder.Build().Run();
