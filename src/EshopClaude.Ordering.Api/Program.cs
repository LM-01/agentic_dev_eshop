using EshopClaude.Ordering.Api;

var builder = WebApplication.CreateBuilder(args);

// Add service defaults & Aspire client integrations.
builder.AddServiceDefaults();
builder.AddNpgsqlDbContext<OrderingDbContext>("orderingdb");

var app = builder.Build();

// No migrations: create the schema on startup, before the app serves requests. No seed.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<OrderingDbContext>();
    db.Database.EnsureCreated();
}

app.MapGet("/", () => "Ordering API is running.");

app.MapPost("/orders", async (CreateOrderRequest request, OrderingDbContext db, CancellationToken ct) =>
{
    var errors = CreateOrderValidator.Validate(request);
    if (errors.Count > 0)
    {
        return Results.ValidationProblem(errors);
    }

    // Total is computed from the lines (Order.Total); anything the caller sends for it is never read.
    var order = new Order
    {
        CustomerName = request.CustomerName!,
        CustomerEmail = request.CustomerEmail!,
        ShippingAddress = request.ShippingAddress!,
        Status = OrderStatus.Submitted,
        CreatedAt = DateTime.UtcNow,
        Lines = request.Lines!
            .Select(l => new OrderLine
            {
                ProductId = l.ProductId,
                ProductName = l.Name!,
                UnitPrice = l.UnitPrice,
                Quantity = l.Quantity
            })
            .ToList()
    };

    db.Orders.Add(order);
    await db.SaveChangesAsync(ct);

    return Results.Created($"/orders/{order.Id}", new CreateOrderResponse(order.Id));
});

app.MapDefaultEndpoints();

app.Run();
