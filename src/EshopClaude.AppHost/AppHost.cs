var builder = DistributedApplication.CreateBuilder(args);

// Data resources. No data volumes: every run starts clean.
var postgres  = builder.AddPostgres("postgres").WithPgAdmin();
var catalogDb = postgres.AddDatabase("catalogdb");
var orderDb   = postgres.AddDatabase("orderingdb");
var cache     = builder.AddRedis("cache");

var catalog = builder.AddDotnetProject("catalog-api", "../EshopClaude.Catalog.Api/EshopClaude.Catalog.Api.csproj")
    .WithHttpHealthCheck("/health")
    .WithReference(catalogDb).WaitFor(catalogDb);

var ordering = builder.AddDotnetProject("ordering-api", "../EshopClaude.Ordering.Api/EshopClaude.Ordering.Api.csproj")
    .WithHttpHealthCheck("/health")
    .WithReference(orderDb).WaitFor(orderDb);

var basket = builder.AddDotnetProject("basket-api", "../EshopClaude.Basket.Api/EshopClaude.Basket.Api.csproj")
    .WithHttpHealthCheck("/health")
    .WithReference(cache).WaitFor(cache)
    .WithReference(catalog).WaitFor(catalog)
    .WithReference(ordering).WaitFor(ordering);

builder.AddDotnetProject("webfrontend", "../EshopClaude.Web/EshopClaude.Web.csproj")
    .WithExternalHttpEndpoints()
    .WithHttpHealthCheck("/health")
    .WithReference(catalog).WaitFor(catalog)
    .WithReference(basket).WaitFor(basket)
    .WithReference(ordering).WaitFor(ordering);

builder.Build().Run();
