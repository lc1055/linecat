using LineCat.Core.Packs;
using LineCat.Identity.Models;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

namespace LineCat.Identity
{
    public abstract class IdentityPackBase<TUser, TKey> : _IocPack where TUser : IdentityUser<TKey> where TKey : IEquatable<TKey>
    {
        public override PackLevel Level => PackLevel.Framework;

        public override IServiceCollection AddServices(IServiceCollection services)
        {
            return services;
        }

        public override void UsePack(WebApplication app)
        {

        }
    }
}
