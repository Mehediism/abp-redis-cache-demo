using Volo.Abp.Modularity;

namespace Acme.RedisDemo;

[DependsOn(
    typeof(RedisDemoDomainModule),
    typeof(RedisDemoTestBaseModule)
)]
public class RedisDemoDomainTestModule : AbpModule
{

}
