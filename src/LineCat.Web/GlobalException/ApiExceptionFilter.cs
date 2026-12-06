using LineCat.Core.Exceptions;
using LineCat.Web.Mvc.Filters;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace LineCat.Web.GlobalException;

/// <summary>
/// 全局 MVC 异常过滤器。
/// <para>
/// 拦截 Controller / Action 抛出的所有异常，将其转换为统一 JSON 格式，
/// 转换结果随即流经 <see cref="ApiResultFilter"/> 完成最终包裹。
/// </para>
/// </summary>
public class ApiExceptionFilter : IAsyncExceptionFilter
{
    private readonly IHostEnvironment _env;
    private readonly ILogger<ApiExceptionFilter> _logger;
    private readonly IOptions<ApiExceptionOptions> _options;

    public ApiExceptionFilter(
        IHostEnvironment env,
        ILogger<ApiExceptionFilter> logger,
        IOptions<ApiExceptionOptions> options)
    {
        _env = env;
        _logger = logger;
        _options = options;
    }

    public async Task OnExceptionAsync(ExceptionContext context)
    {
        var ex = context.Exception;

        // 非业务异常才记录日志（业务异常如 NotFoundException 属正常流程）
        if (ex is not ExceptionBase)
        {
            _logger.LogError(ex, "过滤器捕获异常：{Method} {Path}",
                context.HttpContext.Request.Method,
                context.HttpContext.Request.Path);
        }

        var exposeDetails = _options.Value.ExposeDetails ?? _env.IsDevelopment();
        var (statusCode, result) = ExceptionResultHelper.Build(ex, exposeDetails);

        var statusFilePath = $@"{_env.ContentRootPath}/wwwroot/errorpage/{statusCode}.html";
        if (!File.Exists(statusFilePath))
        {
            statusFilePath = $@"{_env.ContentRootPath}/wwwroot/errorpage/500.html";
        }

        var ctx = context.HttpContext;
        if (!ctx.Request.UseJson() && File.Exists(statusFilePath))
        {
            ctx.Response.StatusCode = statusCode;
            ctx.Response.ContentType = "text/html";
            await ctx.Response.SendFileAsync(statusFilePath);
        }
        else
        {
            //ctx.Response.ContentType = "application/json";
            //ctx.Response.StatusCode = 500;
            //var json = "{ \"code\" = 500, \"msg\" = \"服务器内部错误\" }";
            //await ctx.Response.WriteAsync(json);


            // 将结果设为 ObjectResult，ApiResultFilter 会识别其中的 IApiResult 并透传
            context.Result = new ObjectResult(result) { StatusCode = statusCode };
            context.ExceptionHandled = true;
        }

        return;
    }
}
