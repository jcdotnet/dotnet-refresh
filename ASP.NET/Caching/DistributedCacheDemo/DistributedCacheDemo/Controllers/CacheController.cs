using DistributedCacheDemo.Dtos;
using DistributedCacheDemo.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Text;

namespace DistributedCacheDemo.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CacheController(ICacheService cacheService) : ControllerBase
{
    [HttpPost("{key}")]
    public async Task<IActionResult> Set(string key, [FromBody] CacheEntryRequest request)
    {
        if (request.ExpirationInMinutes <= 0) return BadRequest("Expiration must be greater than zero.");

        var value = Encoding.UTF8.GetBytes(request.Value);

        await cacheService.SetAsync(key, value, TimeSpan.FromMinutes(request.ExpirationInMinutes));

        return Ok();
    }

    [HttpGet("{key}")]
    public async Task<ActionResult<string>> Get(string key)
    {
        var value = await cacheService.GetAsync(key);

        return (value is null) ? NotFound() : Ok(Encoding.UTF8.GetString(value));
    }

    [HttpDelete("{key}")]
    public async Task<IActionResult> Remove(string key)
    {
        await cacheService.RemoveAsync(key);

        return NoContent();
    }
}
