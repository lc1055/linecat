using LineCat.Infrastructure.Reflection;
using LineCat.Infrastructure.Data;

namespace LineCat.Core.Entity;

public static class EntityTypeExtensions
{
    /// <summary>
    /// 检测指定类型是否为<see cref="IEntity{TKey}"/>实体类型
    /// </summary>
    /// <param name="type">要判断的类型</param>
    /// <returns></returns>
    public static bool IsEntityType(this Type type)
    {
        Check.NotNull(type);
        return typeof(IEntity<>).IsGenericAssignableFrom(type) && !type.IsAbstract && !type.IsInterface;
    }
}

