using LineCat.Core.Dependency;
using LineCat.Core.Entity;

namespace WebHost.HostDb
{
    public interface IConfigService : IScopeDependency
    {
        IQueryable<ConfigModel> ConfigModels { get; }
    }


    public class ConfigService : IConfigService
    {
        IServiceProvider _serviceProvider;

        public ConfigService(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        public IRepository<ConfigModel, string> ConfigModelRepository => _serviceProvider.GetService<IRepository<ConfigModel, string>>();

        public IQueryable<ConfigModel> ConfigModels => ConfigModelRepository.QueryAsNoTracking();
    }
}
