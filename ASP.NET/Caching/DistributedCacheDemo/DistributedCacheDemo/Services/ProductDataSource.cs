using DistributedCacheDemo.Interfaces;
using DistributedCacheDemo.Models;

namespace DistributedCacheDemo.Services;

public sealed class ProductDataSource : IProductDataSource
{
    private readonly List<Product> _products =
    [
        new() { Id = 1, Name = "Laptop", Price = 999.99m },
        new() { Id = 2, Name = "Mouse", Price = 29.99m },
        new() { Id = 3, Name = "Keyboard", Price = 79.99m },
        new() { Id = 4, Name = "Monitor", Price = 249.99m },
        new() { Id = 5, Name = "Headphones", Price = 89.99m }
    ];

    public async Task<bool> DeleteAsync(int id)
    {
        Console.WriteLine("Deleting product from data source...");

        // Simulate a slow database query
        await Task.Delay(1000);

        return _products.RemoveAll(p => p.Id == id) > 0;
    }

    public async Task<Product?> GetByIdAsync(int id)
    {
        Console.WriteLine("Fetching product from data source...");

        // Simulate a slow database query
        await Task.Delay(1000);

        return _products.FirstOrDefault(p => p.Id == id);
    }

    public async Task<bool> UpdateAsync(int id, Product product)
    {
        Console.WriteLine("Updating product in data source...");

        // Simulate a slow database query
        await Task.Delay(1000);

        var fromDataSource = _products.FirstOrDefault(p => p.Id == id);

        if (fromDataSource is null) return false;

        fromDataSource.Name = product.Name;
        fromDataSource.Price = product.Price;

        return true;
    }
}
