using Acme.RedisDemo.Samples;
using Xunit;

namespace Acme.RedisDemo.EntityFrameworkCore.Applications;

[Collection(RedisDemoTestConsts.CollectionDefinitionName)]
public class EfCoreSampleAppServiceTests : SampleAppServiceTests<RedisDemoEntityFrameworkCoreTestModule>
{

}
