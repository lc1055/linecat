using Microsoft.EntityFrameworkCore;

namespace LineCat.EFCore.Defaults
{
    public class DefaultDbContext : DbContextBase
    {
        public DefaultDbContext(DbContextOptions<DefaultDbContext> options, IServiceProvider services) : base(options, services)
        {

        }
    }
}
