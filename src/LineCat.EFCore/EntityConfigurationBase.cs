using LineCat.Core.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LineCat.EFCore
{
    public abstract class EntityTypeConfigurationBase<TEntity, TKey> : IEntityTypeConfiguration<TEntity>, IEntityRegister where TEntity : class, IEntity<TKey>
    {
        public abstract Type DbContextType { get; }

        public Type EntityType => typeof(TEntity);

        /// <summary>
        /// 将当前实体映射对象注册到当前数据访问上下文实体映射配置中
        /// </summary>
        /// <param name="modelBuilder"></param>
        public void RegistTo(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(this);
        }

        public abstract void Configure(EntityTypeBuilder<TEntity> builder);
    }
}
