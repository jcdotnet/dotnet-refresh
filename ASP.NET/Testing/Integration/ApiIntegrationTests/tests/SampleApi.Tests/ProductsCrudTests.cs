using SampleApi.Models;
using SampleApi.Tests.Factories;
using System.Net;

namespace SampleApi.Tests;

public class ProductsCrudTests
{
    private readonly CustomWebApplicationFactory _factory = new();
    private readonly HttpClient _client;

    public ProductsCrudTests()
    {
        _client = _factory.CreateClient();
    }

    [Fact]
    public async Task Get_ReturnsOk()
    {
        var response = await _client.GetAsync("/api/products");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task GetById_ReturnsProduct()
    {
        var response = await _client.GetAsync("/api/products/1");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var product = await response.Content.ReadFromJsonAsync<Product>();

        Assert.NotNull(product);
        Assert.Equal(1, product.Id);
        Assert.Equal("Product 1", product.Name);
    }

    [Fact]
    public async Task GetById_ReturnsNotFound()
    {
        var response = await _client.GetAsync("/api/products/999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task CreateAndRetrieveProduct()
    {
        var createdProduct = new Product()
        {
            Name = "Laptop",
            Description = "Development laptop",
            Price = 1200.50m,
            Stock = 10
        };
        var httpContent = JsonContent.Create(createdProduct);
        var postResponse = await _client.PostAsync("/api/products/", httpContent);

        Assert.Equal(HttpStatusCode.Created, postResponse.StatusCode);

        var location = postResponse.Headers.Location;

        Assert.NotNull(location);
        Assert.Contains("/api/products/2", location?.OriginalString, StringComparison.OrdinalIgnoreCase);

        var getResponse = await _client.GetAsync(location);

        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);

        var retrievedProduct = await getResponse.Content.ReadFromJsonAsync<Product>();

        Assert.NotNull(retrievedProduct);
        Assert.Equal("Laptop", retrievedProduct.Name);
        Assert.Equal(1200.50m, retrievedProduct.Price);
    }

    [Fact]
    public async Task UpdateAndRetrieveProduct()
    {
        var updatedProduct = new Product()
        {
            Id = 1,
            Name = "Updated",
            Description = "Updated description",
            Price = 150.50m,
            Stock = 10
        };
        var httpContent = JsonContent.Create(updatedProduct);
        var putResponse = await _client.PutAsync("/api/products/1", httpContent);

        Assert.Equal(HttpStatusCode.NoContent, putResponse.StatusCode);

        var getResponse = await _client.GetAsync("/api/products/1");

        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);

        var retrievedProduct = await getResponse.Content.ReadFromJsonAsync<Product>();

        Assert.NotNull(retrievedProduct);
        Assert.Equal("Updated", retrievedProduct.Name);
        Assert.Equal(150.50m, retrievedProduct.Price);
    }

    [Fact]
    public async Task DeleteProductAndVerifyItDoesNotExist()
    {
        var deleteResponse = await _client.DeleteAsync("/api/products/1");

        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);

        var getResponse = await _client.GetAsync("/api/products/1");

        Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
    }
}
