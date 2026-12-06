using LineCat.Core.Entity;
using LineCat.EFCore;
using LineCat.EFCore.Sqlite;

namespace WebHost.HostDb
{
    public class HostDbContextPack : DbContextPackBase<HostDbContext>
    {
        protected override DatabaseType DatabaseType => DatabaseType.Sqlite;

        protected override void AddDriver(IServiceCollection serviceCollention)
        {
            serviceCollention.AddSingleton<IDbContextOptionsBuilderDriveHandler, SqliteDbContextOptionsBuilderDriveHandler>();
        }

        protected override HostDbContext CreateDbContext(IServiceProvider scopedProvider)
        {
            throw new NotImplementedException();
        }
    }
}
