using LineCat.Core.Entity;
using LineCat.EFCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace WebHost.HostDb
{
    public class ConfigModel : EntityBase<string>
    {
        public string ConfName { get; set; } = "";

        public string? ConfValue { get; set; }
    }

    public class ConfigModelConfiguration : EntityTypeConfigurationBase<ConfigModel, string>
    {
        public override Type DbContextType => typeof(HostDbContext);

        public override void Configure(EntityTypeBuilder<ConfigModel> builder)
        {
            builder.Property(t => t.Id).HasMaxLength(32);
        }
    }

}
