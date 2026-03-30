using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Caching.Distributed;
using Volo.Abp.Application.Services;

namespace Acme.RedisDemo;

/// <summary>
/// Demonstrates ASP.NET Core <see cref="IDistributedCache"/> backed by Redis
/// when <c>Volo.Abp.Caching.StackExchangeRedis</c> is installed on the web host.
/// </summary>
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
                AbsoluteExpirationRelativeToNow = System.TimeSpan.FromMinutes(5),
            });

        return $"{fresh} (newly stored in Redis)";
    }
}
