using DistributedCacheDemo.Interfaces;
using Microsoft.Extensions.Caching.Distributed;

namespace DistributedCacheDemo.Services;

public class CacheService(IDistributedCache cache) : ICacheService
{
    public async Task<byte[]?> GetAsync(string key)
    {
        return await cache.GetAsync(key);
    }

    public async Task RemoveAsync(string key)
    {
        await cache.RemoveAsync(key);
    }

    public async Task SetAsync(string key, byte[] value, TimeSpan expiration)
    {
        var cacheOptions = new DistributedCacheEntryOptions
        {
            // Absolite expiration (Expires after a fixed period from creation)
            AbsoluteExpirationRelativeToNow = expiration,

            // Sliding expiration (Renews the expiration period whenever the entry is accessed)
            // SlidingExpiration = expiration
        };
        await cache.SetAsync(key, value, cacheOptions);
    }
}
