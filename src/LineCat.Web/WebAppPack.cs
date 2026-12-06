using LineCat.Core.Packs;
using LineCat.Core.Threading;
using LineCat.Web.Mvc.Filters;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

namespace LineCat.Web
{
    public class WebAppPack : _IocPack
    {
        public override PackLevel Level => PackLevel.Application;

        public override IServiceCollection AddServices(IServiceCollection services)
        {
            services.AddHttpContextAccessor();

            services.AddScoped<UnitOfWorkImpl>();
            services.AddTransient<UnitOfWorkAttribute>();
            services.Replace<ICancellationTokenProvider, HttpContextCancellationTokenProvider>(ServiceLifetime.Singleton);

            services.AddScoped<EmailService, EmailServiceImpl>();

            return services;
        }

        public override void UsePack(WebApplication app)
        {
            base.UsePack(app);
        }
    }
}
