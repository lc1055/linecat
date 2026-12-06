using LineCat.Infrastructure.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace LineCat.Web.Mvc;

public class _MvcController : Microsoft.AspNetCore.Mvc.Controller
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
        HttpContext.Response.StatusCode = 400;
        var r = new ApiResult();
        r.Fail(msg, data);
        return r;
    }

    /// <summary>
    /// 数据不存在
    /// </summary>
    public ApiResult DataNotFound(string? msg = null, object? data = null)
    {
        HttpContext.Response.StatusCode = 404;
        var r = new ApiResult();
        r.NotFound(msg, data);
        return r;
    }

    public IActionResult Html(string html)
    {
        return Content(html, "text/html", System.Text.Encoding.UTF8);
    }

    public IActionResult PageFail(string msg)
    {
        ViewBag.Msg = msg;
        HttpContext.Response.StatusCode = 400;
        return View("400");
    }
    public IActionResult PageNotFound(string msg)
    {
        ViewBag.Msg = msg;
        HttpContext.Response.StatusCode = 404;
        return View("404");
    }
    public IActionResult PageDenied(string msg)
    {
        ViewBag.Msg = msg;
        HttpContext.Response.StatusCode = 403;
        return View("403");
    }

    #region Exceptions

    [NonAction]
    protected Core.Exceptions.BadRequestException BadRequestException(string msg)
    {
        return new Core.Exceptions.BadRequestException(msg);
    }

    [NonAction]
    protected Core.Exceptions.UnauthorizedException UnauthorizedException(string msg)
    {
        return new Core.Exceptions.UnauthorizedException(msg);
    }

    [NonAction]
    protected Core.Exceptions.ForbiddenException ForbiddenException(string msg)
    {
        return new Core.Exceptions.ForbiddenException(msg);
    }

    [NonAction]
    protected Core.Exceptions.NotFoundException NotFoundException(string msg)
    {
        return new Core.Exceptions.NotFoundException(msg);
    }

    #endregion
}
