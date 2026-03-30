using System;
using System.Collections.Generic;
using System.Text;
using Acme.RedisDemo.Localization;
using Volo.Abp.Application.Services;

namespace Acme.RedisDemo;

/* Inherit your application services from this class.
 */
public abstract class RedisDemoAppService : ApplicationService
{
    protected RedisDemoAppService()
    {
        LocalizationResource = typeof(RedisDemoResource);
    }
}
