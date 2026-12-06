using LineCat.Infrastructure.Dtos;
using LineCat.Infrastructure.Reflection;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.Infrastructure;

namespace LineCat.Web.Mvc.Filters;

public class ApiResultFilter : IAsyncResultFilter
{
    public async Task OnResultExecutionAsync(ResultExecutingContext context, ResultExecutionDelegate next)
    {
        if (context.HttpContext.WebSockets.IsWebSocketRequest)
        {
            await next();
            return;
        }

        context.Result = WrapResult(context.Result, context.HttpContext.Response.StatusCode);

        await next();
    }

    private static IActionResult WrapResult(IActionResult? result, int responseStatusCode)
    {
        return result switch
        {
            null => SuccessResult(null),
            EmptyResult => SuccessResult(null),
            JsonResult jsonResult => WrapJsonResult(jsonResult, responseStatusCode),
            ObjectResult objectResult => WrapObjectResult(objectResult, responseStatusCode),
            StatusCodeResult statusCodeResult => StatusResult(statusCodeResult.StatusCode),
            IStatusCodeActionResult statusCodeActionResult when statusCodeActionResult.StatusCode.HasValue
                => StatusResult(statusCodeActionResult.StatusCode.Value),
            _ => result
        };
    }

    private static IActionResult WrapJsonResult(JsonResult result, int responseStatusCode)
    {
        var statusCode = result.StatusCode ?? responseStatusCode;
        return ToJsonResult(result.Value, statusCode);
    }

    private static IActionResult WrapObjectResult(ObjectResult result, int responseStatusCode)
    {
        var statusCode = result.StatusCode ?? responseStatusCode;
        return ToJsonResult(result.Value, statusCode, result.DeclaredType);
    }

    private static JsonResult ToJsonResult(object? value, int statusCode, Type? declaredType = null)
    {
        if (value is IApiResult apiResult)
        {
            return new JsonResult(apiResult) { StatusCode = NormalizeHttpStatusCode(statusCode, apiResult.code) };
        }

        if (statusCode >= StatusCodes.Status400BadRequest)
        {
            return StatusResult(statusCode, value);
        }

        if (declaredType == typeof(void) || declaredType == typeof(Task))
        {
            value = null;
        }

        return SuccessResult(value, statusCode);
    }

    private static JsonResult SuccessResult(object? data, int statusCode = StatusCodes.Status200OK)
    {
        var result = new ApiResult(true, data: data);
        return new JsonResult(result) { StatusCode = NormalizeHttpStatusCode(statusCode, result.code) };
    }

    private static JsonResult StatusResult(int statusCode, object? value = null)
    {
        var code = ToAjaxResultType(statusCode);
        var result = new ApiResult
        {
            code = code,
            msg = value as string ?? code.ToDescription(),
            data = value is string ? null : value
        };
        return new JsonResult(result) { StatusCode = NormalizeHttpStatusCode(statusCode, code) };
    }

    private static ApiResultCode ToAjaxResultType(int statusCode)
    {
        return statusCode switch
        {
            StatusCodes.Status401Unauthorized => ApiResultCode.UnAuth,
            StatusCodes.Status403Forbidden => ApiResultCode.Forbidden,
            StatusCodes.Status404NotFound => ApiResultCode.NotFound,
            StatusCodes.Status405MethodNotAllowed => ApiResultCode.UnSupportedMethod,
            StatusCodes.Status415UnsupportedMediaType => ApiResultCode.UnSupportedMideaType,
            StatusCodes.Status423Locked => ApiResultCode.Locked,
            >= StatusCodes.Status400BadRequest => ApiResultCode.Fail,
            _ => ApiResultCode.Success
        };
    }

    private static int NormalizeHttpStatusCode(int statusCode, ApiResultCode code)
    {
        return statusCode == StatusCodes.Status200OK ? (int)code : statusCode;
    }
}
