using Xunit;

namespace Acme.RedisDemo.EntityFrameworkCore;

[CollectionDefinition(RedisDemoTestConsts.CollectionDefinitionName)]
public class RedisDemoEntityFrameworkCoreCollection : ICollectionFixture<RedisDemoEntityFrameworkCoreFixture>
{

}
