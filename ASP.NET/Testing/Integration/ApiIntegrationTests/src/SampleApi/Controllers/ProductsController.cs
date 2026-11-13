using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using SampleApi.Models;
using SampleApi.Services;
using static System.Net.WebRequestMethods;

namespace SampleApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ProductsController(IProductService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Product>>> Get()
    {
        var products = await service.GetAllProducts();
        return Ok(products);
    }

    [HttpGet("{productId}")]
    public async Task<ActionResult<Product?>> Get(int productId)
    {
        var product = await service.GetProduct(productId);
        if (product == null) return NotFound();
        return Ok(product);
    }

    [HttpPost()]
    public async Task<ActionResult> Post(Product product)
    {
        var fromService = await service.Create(product);
        return CreatedAtAction(nameof(Get), new { productId = product.Id }, product);
    }

    [HttpPut("{productId}")]
    public async Task<ActionResult> Update(int productId, Product product)
    {
        if (productId != product.Id) return BadRequest();

        var updated = await service.Modify(product);
                
        return updated ? NoContent() : NotFound(productId);
    }

    [HttpDelete("{productId}")]
    public async Task<ActionResult> Delete(int productId)
    {
        var deleted = await service.Remove(productId);

        return deleted ? NoContent() : NotFound(productId);
    }

}
