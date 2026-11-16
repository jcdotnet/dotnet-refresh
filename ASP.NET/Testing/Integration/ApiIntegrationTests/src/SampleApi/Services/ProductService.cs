using Microsoft.EntityFrameworkCore;
using SampleApi.Data;
using SampleApi.Models;

namespace SampleApi.Services;

public class ProductService(AppDbContext context) : IProductService
{
    public async Task<Product> Create(Product product)
    {
        context.Products.Add(product);

        // We let exceptions to propagate
        // It will be and be handled by the global exception middleware
        await context.SaveChangesAsync();

        return product;
    }

    public async Task<IEnumerable<Product>> GetAllProducts()
    {
        return await context.Products.ToListAsync();
    }

    public async Task<Product?> GetProduct(int productId)
    {
        return await context.Products.FindAsync(productId);
    }

    public async Task<bool> Modify(Product product)
    {
        var fromList = await context.Products.FindAsync(product.Id);

        if (fromList == null) return false;

        fromList.Name = product.Name;
        fromList.Description = product.Description;
        fromList.Price = product.Price;
        fromList.Stock = product.Stock;

        await context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> Remove(int productId)
    {
        var fromList = await context.Products.FindAsync(productId);

        if (fromList == null) return false;

        context.Products.Remove(fromList);

        await context.SaveChangesAsync();

        return true;
    }
}
