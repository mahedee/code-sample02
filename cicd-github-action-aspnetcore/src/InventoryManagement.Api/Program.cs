using InventoryManagement.Api.Data;
using InventoryManagement.Api.Models;
using InventoryManagement.Api.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("Inventory")
    ?? "Data Source=inventory.db";

builder.Services.AddDbContext<InventoryDbContext>(options =>
    options.UseSqlite(connectionString));
builder.Services.AddScoped<IInventoryService, InventoryService>();

var app = builder.Build();

// For this tutorial sample, ensure the database exists at startup.
// In production, use reviewed EF Core migrations as a deployment step.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<InventoryDbContext>();
    db.Database.EnsureCreated();
}

app.MapGet("/", () => Results.Ok(new
{
    service = "Inventory Management API",
    status = "healthy"
}));

app.MapGet("/health", () => Results.Ok(new { status = "Healthy" }));

app.MapGet("/api/products", async (InventoryDbContext db, CancellationToken ct) =>
    Results.Ok(await db.Products.AsNoTracking().OrderBy(p => p.Id).ToListAsync(ct)));

app.MapGet("/api/products/{id:int}", async (int id, InventoryDbContext db, CancellationToken ct) =>
{
    var product = await db.Products.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id, ct);
    return product is null ? Results.NotFound() : Results.Ok(product);
});

app.MapPost("/api/products", async (CreateProductRequest request,
    InventoryDbContext db, CancellationToken ct) =>
{
    if (string.IsNullOrWhiteSpace(request.Name) || request.Quantity < 0 || request.UnitPrice < 0)
        return Results.BadRequest(new { message = "Name is required; quantity and unit price must be non-negative." });

    var product = new Product
    {
        Name = request.Name.Trim(),
        Quantity = request.Quantity,
        UnitPrice = request.UnitPrice
    };

    db.Products.Add(product);
    await db.SaveChangesAsync(ct);
    return Results.Created($"/api/products/{product.Id}", product);
});

app.MapGet("/api/inventory/value", async (IInventoryService inventory, CancellationToken ct) =>
    Results.Ok(new { totalInventoryValue = await inventory.CalculateTotalValueAsync(ct) }));

app.Run();

public partial class Program;
