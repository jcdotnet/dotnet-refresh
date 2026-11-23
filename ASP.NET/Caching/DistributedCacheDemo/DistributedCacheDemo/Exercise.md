
# DistributedCacheDemo

# Exercise 1 — Baseline without caching

## Goal
Create a Products API and understand its behaviour before introducing distributed caching.

## Tasks

1. Create a Product model with Id, Name and Price.
2. Implement a simple product data source.
3. Simulate a slow data source using an artificial delay (e.g. 1 second).
4. Create a ProductsController.
5. Implement GET /api/products/{id}.
6. Return the requested product.
7. Log or count each access to the data source.

## Testing

- Call the same endpoint several times using Swagger.
- Observe the response time.
- Check how many times the data source is accessed.
- Verify that every request accesses the data source.

## Constraints

- No caching yet.
- No Redis yet.
- Keep the data source separate from the controller.
- Use asynchronous methods.

## Expected result

A working API without caching, providing a baseline for comparison in the next exercise.

# Exercise 2 — Redis with Docker Compose

## Goal
Set up a Redis instance using Docker Compose and learn how to manage its lifecycle and inspect its status.

## Tasks

1. Create a `compose.yaml` file.
2. Configure a Redis service using an official Redis Docker image.
3. Configure port mapping to access Redis from the host machine.
4. Configure persistent storage using a Docker volume.
5. Enable Redis persistence where appropriate.
6. Start Redis using Docker Compose.
7. Stop and restart Redis using Docker Compose.
8. Inspect the container status.
9. Inspect Redis container logs.
10. Verify that Redis is running and responding to commands.

## Testing

- Start Redis using `docker compose up -d`.
- Check its status using `docker compose ps`.
- Inspect its logs using `docker compose logs redis`.
- Verify that Redis responds to a `PING` command.
- Stop and restart the service.
- Verify that the service works after restarting.
- Check that persistent data survives a container restart.

```
docker compose exec redis redis-cli PING
docker compose exec redis redis-cli SET testing:message "Hello Redis"
docker compose exec redis redis-cli GET testing:message
docker compose exec redis redis-cli SAVE

docker compose stop redis
docker compose start redis

docker compose down
docker compose up -d
```

## Constraints

- Use Docker Compose.
- Run Redis in a separate container.
- Do not install Redis directly on Windows.
- Do not integrate Redis into the .NET application yet.
- Do not implement caching yet.
- Keep the configuration simple and focused on Redis infrastructure.

## Expected result

A working Redis instance managed through Docker Compose, accessible from the host machine, with a basic understanding of container lifecycle, logs, port mapping and persistent storage.

## Exercise 3 — IDistributedCache

### Goal
Integrate Redis with ASP.NET Core using IDistributedCache and learn how to perform basic cache operations from the application.

### Tasks

1. Install the `Microsoft.Extensions.Caching.StackExchangeRedis` NuGet package.
2. Configure the Redis connection string in application settings.
3. Configure Redis in ASP.NET Core Dependency Injection using `AddStackExchangeRedisCache()`.
4. Register a dedicated cache service in DI.
5. Implement a cache service that receives `IDistributedCache` through constructor injection.
6. Implement methods to store, retrieve and remove a value using `SetAsync`, `GetAsync` and `RemoveAsync`.
7. Configure an expiration time when storing values.
8. Create endpoints to test the cache operations through Swagger.

### Testing

- Store a key-value pair in Redis using the API.
- Retrieve the value using the same key.
- Verify that the retrieved value matches the original value.
- Remove the key.
- Attempt to retrieve it again and verify that it no longer exists.
- Inspect the stored key directly using `redis-cli`.

### Constraints

- Use Redis as the distributed cache provider.
- Access Redis through `IDistributedCache`.
- Use Dependency Injection.
- Keep the cache service separate from the product data source.
- Use simple string values; no product serialization yet.
- Do not implement Cache-Aside yet.
- Do not introduce IMemoryCache or Response Caching.

### Expected result

A working integration between ASP.NET Core and Redis through IDistributedCache, with basic Set, Get and Remove operations accessible through the API.

# Exercise 4 — Cache-Aside

## Goal
Implement the Cache-Aside pattern to avoid unnecessary calls to the data source by caching retrieved products in Redis.

## Tasks

1. Create a ProductService to coordinate access to the data source and the cache.
2. Inject IProductDataSource and ICacheService into ProductService.
3. Register ProductService in Dependency Injection.
4. Modify ProductsController to use ProductService instead of accessing the data source directly.
5. Generate a cache key for each product (e.g., product:1).
6. Check Redis for the requested product before accessing the data source.
7. Deserialize the cached value into a Product object when there is a cache hit.
8. Retrieve the product from the data source when there is a cache miss.
9. Serialize the retrieved product into JSON and store it in Redis.
10. Configure an expiration time for cached products.

## Testing

- Request a product that is not yet cached.
- Observe the Cache Miss and verify that the data source is accessed.
- Request the same product again.
- Observe the Cache Hit and verify that the data source is not accessed.
- Check the cached entry in Redis.
- Verify that cached entries expire after the configured time.
- Test a product that does not exist.

## Constraints

- Use the existing IDistributedCache implementation through ICacheService.
- Keep caching logic out of the controller.
- Keep ProductDataSource responsible only for retrieving products.
- Use System.Text.Json for serialization and deserialization.
- Do not access Redis directly from ProductService.
- Use asynchronous methods.

## Expected result

A working Products API implementing the Cache-Aside pattern. Products are retrieved from Redis when available and loaded from the data source only on a cache miss.

## Exercise 5 — Cache keys
- Define a consistent cache key convention.
- Avoid collisions between different cached resources.
- Understand cache key design.

## Exercise 6 — Expiration
- Implement Absolute Expiration.
- Implement Sliding Expiration.
- Compare both expiration strategies.
- Understand how TTL works in Redis.

## Exercise 7 — Cache Invalidation

### Goal
Keep cached data consistent with the data source by invalidating cache entries after updates and deletions.

### Tasks

1. Add update and delete operations to ProductDataSource.
2. Implement update and delete methods in ProductService.
3. Invalidate the corresponding cache entry after a successful product update.
4. Invalidate the corresponding cache entry after a successful product deletion.
5. Add PUT and DELETE endpoints to ProductsController.
6. Ensure that subsequent requests retrieve fresh data or return NotFound when the product has been deleted.

### Testing

- Retrieve a product to populate the cache.
- Update the product and verify that its cache entry is removed.
- Retrieve the product again and verify that the updated data is returned.
- Retrieve a product to populate the cache.
- Delete the product and verify that its cache entry is removed.
- Retrieve the deleted product and verify that the API returns 404 Not Found.
- Verify that stale data is never returned after a successful update or deletion.

### Constraints

- Keep cache invalidation logic in ProductService.
- Use the existing ICacheService.
- Invalidate cache entries only after successful updates or deletions.
- Keep ProductDataSource responsible for data operations.
- Use asynchronous methods.

### Expected result

A Products API that invalidates cached entries after updates and deletions, preventing stale data from being returned.

## Exercise 8 — Multiple application instances
- Run two instances of the API.
- Configure both instances to use the same Redis server.
- Verify that cached data is shared.
- Understand the difference between distributed and local caching.

## Exercise 9 — Cache Stampede
- Simulate multiple simultaneous requests for an uncached key.
- Observe concurrent calls to the data source.
- Understand the Cache Stampede / Thundering Herd problem.
- Explore mitigation strategies.

## Constraints
- Use ASP.NET Core Web API and built-in Dependency Injection.
- Use IDistributedCache and Redis.
- Use Docker Compose for Redis.
- Keep the data source independent from the caching implementation.
- Do not use EF Core or Dapper.
- Do not introduce IMemoryCache or Response Caching in this project.

## Expected result
Implement and troubleshoot a distributed cache in ASP.NET Core, understand cache invalidation and expiration, and demonstrate shared cache behaviour across multiple API instances.
