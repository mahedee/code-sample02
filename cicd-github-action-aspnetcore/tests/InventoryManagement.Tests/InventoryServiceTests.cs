using InventoryManagement.Api.Data;
using InventoryManagement.Api.Models;
using InventoryManagement.Api.Services;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagement.Tests;

public sealed class InventoryServiceTests
{
    [Fact]
    public async Task CalculateTotalValueAsync_ReturnsQuantityTimesUnitPriceSum()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<InventoryDbContext>()
            .UseSqlite(connection)
            .Options;

        await using var db = new InventoryDbContext(options);
        await db.Database.EnsureCreatedAsync();
        db.Products.AddRange(
            new Product { Name = "Keyboard", Quantity = 2, UnitPrice = 50m },
            new Product { Name = "Mouse", Quantity = 3, UnitPrice = 20m });
        await db.SaveChangesAsync();

        var service = new InventoryService(db);
        var result = await service.CalculateTotalValueAsync();

        Assert.Equal(160m, result);
    }
}
