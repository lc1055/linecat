using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System.Data.Common;

namespace LineCat.EFCore.MySql;

/// <summary>
/// MySql<see cref="DbContextOptionsBuilder"/>数据库驱动差异处理器
/// </summary>
public class MySqlDbContextOptionsBuilderDriveHandler : IDbContextOptionsBuilderDriveHandler
{
    private readonly ILogger _logger;
    private readonly ServerVersion _serverVersion;

    /// <summary>
    /// 初始化一个<see cref="MySqlDbContextOptionsBuilderDriveHandler"/>类型的新实例
    /// </summary>
    public MySqlDbContextOptionsBuilderDriveHandler(IServiceProvider provider)
    {
        _logger = provider.GetLogger(this);
        _serverVersion = provider.GetService<MySqlServerVersion>() ?? MySqlServerVersion.LatestSupportedServerVersion;
    }

    /// <summary>
    /// 获取 数据库类型名称，如 SQLSERVER，MYSQL，SQLITE等
    /// </summary>
    public LineCat.Core.Entity.DatabaseType Type { get; } = LineCat.Core.Entity.DatabaseType.MySql;

    /// <summary>
    /// 处理<see cref="DbContextOptionsBuilder"/>驱动差异
    /// </summary>
    /// <param name="builder">创建器</param>
    /// <param name="connectionString">连接字符串</param>
    /// <param name="existingConnection">已存在的连接对象</param>
    /// <returns></returns>
    public virtual DbContextOptionsBuilder Handle(DbContextOptionsBuilder builder, string connectionString, DbConnection? existingConnection = null)
    {
        DbContextOptionsBuilderAction(builder);
        Action<MySqlDbContextOptionsBuilder> action = null;
        //if (ServiceExtensions.MigrationAssemblyName != null)
        //{
        //    action = _builder =>
        //    {
        //        _builder.MigrationsAssembly(ServiceExtensions.MigrationAssemblyName);
        //        MySqlDbContextOptionsBuilderAction(_builder);
        //    };
        //}

        if (existingConnection == null)
        {
            _logger.LogDebug($"使用新连接“{connectionString}”应用MySql数据库");
            builder.UseMySql(connectionString, _serverVersion, action);
        }
        else
        {
            _logger.LogDebug($"使用已存在的连接“{existingConnection.ConnectionString}”应用MySql数据库");
            builder.UseMySql(existingConnection, _serverVersion, action);
        }

        //ServiceExtensions.MigrationAssemblyName = null;
        return builder;
    }

    /// <summary>
    /// 重写以实现<see cref="MySqlDbContextOptionsBuilder"/>的自定义行为
    /// </summary>
    protected virtual void  MySqlDbContextOptionsBuilderAction(MySqlDbContextOptionsBuilder options)
    { }

    /// <summary>
    /// 重写以实现<see cref="DbContextOptionsBuilder"/>的自定义行为
    /// </summary>
    protected virtual void DbContextOptionsBuilderAction(DbContextOptionsBuilder builder)
    { }
}
