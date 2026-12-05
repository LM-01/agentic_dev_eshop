using EshopClaude.Ordering.Api;
using Microsoft.EntityFrameworkCore;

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

// The :guid constraint makes a non-GUID id a 404 from routing, so there is no 400 path.
app.MapGet("/orders/{id:guid}", async (Guid id, OrderingDbContext db, CancellationToken ct) =>
{
    var order = await db.Orders
        .AsNoTracking()
        .Include(o => o.Lines.OrderBy(l => l.Id))
        .FirstOrDefaultAsync(o => o.Id == id, ct);

    return order is null ? Results.NotFound() : Results.Ok(OrderDto.From(order));
});

// Newest first; Id breaks ties. Total is computed from the lines, so the mapping runs in memory.
app.MapGet("/orders", async (OrderingDbContext db, CancellationToken ct) =>
{
    var orders = await db.Orders
        .AsNoTracking()
        .Include(o => o.Lines.OrderBy(l => l.Id))
        .OrderByDescending(o => o.CreatedAt)
        .ThenBy(o => o.Id)
        .ToListAsync(ct);

    return Results.Ok(orders.Select(OrderDto.From).ToList());
});

// Sets any valid status from any status (no transition rules). The body is validated before the lookup,
// so an invalid status is 400 even for an unknown id. A non-GUID id is a 404 from routing.
app.MapPatch("/orders/{id:guid}/status", async (Guid id, UpdateOrderStatusRequest request, OrderingDbContext db, CancellationToken ct) =>
{
    // Exact, case-sensitive names only: Enum.TryParse alone would accept numbers and comma lists.
    var validNames = Enum.GetNames<OrderStatus>();
    if (request.Status is null || !validNames.Contains(request.Status, StringComparer.Ordinal))
    {
        return Results.ValidationProblem(new Dictionary<string, string[]>
        {
            ["status"] = [$"Status must be one of: {string.Join(", ", validNames)}."]
        });
    }

    var order = await db.Orders
        .Include(o => o.Lines.OrderBy(l => l.Id))
        .FirstOrDefaultAsync(o => o.Id == id, ct);

    if (order is null)
    {
        return Results.NotFound();
    }

    order.Status = Enum.Parse<OrderStatus>(request.Status);
    await db.SaveChangesAsync(ct);

    return Results.Ok(OrderDto.From(order));
});

// One SQL DELETE; the FK cascade removes the lines. 0 rows means no such order.
// A non-GUID id is a 404 from routing, so there is no 400 path.
app.MapDelete("/orders/{id:guid}", async (Guid id, OrderingDbContext db, CancellationToken ct) =>
{
    var deleted = await db.Orders.Where(o => o.Id == id).ExecuteDeleteAsync(ct);

    return deleted == 0 ? Results.NotFound() : Results.NoContent();
});

app.MapDefaultEndpoints();

app.Run();
