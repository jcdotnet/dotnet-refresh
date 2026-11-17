using Microsoft.AspNetCore.Components.Routing;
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
        var postResponse = await PostProductAsync();

        Assert.Equal(HttpStatusCode.Created, postResponse.StatusCode);

        var response = await _client.GetAsync(postResponse.Headers.Location);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var product = await response.Content.ReadFromJsonAsync<Product>();

        Assert.NotNull(product);
        Assert.Equal(1, product.Id);
        Assert.Equal("Laptop", product.Name);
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
        var postResponse = await PostProductAsync();

        Assert.Equal(HttpStatusCode.Created, postResponse.StatusCode);

        var location = postResponse.Headers.Location;

        Assert.NotNull(location);
        Assert.Contains("/api/products/1", location?.OriginalString, StringComparison.OrdinalIgnoreCase);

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
        var postResponse = await PostProductAsync();

        Assert.Equal(HttpStatusCode.Created, postResponse.StatusCode);

        var location = postResponse.Headers.Location;
        Assert.NotNull(location);

        var updatedProduct = new Product()
        {
            Id = int.Parse(location.Segments.Last()),
            Name = "Updated",
            Description = "Updated description",
            Price = 150.50m,
            Stock = 10
        };
        var httpContent = JsonContent.Create(updatedProduct);
        var putResponse = await _client.PutAsync(location, httpContent);

        Assert.Equal(HttpStatusCode.NoContent, putResponse.StatusCode);

        var getResponse = await _client.GetAsync(location);

        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);

        var retrievedProduct = await getResponse.Content.ReadFromJsonAsync<Product>();

        Assert.NotNull(retrievedProduct);
        Assert.Equal("Updated", retrievedProduct.Name);
        Assert.Equal(150.50m, retrievedProduct.Price);
    }

    [Fact]
    public async Task DeleteProductAndVerifyItDoesNotExist()
    {
        var postResponse = await PostProductAsync();

        Assert.Equal(HttpStatusCode.Created, postResponse.StatusCode);

        var deleteResponse = await _client.DeleteAsync(postResponse.Headers.Location);

        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);

        var getResponse = await _client.GetAsync(postResponse.Headers.Location);

        Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
    }

    private async Task<HttpResponseMessage> PostProductAsync()
    {
        var product = new Product()
        {
            Name = "Laptop",
            Description = "Development laptop",
            Price = 1200.50m,
            Stock = 10
        };
        var httpContent = JsonContent.Create(product);
        return await _client.PostAsync("/api/products/", httpContent);

    }
}
