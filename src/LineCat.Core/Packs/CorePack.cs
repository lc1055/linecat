using LineCat.Core.Options;
using LineCat.Core.Threading;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;

namespace LineCat.Core.Packs
{
    internal class CorePack : _IocPack
    {
        public override PackLevel Level => PackLevel.Core;

        public override IServiceCollection AddServices(IServiceCollection services)
        {
            services.TryAddSingleton<IConfigureOptions<LineCatOptions>, LineCatOptionsSetup>(); //构建linecat配置
            services.TryAddSingleton<ICancellationTokenProvider, NoneCancellationTokenProvider>();
            //services.TryAddSingleton<ICacheService, CacheService>();

            return services;
        }
    }
}
