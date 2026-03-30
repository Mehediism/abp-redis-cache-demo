using Volo.Abp.Modularity;

namespace Acme.RedisDemo;

public abstract class RedisDemoApplicationTestBase<TStartupModule> : RedisDemoTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
