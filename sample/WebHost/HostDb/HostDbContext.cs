using Microsoft.EntityFrameworkCore;

namespace WebHost.HostDb
{
    public class HostDbContext : LineCat.EFCore.DbContextBase
    {
        public HostDbContext(DbContextOptions<HostDbContext> options, IServiceProvider serviceProvider) : base(options, serviceProvider)
        {
        }
    }
}
