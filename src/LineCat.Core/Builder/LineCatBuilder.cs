using LineCat.Core.Options;
using LineCat.Infrastructure.Reflection;
using LineCat.Utility.Collections;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using LineCat.Core.Packs;

namespace LineCat.Core.Builder;

public class LineCatBuilder
{
    private readonly List<_IocPack> _source;
    private List<_IocPack> _packs;

    public LineCatBuilder(IServiceCollection services)
    {
        Services = services;
        _source = GetAllPacks(services);
        _packs = new List<_IocPack>();

        IConfiguration configuration = services.GetConfiguration();
        if (configuration == null)
        {
            IConfigurationBuilder configurationBuilder = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory());
            if (File.Exists("appsettings.json"))
            {
                configurationBuilder.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
            }

            if (File.Exists("appsettings.Development.json"))
            {
                configurationBuilder.AddJsonFile("appsettings.Development.json", optional: true, reloadOnChange: true);
            }
            configuration = configurationBuilder.Build();
            services.AddSingleton<IConfiguration>(configuration);
        }

        if (configuration != null)
        {
            Infrastructure.Data.Singleton<IConfiguration>.Instance = configuration;
            Infrastructure.Data.Singleton<Utility.Conf.AppSettings>.Instance = new Utility.Conf.AppSettings();


            LineCatOptions options = new LineCatOptions();
            configuration.Bind("LineCat", options);
            Options = options;
        }


        //        if (!services.AnyServiceType(typeof(ILoggerFactory)))
        //        {
        //            services.AddLogging(opts =>
        //            {
        //#if DEBUG
        //                opts.SetMinimumLevel(LogLevel.Debug);
        //#else
        //                opts.SetMinimumLevel(LogLevel.Information);
        //#endif
        //            });
        //        }
    }

    /// <summary>
    /// 获取 服务集合
    /// </summary>
    public IServiceCollection Services { get; }

    /// <summary>
    /// 获取 加载的模块集合
    /// </summary>
    public IEnumerable<_IocPack> Packs => _packs;

    /// <summary>
    /// 获取 LineCat选项配置
    /// </summary>
    public LineCatOptions Options { get; }




    private static List<_IocPack> GetAllPacks(IServiceCollection services)
    {
        //需要排除已经被继承的Pack实类
        Type[] types = AssemblyManager.FindTypesByBase<_IocPack>();
        Type[] packTypes = types.Select(m => m.BaseType).Where(m => m != null && !m.IsAbstract).ToArray();
        packTypes = types.Except(packTypes).ToArray();

        return packTypes.Select(m => (_IocPack)Activator.CreateInstance(m))
            .OrderBy(m => m.Level).ThenBy(m => m.Order).ThenBy(m => m.GetType().FullName).ToList();
    }




    /// <summary>
    /// 添加指定模块
    /// </summary>
    /// <typeparam name="TPack">要添加的模块类型</typeparam>
    public LineCatBuilder AddPack<TPack>() where TPack : _IocPack
    {
        Type type = typeof(TPack);
        return AddPack(type);
    }

    private LineCatBuilder AddPack(Type type)
    {
        if (!type.IsBaseOn(typeof(_IocPack)))
        {
            throw new Exception($"要加载的Pack类型“{type}”不派生于基类 OsharpPack");
        }

        if (_packs.Any(m => m.GetType() == type))
        {
            return this;
        }

        _IocPack[] tmpPacks = new _IocPack[_packs.Count];
        _packs.CopyTo(tmpPacks);
        _IocPack pack = _source.FirstOrDefault(m => m.GetType() == type);
        if (pack == null)
        {
            throw new Exception($"类型为“{type.FullName}”的模块实例无法找到");
        }
        _packs.AddIfNotExist(pack);

        //// 添加依赖模块
        //Type[] dependTypes = pack.GetDependPackTypes();
        //foreach (Type dependType in dependTypes)
        //{
        //    IocService dependPack = _source.Find(m => m.GetType() == dependType);
        //    if (dependPack == null)
        //    {
        //        throw new OsharpException($"加载模块{pack.GetType().FullName}时无法找到依赖模块{dependType.FullName}");
        //    }
        //    _packs.AddIfNotExist(dependPack);
        //}

        // 先按“级别”排序，后按“顺序”排序
        _packs = _packs.OrderBy(m => m.Level).ThenBy(m => m.Order).ToList();

        // 由于在构建框架时，日志组件还未注入，所以这里先把日志保存在日志容器中
        var container = Infrastructure.Data.Singleton<BuilderLogContainer>.Instance;
        string logName = typeof(LineCatBuilder).FullName ?? "LineCat.Core.Builder.LineCatBuilder";
        tmpPacks = _packs.Except(tmpPacks).ToArray();
        foreach (_IocPack tmpPack in tmpPacks)
        {
            Type packType = tmpPack.GetType();
            string packName = packType.GetDescription();

            container?.AddInfo($"开始添加模块 “{packName} ({packType.Name})” 的服务", logName);

            ServiceDescriptor[] tmp = Services.ToArray();
            AddPackToService(Services, tmpPack);

            var list = Services.Except(tmp);
            foreach (ServiceDescriptor desc in list)
            {
                string lifetimeType = desc.Lifetime == ServiceLifetime.Singleton ? "单例" : desc.Lifetime == ServiceLifetime.Scoped ? "作用域" : "瞬时";

                if (desc.ImplementationType != null)
                {
                    container?.AddDebug($"添加服务，{lifetimeType}，{desc.ServiceType.FullName} -> {desc.ImplementationType.FullName}", logName);
                    continue;
                }
                if (desc.ImplementationInstance != null)
                {
                    container?.AddDebug($"添加服务，{lifetimeType}，{desc.ServiceType.FullName} -> {desc.ImplementationInstance.GetType()}", logName);
                }
            }
            container?.AddInfo($"模块 “{packName} ({packType.Name})” 添加完毕，包含 {Services.Count - tmp.Length} 个服务\n", logName);
        }

        return this;
    }


    private static IServiceCollection AddPackToService(IServiceCollection services, _IocPack pack)
    {
        Type type = pack.GetType();
        Type serviceType = typeof(_IocPack);

        if (type.BaseType?.IsAbstract == false)
        {
            // 移除多重继承的模块
            ServiceDescriptor[] descriptors = services.Where(m =>
                m.Lifetime == ServiceLifetime.Singleton && m.ServiceType == serviceType
                && m.ImplementationInstance?.GetType() == type.BaseType).ToArray();
            foreach (var descriptor in descriptors)
            {
                services.Remove(descriptor);
            }
        }

        if (!services.Any(m => m.Lifetime == ServiceLifetime.Singleton && m.ServiceType == serviceType && m.ImplementationInstance?.GetType() == type))
        {
            services.AddSingleton(typeof(_IocPack), pack);

            pack.AddServices(services);
        }

        return services;
    }

}

