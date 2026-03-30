using Microsoft.AspNetCore.Builder;
using Acme.RedisDemo;
using Volo.Abp.AspNetCore.TestBase;

var builder = WebApplication.CreateBuilder();

builder.Environment.ContentRootPath = GetWebProjectContentRootPathHelper.Get("Acme.RedisDemo.Web.csproj");
await builder.RunAbpModuleAsync<RedisDemoWebTestModule>(applicationName: "Acme.RedisDemo.Web" );

public partial class Program
{
}
