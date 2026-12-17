namespace InventoryManagement.Api.Models;

public sealed class Product
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}

public sealed record CreateProductRequest(string Name, int Quantity, decimal UnitPrice);
