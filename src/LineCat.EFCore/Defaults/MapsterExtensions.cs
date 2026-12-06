
using LineCat.Core.Entity;
using Mapster;

namespace LineCat.EFCore.Defaults
{
    public static class MapsterExtensions
    {
        private static TypeAdapterConfig AdapterConfig()
        {
            TypeAdapterConfig currentConfig = TypeAdapterConfig.GlobalSettings;
            if (currentConfig == null)
            {
                currentConfig = new TypeAdapterConfig();
            }

            currentConfig.Default.NameMatchingStrategy(NameMatchingStrategy.IgnoreCase);
            currentConfig.Default.IgnoreMember((model, side) =>
            {
                //忽略实体基类里的字段
                if (model.Name.Equals(nameof(IEntity<string>.Id)))
                {
                    return false;
                }
                var EntityBasePropNames = typeof(EntityBase<>).GetProperties().Select(p => p.Name);
                return EntityBasePropNames.Contains(model.Name);
            });
            return currentConfig;
        }


        public static TDestination AdaptTo<TSource, TDestination>(this TSource source, TDestination destination)
        {
            TypeAdapterConfig currentConfig = AdapterConfig();
            var dest = source.Adapt(destination, currentConfig);
            return dest;
        }

        public static TDestination AdaptTo<TDestination>(this object? source)
        {
            TypeAdapterConfig currentConfig = AdapterConfig();
            var dest = source.Adapt<TDestination>(currentConfig);
            return dest;
        }
    }
}
