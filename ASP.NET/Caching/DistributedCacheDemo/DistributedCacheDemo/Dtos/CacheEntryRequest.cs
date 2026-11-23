namespace DistributedCacheDemo.Dtos;

public record CacheEntryRequest(string Value, int ExpirationInMinutes = 5);
