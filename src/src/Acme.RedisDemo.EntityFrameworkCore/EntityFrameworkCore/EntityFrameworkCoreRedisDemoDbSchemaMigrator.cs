using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Acme.RedisDemo.Data;
using Volo.Abp.DependencyInjection;

namespace Acme.RedisDemo.EntityFrameworkCore;

public class EntityFrameworkCoreRedisDemoDbSchemaMigrator
    : IRedisDemoDbSchemaMigrator, ITransientDependency
{
    private readonly IServiceProvider _serviceProvider;

    public EntityFrameworkCoreRedisDemoDbSchemaMigrator(
        IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public async Task MigrateAsync()
    {
        /* We intentionally resolve the RedisDemoDbContext
         * from IServiceProvider (instead of directly injecting it)
         * to properly get the connection string of the current tenant in the
         * current scope.
         */

        await _serviceProvider
            .GetRequiredService<RedisDemoDbContext>()
            .Database
            .MigrateAsync();
    }
}
