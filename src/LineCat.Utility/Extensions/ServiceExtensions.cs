using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using LineCat.Infrastructure.Data;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Microsoft.Extensions.DependencyInjection;

public static class ServiceExtensions
{

    /// <summary>
    /// 替换服务
    /// </summary>
    public static IServiceCollection Replace<TService, TImplement>(this IServiceCollection services, ServiceLifetime lifetime)
    {
        ServiceDescriptor descriptor = new ServiceDescriptor(typeof(TService), typeof(TImplement), lifetime);
        services.Replace(descriptor);
        return services;
    }


    #region log

    /// <summary>
    /// 获取指定类型的日志对象
    /// </summary>
    /// <typeparam name="T">非静态强类型</typeparam>
    /// <returns>日志对象</returns>
    public static ILogger<T> GetLogger<T>(this IServiceProvider provider)
    {
        ILoggerFactory factory = provider.GetRequiredService<ILoggerFactory>();
        return factory.CreateLogger<T>();
    }

    /// <summary>
    /// 获取指定名称的日志对象
    /// </summary>
    public static ILogger GetLogger(this IServiceProvider provider, string category)
    {
        ILoggerFactory factory = provider.GetRequiredService<ILoggerFactory>();
        return factory.CreateLogger(category);
    }

    /// <summary>
    /// 获取指定类型的日志对象
    /// </summary>
    /// <param name="provider"></param>
    /// <param name="type">指定类型</param>
    /// <returns>日志对象</returns>
    public static ILogger GetLogger(this IServiceProvider provider, Type type)
    {
        Check.NotNull(type);
        ILoggerFactory factory = provider.GetRequiredService<ILoggerFactory>();
        return factory.CreateLogger(type);
    }


    /// <summary>
    /// 获取指定对象类型的日志对象
    /// </summary>
    /// <param name="provider"></param>
    /// <param name="instance">要获取日志的类型对象，一般指当前类，即this</param>
    public static ILogger GetLogger(this IServiceProvider provider, object instance)
    {
        Check.NotNull(instance);
        var typ = instance.GetType();
        return GetLogger(provider, typ);
    }

    #endregion

}