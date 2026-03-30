using Volo.Abp.Modularity;

namespace Acme.RedisDemo;

/* Inherit from this class for your domain layer tests. */
public abstract class RedisDemoDomainTestBase<TStartupModule> : RedisDemoTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
