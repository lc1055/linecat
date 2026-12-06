using LineCat.Core;
using LineCat.Core.Entity;
using LineCat.Core.Options;
using LineCat.Infrastructure.Reflection;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.DependencyInjection.Extensions;
using LineCat.Core.Packs;
using Microsoft.AspNetCore.Builder;

namespace LineCat.EFCore;

public abstract class DbContextPackBase<TDbContext> : _IocPack where TDbContext : DbContext
{
    public override PackLevel Level => PackLevel.Framework;


    protected abstract DatabaseType DatabaseType { get; }


    public override IServiceCollection AddServices(IServiceCollection services)
    {
        services.TryAddScoped(typeof(IRepository<,>), typeof(Repository<,>));
        services.TryAddScoped<IUnitOfWork, UnitOfWork>();
        services.TryAddSingleton<IEntityManager, EntityManager>();

        AddDriver(services);
        Action<IServiceProvider, DbContextOptionsBuilder> optionsAction = (provider, builder) =>
        {
            builder = CreateDbContextOptionsBuilder<TDbContext>(provider, builder);
        };
        services = services.AddDbContext<TDbContext>(optionsAction);

        return services;
    }


    private DbContextOptionsBuilder CreateDbContextOptionsBuilder<_TDbContext>(IServiceProvider provider, DbContextOptionsBuilder builder) where _TDbContext : DbContext
    {
        Type dbContextType = typeof(_TDbContext);
        LineCatOptions lcOptions = provider.GetLineCatOptions();
        LineCatDbContextOptions? dbContextOptions = lcOptions?.GetDbContextOptions(dbContextType);
        if (dbContextOptions == null)
        {
            throw new Exception($"appsettings.json中无法找到数据上下文 {dbContextType.DisplayName()} 的配置信息");
        }

        ILogger logger = provider.GetLogger(this.GetType());
        //启用延迟加载
        if (dbContextOptions.LazyLoadingProxiesEnabled)
        {
            builder = builder.UseLazyLoadingProxies();
            logger.LogDebug($"数据上下文类型 {dbContextType.DisplayName()} 应用延迟加载代理");
        }
        DatabaseType databaseType = dbContextOptions.DatabaseType;

        //处理数据库驱动差异处理
        IDbContextOptionsBuilderDriveHandler driveHandler = provider.GetServices<IDbContextOptionsBuilderDriveHandler>().LastOrDefault(m => m.Type == databaseType);
        if (driveHandler == null)
        {
            var _msg = $"无法解析类型为 {databaseType} 的 {typeof(IDbContextOptionsBuilderDriveHandler).DisplayName()} 实例，是否未在Startup执行AddPack<{databaseType}DefaultDbContextMigrationPack>()";
            throw new Exception(_msg);
        }

        string connectionString = dbContextOptions.ConnectionString;

        //ScopedDictionary scopedDictionary = provider.GetRequiredService<ScopedDictionary>();
        //string key = $"DbConnection_{connectionString}";
        //DbConnection existingDbConnection = scopedDictionary.GetValue<DbConnection>(key);
        //builder = driveHandler.Handle(builder, connectionString, existingDbConnection);
        builder = driveHandler.Handle(builder, connectionString, null);

        ////使用模型缓存
        //DbContextModelCache modelCache = provider.GetService<DbContextModelCache>();
        //IModel model = modelCache?.Get(dbContextType);
        //if (model != null)
        //{
        //    builder = builder.UseModel(model);
        //}

        return builder;
    }

    public override void UsePack(WebApplication app)
    {
        var provider = app.Services;
        LineCatOptions options = provider.GetLineCatOptions();
        LineCatDbContextOptions? contextOptions = options.GetDbContextOptions(typeof(TDbContext));
        if (contextOptions?.DatabaseType != DatabaseType)
        {
            return;
        }

        //ILogger logger = provider.GetLogger(GetType());
        //using (IServiceScope scope = provider.CreateScope())
        //{
        //    TDbContext context = CreateDbContext(scope.ServiceProvider);
        //    if (context != null && contextOptions.AutoMigrationEnabled)
        //    {
        //        context.CheckAndMigration(logger);
        //        DbContextModelCache modelCache = scope.ServiceProvider.GetService<DbContextModelCache>();
        //        modelCache?.Set(context.GetType(), context.Model);
        //    }
        //}

        //初始化种子数据，只初始化当前上下文的种子数据
        //IEntityManager entityManager = provider.GetRequiredService<IEntityManager>();
        //Type[] entityTypes = entityManager.GetEntityRegisters(typeof(TDbContext)).Select(m => m.EntityType).Distinct().ToArray();
        //IEnumerable<ISeedDataInitializer> seedDataInitializers = provider.GetServices<ISeedDataInitializer>()
        //    .Where(m => entityTypes.Contains(m.EntityType)).OrderBy(m => m.Order);
        //foreach (ISeedDataInitializer initializer in seedDataInitializers)
        //{
        //    initializer.Initialize();
        //}

        IsEnabled = true;


        //直接使用osharp DesignTimeDbContextFactoryBase类中的初始化代码
        {
            IEntityManager entityManager = provider.GetRequiredService<IEntityManager>();
            entityManager.Initialize();

            DbContextOptionsBuilder builder = new DbContextOptionsBuilder<TDbContext>();
            builder = CreateDbContextOptionsBuilder<TDbContext>(provider, builder);

            TDbContext context = (TDbContext)ActivatorUtilities.CreateInstance(provider, typeof(TDbContext), builder.Options);
        }
    }

    /// <summary>
    /// 添加数据库驱动
    /// </summary>
    /// <param name="serviceCollention"></param>
    protected abstract void AddDriver(IServiceCollection serviceCollention);

    /// <summary>
    /// 创建数据上下文实例
    /// </summary>
    /// <param name="scopedProvider">服务提供者</param>
    /// <returns></returns>
    protected abstract TDbContext CreateDbContext(IServiceProvider scopedProvider);
}