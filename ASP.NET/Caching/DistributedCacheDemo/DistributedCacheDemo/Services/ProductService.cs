using DistributedCacheDemo.Interfaces;
using DistributedCacheDemo.Models;
using System.Text.Json;

namespace DistributedCacheDemo.Services;

public class ProductService(IProductDataSource dataSource, ICacheService cacheService) : IProductService
{
    public async Task<bool> DeleteAsync(int id)
    {
        var deleted = await dataSource.DeleteAsync(id);

        if (!deleted) return false;

        // Invalidating the product cache after a successful product deletion
        var cacheKey = $"product:{id}";
        await cacheService.RemoveAsync(cacheKey);

        return true;
    }

    public async Task<Product?> GetByIdAsync(int id)
    {
        var cacheKey = $"product:{id}";
        var cachedProduct = await cacheService.GetAsync(cacheKey);

        // Handle cache hit (with Cache-Aside strategy)
        if (cachedProduct == null) {
            // MISS
            var product = await dataSource.GetByIdAsync(id);

            if (product is null) return null;

            await cacheService.SetAsync(cacheKey,
                JsonSerializer.SerializeToUtf8Bytes(product),
                TimeSpan.FromMinutes(5)
            );
            return product;
        } else
        {
            // HIT
            return JsonSerializer.Deserialize<Product>(cachedProduct);
        }
    }

    public async Task<bool> UpdateAsync(int id, Product product)
    {
        var updated = await dataSource.UpdateAsync(id, product);

        if (!updated) return false;

        // Invalidating the product cache after a successful update
        var cacheKey = $"product:{id}";
        await cacheService.RemoveAsync(cacheKey);

        return true;
    }


}
    