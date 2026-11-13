using SampleApi.Models;

namespace SampleApi.Services;

public interface IProductService
{
    Task<IEnumerable<Product>> GetAllProducts();

    Task<Product?> GetProduct(int productId);

    Task<Product> Create(Product product);

    Task<bool> Modify(Product product);

    Task<bool> Remove(int productId);

}