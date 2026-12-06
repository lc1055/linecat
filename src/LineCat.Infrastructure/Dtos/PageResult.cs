
namespace LineCat.Infrastructure.Dtos;


public abstract class Paging
{
    /// <summary>
    /// 当前页标
    /// </summary>
    public int PageIndex { get; set; } = 1;
    /// <summary>
    /// 每页大小
    /// </summary>
    public int PageSize { set; get; } = 20;
    /// <summary>
    /// 数据总数
    /// </summary>
    public int Total { get; set; } = 0;
    /// <summary>
    /// 分几页
    /// </summary>
    public int PageCount
    {
        get
        {
            if (PageSize == 0)
                return 0;

            return Total % PageSize == 0 ? (Total / PageSize) : (Total / PageSize + 1);
        }
    }
}

public class PageResult<T> : Paging
{
    /// <summary>
    /// 返回数据
    /// </summary>
    public List<T> Data { get; set; } = new List<T>();
}

public class PageResult : Paging
{
    /// <summary>
    /// 返回数据
    /// </summary>
    public object? Data { get; set; }
}

