namespace InventoryManagement.Api.Services;

public interface IInventoryService
{
    Task<decimal> CalculateTotalValueAsync(CancellationToken cancellationToken = default);
}
