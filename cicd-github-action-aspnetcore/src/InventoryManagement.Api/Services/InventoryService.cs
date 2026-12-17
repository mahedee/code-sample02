using InventoryManagement.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagement.Api.Services;

public sealed class InventoryService(InventoryDbContext db) : IInventoryService
{
    public async Task<decimal> CalculateTotalValueAsync(CancellationToken cancellationToken = default)
    {
        var products = await db.Products.AsNoTracking()
            .Select(p => new { p.Quantity, p.UnitPrice })
            .ToListAsync(cancellationToken);

        return products.Sum(p => p.Quantity * p.UnitPrice);
    }
}
