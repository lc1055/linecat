using Microsoft.EntityFrameworkCore;

namespace LineCat.EFCore;

/// <summary>
/// 实体映射接口
/// </summary>
public interface IEntityRegister
{
    /// <summary>
    /// 获取 相关上下文类型，如为null，将使用默认上下文，否则使用指定的上下文类型
    /// </summary>
    Type DbContextType { get; }

    /// <summary>
    /// 获取 相应的实体类型 typeof(TEntity)
    /// </summary>
    Type EntityType { get; }

    /// <summary>
    /// 将当前实体映射对象注册到当前数据访问上下文实体映射配置注册器中
    /// </summary>
    /// <param name="configurations">实体映射配置注册器</param>
    void RegistTo(ModelBuilder modelBuilder);
}