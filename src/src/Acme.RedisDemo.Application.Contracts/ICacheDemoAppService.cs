using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace Acme.RedisDemo;

public interface ICacheDemoAppService : IApplicationService
{
    Task<string> GetGreetingAsync();
}
