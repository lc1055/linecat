using LineCat.Infrastructure.Dtos;

namespace LineCat.Web.Mvc;

public class _ApiController : Microsoft.AspNetCore.Mvc.ControllerBase
{
    /// <summary>
    /// 返回成功
    /// </summary>
    public ApiResult ApiSuccess(string? msg = null, object? data = null)
    {
        var r = new ApiResult();
        r.Success(msg, data);
        return r;
    }

    /// <summary>
    /// 返回失败
    /// </summary>
    public ApiResult ApiFail(string? msg = null, object? data = null)
    {
        var r = new ApiResult();
        r.Fail(msg, data);
        return r;
    }
}

