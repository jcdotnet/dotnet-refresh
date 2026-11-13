using SampleApi.Models;
using SampleApi.Services;

namespace SampleApi.Tests.TestDoubles;

public class FakeProductService : IProductService
{
    private readonly List<Product> _products =
    [
        new Product
        {
            Id = 101,
            Name = "Fake Laptop",
            Description = "Test laptop",
            Price = 1500m,
            Stock = 5
        },
        new Product
        {
            Id = 102,
            Name = "Fake Monitor",
            Description = "Test monitor",
            Price = 300m,
            Stock = 10
        }
    ];

    public Task<Product> Create(Product product)
    {
        throw new NotImplementedException();
    }

    public Task<IEnumerable<Product>> GetAllProducts()
    {
        return Task.FromResult<IEnumerable<Product>>(_products);
    }

    public Task<Product?> GetProduct(int productId)
    {
        var product = _products.Find(p => p.Id == productId);
        return Task.FromResult<Product?>(product);
    }

    public Task<bool> Modify(Product product)
    {
        throw new NotImplementedException();
    }

    public Task<bool> Remove(int productId)
    {
        throw new NotImplementedException();
    }
}