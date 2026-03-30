# Implementing Redis distributed cache in ABP

This article shows how to switch ABP’s default distributed cache to **Redis** using the official `Volo.Abp.Caching.StackExchangeRedis` package, and how to consume `IDistributedCache` from an application service. You will scaffold a layered MVC solution, add Redis configuration, expose a tiny API that proves cache hits, and run the app against a local Redis instance.

## Prerequisites

- ABP Framework **10.1** (template matches `Volo.*` **10.1.1**)
- **.NET 10** SDK
- **ABP CLI** (`dotnet tool install -g Volo.Abp.Studio.Cli`)
- **Redis** reachable at `127.0.0.1:6379` (Docker: `docker run -p 6379:6379 redis:7-alpine`)
- SQL Server / LocalDB (default template connection) or adjust `ConnectionStrings:Default` for your environment

## Source code

The completed source code is available on GitHub:

**https://github.com/Mehediism/abp-redis-cache-demo**

## Table of contents

1. Creating the project
2. Adding Redis cache integration
3. Example: application service using `IDistributedCache`
4. Running the application
5. Conclusion

---

## Creating the project

From an empty folder (repository root used in this sample: `abp-redis-cache-demo`), create the solution under `src/` so the repo also holds `article.md` at the root:

```bash
mkdir -p src
abp new Acme.RedisDemo -t app -u mvc -d ef -o src --no-open
```

ABP 10 may emit a **`.slnx`** solution file instead of `.sln`. Build with:

```bash
cd src
dotnet build Acme.RedisDemo.slnx
```

The template uses the standard layered layout (`Domain`, `Application`, `EntityFrameworkCore`, `Web`, etc.).

## Adding Redis cache integration

### 1. NuGet package (host project)

Add the StackExchange.Redis integration package to **`Acme.RedisDemo.Web`**:

```xml
<PackageReference Include="Volo.Abp.Caching.StackExchangeRedis" Version="10.1.1" />
```

Keep the version aligned with the other `Volo.*` packages in the solution.

### 2. Module dependency

In `RedisDemoWebModule`, depend on `AbpCachingStackExchangeRedisModule`:

```csharp
using Volo.Abp.Caching.StackExchangeRedis;

[DependsOn(
    // ...existing dependencies...
    typeof(AbpCachingStackExchangeRedisModule)
)]
public class RedisDemoWebModule : AbpModule
```

### 3. Configuration

In `appsettings.json` (and overrides such as `appsettings.Production.json`), add:

```json
"Redis": {
  "IsEnabled": true,
  "Configuration": "127.0.0.1:6379"
}
```

Use a connection string that matches your deployment (password, TLS, etc.) per [StackExchange.Redis configuration](https://stackexchange.github.io/StackExchange.Redis/Configuration.html).

> **Note:** If `IsEnabled` is `false`, ABP keeps the in-memory distributed cache implementation—useful for local work without Redis.

## Example: application service using `IDistributedCache`

Define a contract in **Application.Contracts**:

```csharp
public interface ICacheDemoAppService : IApplicationService
{
    Task<string> GetGreetingAsync();
}
```

Implement in **Application**, injecting `IDistributedCache` (from `Microsoft.Extensions.Caching.Distributed`). Once the Redis module is on the web host, this abstraction is backed by Redis at runtime:

```csharp
public class CacheDemoAppService : ApplicationService, ICacheDemoAppService
{
    private const string DemoCacheKey = "RedisDemo:Greeting";
    private readonly IDistributedCache _distributedCache;

    public CacheDemoAppService(IDistributedCache distributedCache)
    {
        _distributedCache = distributedCache;
    }

    public virtual async Task<string> GetGreetingAsync()
    {
        var cached = await _distributedCache.GetStringAsync(DemoCacheKey);
        if (cached != null)
        {
            return $"{cached} (served from distributed cache)";
        }

        var fresh = $"Hello from ABP at {Clock.Now:O}";
        await _distributedCache.SetStringAsync(
            DemoCacheKey,
            fresh,
            new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5),
            });

        return $"{fresh} (newly stored in Redis)";
    }
}
```

The template already enables **conventional API controllers** for the application layer; `CacheDemoAppService` is exposed under `/api/app/cache-demo/greeting` (ABP naming conventions). Call it twice: the first response should say “newly stored in Redis”, the second “served from distributed cache”.

## Running the application

1. Start Redis (`127.0.0.1:6379` or update configuration).
2. Apply migrations / ensure the database in `ConnectionStrings:Default` exists (same as any new ABP MVC app).
3. From `src/src/Acme.RedisDemo.Web`:

```bash
dotnet run
```

4. Open Swagger at the URL shown in the console (HTTPS port from `App:SelfUrl`), authorize if required, and invoke the cache demo endpoint.

## Conclusion

You added **`Volo.Abp.Caching.StackExchangeRedis`**, declared **`AbpCachingStackExchangeRedisModule`** on the web layer, configured **`Redis:Configuration`**, and used **`IDistributedCache`** from an application service—aligned with ABP layering (no Redis types in Domain). Next steps might include cache key prefixes, JSON serialization for complex DTOs, or Redis for other ABP features that build on distributed caching.

## References

- [ABP Framework documentation](https://abp.io/docs/latest/)
- [Volo.Abp.Caching.StackExchangeRedis package](https://abp.io/package-detail/Volo.Abp.Caching.StackExchangeRedis)
