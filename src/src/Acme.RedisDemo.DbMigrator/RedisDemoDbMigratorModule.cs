using Acme.RedisDemo.EntityFrameworkCore;
using Volo.Abp.Autofac;
using Volo.Abp.Modularity;

namespace Acme.RedisDemo.DbMigrator;

[DependsOn(
    typeof(AbpAutofacModule),
    typeof(RedisDemoEntityFrameworkCoreModule),
    typeof(RedisDemoApplicationContractsModule)
    )]
public class RedisDemoDbMigratorModule : AbpModule
{
}
