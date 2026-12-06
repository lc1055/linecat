using LineCat.Core.Builder;
using LineCat.Core.Entity;
using LineCat.Core.Options;
using LineCat.Core.Packs;
using LineCat.Infrastructure.Data;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace LineCat.Core;

public static class ServiceExtensions
{
    /// <summary>
    /// 创建LineCat构建器，开始构建LineCat服务
    /// </summary>
    public static LineCatBuilder CreateLineCatBuilder(this IServiceCollection services, Action<LineCatOptions>? optionAction = null)
    {
        Check.NotNull(services);

        //初始化builder的日志容器
        Infrastructure.Data.Singleton<BuilderLogContainer>.Instance = new BuilderLogContainer();

        //初始化builder
        Builder.LineCatBuilder builder = new Builder.LineCatBuilder(services);

        //添加框架核心pack
        builder.AddPack<CorePack>()
            .AddPack<DependencyPack>()
            //.AddPack<EventBusPack>()
            ;

        optionAction?.Invoke(builder.Options);

        return builder;
    }


    /// <summary>
    /// 获取<see cref="IConfiguration"/>配置信息
    /// </summary>
    public static IConfiguration GetConfiguration(this IServiceCollection services)
    {
        return services.GetSingletonInstanceOrNull<IConfiguration>();
    }


    /// <summary>
    /// 获取单例注册服务对象
    /// </summary>
    public static T GetSingletonInstanceOrNull<T>(this IServiceCollection services)
    {
        ServiceDescriptor descriptor = services.FirstOrDefault(d => d.ServiceType == typeof(T) && d.Lifetime == ServiceLifetime.Singleton);

        if (descriptor?.ImplementationInstance != null)
        {
            return (T)descriptor.ImplementationInstance;
        }

        if (descriptor?.ImplementationFactory != null)
        {
            return (T)descriptor.ImplementationFactory.Invoke(null);
        }

        return default;
    }


    /// <summary>
    /// 获取appsettings
    /// </summary>
    public static LineCatOptions GetLineCatOptions(this IServiceProvider provider)
    {
        return provider.GetService<IOptions<LineCatOptions>>()?.Value;
    }

    /// <summary>
    /// 从服务提供者获取 <see cref="IUnitOfWork"/>
    /// </summary>
    /// <param name="provider">服务提供者</param>
    /// <param name="enableTransaction">是否启用事务</param>
    /// <returns></returns>
    public static IUnitOfWork GetUnitOfWork(this IServiceProvider provider, bool enableTransaction = false)
    {
        IUnitOfWork unitOfWork = provider.GetRequiredService<IUnitOfWork>();
        if (enableTransaction)
        {
            unitOfWork.EnableTransaction();
        }

        return unitOfWork;
    }

    /// <summary>
    /// 获取指定实体类型的上下文对象
    /// </summary>
    public static IDbContext GetDbContext<TEntity, TKey>(this IServiceProvider provider) where TEntity : IEntity<TKey>
    {
        IUnitOfWork unitOfWork = provider.GetUnitOfWork();
        return unitOfWork.GetEntityDbContext<TEntity, TKey>();
    }


    /// <summary>
    /// 获取所有模块信息
    /// </summary>
    public static _IocPack[] GetAllPacks(this IServiceProvider provider)
    {
        _IocPack[] packs = provider.GetServices<_IocPack>()
            .OrderBy(m => m.Level)
            .ThenBy(m => m.Order)
            .ThenBy(m => m.GetType().FullName)
            .ToArray();
        return packs;
    }

}