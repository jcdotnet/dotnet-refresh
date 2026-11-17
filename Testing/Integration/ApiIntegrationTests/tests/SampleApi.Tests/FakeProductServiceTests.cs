using SampleApi.Models;
using SampleApi.Tests.Factories;
using System.Net;

namespace SampleApi.Tests;

public class FakeProductServiceTests
{
    private readonly FakeProductServiceFactory _factory = new();

    [Fact]
    public async Task Get_ReturnsProductsFromFakeService()
    {
        var client = _factory.CreateClient();
        var response = await client.GetAsync("/api/products");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var products = await response.Content.ReadFromJsonAsync<IEnumerable<Product>>();

        Assert.NotNull(products);
        Assert.Equal(2, products.Count());
        Assert.Contains(products, p => p.Id == 101);
        Assert.Contains(products, p => p.Id == 102);
        Assert.DoesNotContain(products, p => p.Name == "Product 1"); // Product from production
    }
}
