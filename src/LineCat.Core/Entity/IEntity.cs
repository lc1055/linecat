
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace LineCat.Core.Entity;

public interface IEntity<TKey>
{
    TKey Id { get; set; }
}

/// <summary>
/// 定义创建时间
/// </summary>
public interface ICreatedDate
{
    /// <summary>
    /// 获取或设置 创建时间
    /// </summary>
    [DisplayName("创建时间")]
    DateTime CreatedDate { get; set; }
}

/// <summary>
/// 定义删除时间
/// </summary>
public interface IDeletedDate
{
    [Display(Name = "删除时间")]
    public DateTime? DeletedDate { get; set; }
}

/// <summary>
/// 定义修改时间
/// </summary>
public interface IUpdatedDate
{
    [Display(Name = "最后修改时间")]
    public DateTime? UpdatedDate { get; set; }
}

/// <summary>
/// 定义修改时间
/// </summary>
public interface ISortNum
{
    [Display(Name = "排序号")]
    public string? SortNum { get; set; }
}
