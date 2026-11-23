namespace DistributedCacheDemo.Interfaces;

public interface ICacheService
{
    public Task SetAsync(string key, byte[] value, TimeSpan expiration);

    public Task<byte[]?> GetAsync(string key);

    public Task RemoveAsync(string key);

}
