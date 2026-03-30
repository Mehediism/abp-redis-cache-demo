using Microsoft.Extensions.Localization;
using Acme.RedisDemo.Localization;
using Volo.Abp.Ui.Branding;
using Volo.Abp.DependencyInjection;

namespace Acme.RedisDemo.Web;

[Dependency(ReplaceServices = true)]
public class RedisDemoBrandingProvider : DefaultBrandingProvider
{
    private IStringLocalizer<RedisDemoResource> _localizer;

    public RedisDemoBrandingProvider(IStringLocalizer<RedisDemoResource> localizer)
    {
        _localizer = localizer;
    }

    public override string AppName => _localizer["AppName"];
}
