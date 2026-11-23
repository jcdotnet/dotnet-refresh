using DistributedCacheDemo.Dtos;
using DistributedCacheDemo.Interfaces;
using DistributedCacheDemo.Models;

using Microsoft.AspNetCore.Mvc;

namespace DistributedCacheDemo.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ProductsController(IProductService service) : ControllerBase
{
    [HttpGet("{id:int}")]
    public async Task<ActionResult<Product?>> GetById(int id)
    {
        var product = await service.GetByIdAsync(id);

        return product is null ? NotFound() : Ok(product);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] ProductUpdateRequest request)
    {
        var product = new Product
        {
            Id = id,
            Name = request.Name,
            Price = request.Price
        };
        var updated = await service.UpdateAsync(id, product);

        return !updated ? NotFound() : NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await service.DeleteAsync(id);

        return !deleted ? NotFound() : NoContent();
    }
}
