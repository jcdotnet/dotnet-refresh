using DistributedCacheDemo.Models;

namespace DistributedCacheDemo.Interfaces;

public interface IProductDataSource
{
    Task<Product?> GetByIdAsync(int id);

    Task<bool> UpdateAsync(int id, Product product);

    Task<bool> DeleteAsync(int id);
}

