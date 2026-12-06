using LineCat.Core.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.DependencyInjection;
using System.Data.Common;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace LineCat.EFCore.Sqlite;

public class SqliteDbContextOptionsBuilderDriveHandler : IDbContextOptionsBuilderDriveHandler
{
    private readonly ILogger _logger;

    /// <summary>
    /// 初始化一个<see cref="SqliteDbContextOptionsBuilderDriveHandler"/>类型的新实例
    /// </summary>
    public SqliteDbContextOptionsBuilderDriveHandler(IServiceProvider provider)
    {
        _logger = provider.GetLogger(this);
    }

    public DatabaseType Type => DatabaseType.Sqlite;

    public DbContextOptionsBuilder Handle(DbContextOptionsBuilder builder, string connectionString, DbConnection? existingConnection = null)
    {
        //DbContextOptionsBuilderAction(builder);
        Action<SqliteDbContextOptionsBuilder> action = null;
        //if (ServiceExtensions.MigrationAssemblyName != null)
        //{
        //    action = b =>
        //    {
        //        b.MigrationsAssembly(ServiceExtensions.MigrationAssemblyName);
        //        SqliteDbContextOptionsBuilderAction(b);
        //    };
        //}

        if (existingConnection == null)
        {
            _logger.LogDebug($"使用新连接“{connectionString}”应用Sqlite数据库");
            builder.UseSqlite(connectionString, action);
        }
        else
        {
            _logger.LogDebug($"使用已存在的连接“{existingConnection.ConnectionString}”应用Sqlite数据库");
            builder.UseSqlite(existingConnection, action);
        }

        //ServiceExtensions.MigrationAssemblyName = null;
        return builder;
    }
}
