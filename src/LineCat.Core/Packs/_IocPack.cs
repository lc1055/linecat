using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

namespace LineCat.Core.Packs;

public abstract class _IocPack
{
    public virtual PackLevel Level => PackLevel.Business;

    public virtual int Order => 0;

    public bool IsEnabled { get; protected set; }

    /// <summary>
    /// 注入服务
    /// </summary>
    /// <param name="services">依赖注入服务容器</param>
    /// <returns></returns>
    public virtual IServiceCollection AddServices(IServiceCollection services)
    {
        return services;
    }

    /// <summary>
    /// 使用服务
    /// </summary>
    /// <param name="provider">服务提供者</param>
    public virtual void UsePack(WebApplication app)
    {
        IsEnabled = true;
    }
}