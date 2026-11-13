using SampleApi.Models;

namespace SampleApi.Services;

public class ProductService : IProductService
{
    private int _id = 1; 
    private readonly List<Product> _products = [
        new Product() {
            Id = 1,
            Name = "Product 1",
            Description = "Description of product 1",
            Price = 100,
            Stock = 100,
        }
    ]; 
    public Task<Product> Create(Product product)
    {
        _id++;
        product.Id = _id;
        _products.Add(product);

        return Task.FromResult<Product>(product);
    }

    public Task<IEnumerable<Product>> GetAllProducts()
    {
        return Task.FromResult<IEnumerable<Product>>(_products);
    }

    public Task<Product?> GetProduct(int productId)
    {
        var product = _products.Find(p => productId == p.Id);

        return Task.FromResult < Product?> (product);
    }

    public Task<bool> Modify(Product product)
    {
        var fromList = _products.Find(p => product.Id == p.Id);

        if (fromList == null) return Task.FromResult(false);

        fromList.Name = product.Name;
        fromList.Description = product.Description;
        fromList.Price = product.Price;
        fromList.Stock = product.Stock;

        return Task.FromResult(true);
    }

    public Task<bool> Remove(int productId)
    {
        var fromList = _products.Find(p => productId == p.Id);

        if (fromList == null) return Task.FromResult(false);

        _products.Remove(fromList);

        return Task.FromResult(true);
    }
}
