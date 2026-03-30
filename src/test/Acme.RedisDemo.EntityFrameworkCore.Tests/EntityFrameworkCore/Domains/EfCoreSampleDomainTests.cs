using Acme.RedisDemo.Samples;
using Xunit;

namespace Acme.RedisDemo.EntityFrameworkCore.Domains;

[Collection(RedisDemoTestConsts.CollectionDefinitionName)]
public class EfCoreSampleDomainTests : SampleDomainTests<RedisDemoEntityFrameworkCoreTestModule>
{

}
