using LineCat.Infrastructure.Dtos;
using LineCat.Infrastructure.Reflection;
using Microsoft.AspNetCore.Http;

namespace LineCat.Core.Exceptions;

/// <summary>
/// 异常 → 统一 JSON 响应的共享构建逻辑，供 <see cref="ApiExceptionFilter"/> 和
/// <see cref="G3D.Web.Middlewares.ApiExceptionMiddleware"/> 复用。
/// </summary>
internal static class ExceptionResultHelper
{
    /// <summary>
    /// 将异常转换为 (HTTP状态码, ApiResult) 元组。
    /// </summary>
    /// <param name="ex">捕获的异常。</param>
    /// <param name="exposeDetails">是否将异常类型、堆栈等调试信息写入 data 字段。</param>
    public static (int httpStatusCode, ApiResult result) Build(Exception ex, bool exposeDetails)
    {
        int statusCode;
        ApiResultCode code;
        string msg;
        object? data = null;

        if (ex is ExceptionBase bex)
        {
            // 业务异常：StatusCode 由 HttpException 子类在构造时注入
            statusCode = bex.StatusCode;
            code = ToApiResultCode(statusCode);
            msg = bex.ErrorMessage?.ToString() ?? bex.Message;
            if (exposeDetails)
                data = BuildDetail(ex);
        }
        else
        {
            // 未预期的系统异常
            statusCode = StatusCodes.Status500InternalServerError;
            code = ApiResultCode.ServerError;
            msg = exposeDetails
                ? ex.Message
                : ApiResultCode.ServerError.ToDescription();
            if (exposeDetails)
                data = BuildDetail(ex);
        }

        return (statusCode, new ApiResult { code = code, msg = msg, data = data });
    }

    private static object BuildDetail(Exception ex) => new
    {
        type = ex.GetType().FullName,
        detail = ex.Message,
        stack = ex.StackTrace,
        inner = ex.InnerException?.Message
    };

    /// <summary>
    /// HTTP 状态码 → <see cref="ApiResultCode"/> 映射（与 ApiResultFilter 保持一致）。
    /// </summary>
    internal static ApiResultCode ToApiResultCode(int statusCode) => statusCode switch
    {
        StatusCodes.Status400BadRequest => ApiResultCode.Fail,
        StatusCodes.Status401Unauthorized => ApiResultCode.UnAuth,
        StatusCodes.Status403Forbidden => ApiResultCode.Forbidden,
        StatusCodes.Status404NotFound => ApiResultCode.NotFound,
        StatusCodes.Status405MethodNotAllowed => ApiResultCode.UnSupportedMethod,
        StatusCodes.Status415UnsupportedMediaType => ApiResultCode.UnSupportedMideaType,
        StatusCodes.Status423Locked => ApiResultCode.Locked,
        >= StatusCodes.Status500InternalServerError => ApiResultCode.ServerError,
        _ => ApiResultCode.Success
    };
}