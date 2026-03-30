using System.Threading.Tasks;

namespace Acme.RedisDemo.Data;

public interface IRedisDemoDbSchemaMigrator
{
    Task MigrateAsync();
}
