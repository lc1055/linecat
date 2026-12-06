using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using LineCat.Infrastructure.Reflection;

namespace LineCat.Core.Entity;

public abstract class EntityBase<TKey> : IEntity<TKey>
{
    /// <summary>
    /// 获取或设置 实体唯一标识，主键
    /// </summary>
    [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public TKey Id { get; set; }

    ///// <summary>
    ///// 获取或设置 版本控制标识，用于处理并发
    ///// </summary>
    //[ConcurrencyCheck]
    //[Timestamp]
    //public byte[] Timestamp { get; set; }


    /// <summary>
    /// 实体ID是否相等
    /// </summary>
    public static bool IsKeyEqual(TKey id1, TKey id2)
    {
        if (id1 == null && id2 == null)
        {
            return true;
        }
        if (id1 == null || id2 == null)
        {
            return false;
        }

        Type type = typeof(TKey);
        if (type.IsDeriveClassFrom(typeof(IEquatable<TKey>)))
        {
            return id1.Equals(id2);
        }
        return Equals(id1, id2);
    }

}


/// <summary>
/// 带有创建人的实体基类
/// </summary>
/// <typeparam name="TKey"></typeparam>
/// <typeparam name="TUserKey"></typeparam>
public class EntityBaseCreator<TKey, TUserKey> : EntityBase<TKey>, ICreatedDate
{
    [Display(Name = "创建人id")]
    public TUserKey CreatedUserId { get; set; }
    [Display(Name = "创建人名称"), StringLength(50), DefaultValue("")]
    public string CreatedUserName { get; set; } = "";
    [Display(Name = "创建时间")]
    public DateTime CreatedDate { get; set; }
}

/// <summary>
/// 带有创建和更新人的实体基类
/// </summary>
/// <typeparam name="TKey"></typeparam>
/// <typeparam name="TUserKey"></typeparam>
public class EntityBaseUpdater<TKey, TUserKey> : EntityBaseCreator<TKey, TUserKey>, IUpdatedDate
{
    [Display(Name = "最后修改人id")]
    public TUserKey UpdatedUserId { get; set; }
    [Display(Name = "最后修改人名称"), StringLength(50), DefaultValue("")]
    public string? UpdatedUserName { get; set; } = "";
    [Display(Name = "最后修改时间")]
    public DateTime? UpdatedDate { get; set; }
}

/// <summary>
/// 带有创建和删除人的实体基类
/// </summary>
/// <typeparam name="TKey"></typeparam>
/// <typeparam name="TUserKey"></typeparam>
public class EntityBaseDeleter<TKey, TUserKey> : EntityBaseCreator<TKey, TUserKey>, IDeletedDate
{
    [Display(Name = "删除人id")]
    public TUserKey DeletedUserId { get; set; }
    [Display(Name = "删除人名称"), StringLength(50), DefaultValue("")]
    public string? DeletedUserName { get; set; } = "";
    [Display(Name = "删除时间")]
    public DateTime? DeletedDate { get; set; }
}

/// <summary>
/// 带有增删改用户的实体基类
/// </summary>
/// <typeparam name="TKey"></typeparam>
/// <typeparam name="TUserKey"></typeparam>
public class EntityBaseOperator<TKey, TUserKey> : EntityBaseDeleter<TKey, TUserKey>, IUpdatedDate
{
    [Display(Name = "最后修改人id")]
    public TUserKey UpdatedUserId { get; set; }
    [Display(Name = "最后修改人名称"), StringLength(50), DefaultValue("")]
    public string? UpdatedUserName { get; set; } = "";
    [Display(Name = "最后修改时间")]
    public DateTime? UpdatedDate { get; set; }
}

