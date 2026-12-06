using LineCat.Core.Exceptions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace LineCat.Web.GlobalException;

/// <summary>
/// 全局异常兜底中间件。
/// <para>
/// 捕获 <see cref="ApiExceptionFilter"/> 无法触及的中间件层异常（认证、路由、自定义中间件等），
/// 直接写入 JSON 响应，格式与 <see cref="ApiExceptionFilter"/> + ApiResultFilter 保持一致。
/// </para>
/// <para>
/// 注册位置：应在 <c>UseRouting</c>、<c>UseAuthentication</c> 等中间件之前调用
/// <see cref="ApiExceptionMiddlewareExtensions.UseApiExceptionMiddleware"/>。
/// </para>
/// </summary>
public class ApiExceptionMiddleware
{
    // 与 Newtonsoft 默认配置对齐：属性名原样输出，忽略 null 字段
    private static readonly JsonSerializerOptions _jsonOptions = new()
    {
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        PropertyNamingPolicy = null
    };

    private readonly RequestDelegate _next;
    private readonly IHostEnvironment _env;
    private readonly ILogger<ApiExceptionMiddleware> _logger;
    private readonly IOptions<ApiExceptionOptions> _options;

    public ApiExceptionMiddleware(
        RequestDelegate next,
        IHostEnvironment env,
        ILogger<ApiExceptionMiddleware> logger,
        IOptions<ApiExceptionOptions> options)
    {
        _next = next;
        _env = env;
        _logger = logger;
        _options = options;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            // 响应已开始输出 或 WebSocket 连接，无法再修改响应头，直接重新抛出
            if (context.Response.HasStarted || context.WebSockets.IsWebSocketRequest)
            {
                throw;
            }

            if (ex is not ExceptionBase)
            {
                _logger.LogError(ex, "管道中间件捕获异常：{Method} {Path}",
                    context.Request.Method, context.Request.Path);
            }

            var exposeDetails = _options.Value.ExposeDetails ?? _env.IsDevelopment();
            var (statusCode, result) = ExceptionResultHelper.Build(ex, exposeDetails);

            var statusFilePath = $@"{_env.ContentRootPath}/wwwroot/errorpage/{statusCode}.html";
            if (!File.Exists(statusFilePath))
            {
                statusFilePath = $@"{_env.ContentRootPath}/wwwroot/errorpage/500.html";
            }

            if (!context.Request.UseJson() && File.Exists(statusFilePath))
            {
                context.Response.StatusCode = statusCode;
                context.Response.ContentType = "text/html";
                await context.Response.SendFileAsync(statusFilePath);
            }
            else
            {
                context.Response.Clear();
                context.Response.StatusCode = statusCode;
                context.Response.ContentType = "application/json; charset=utf-8";

                var json = JsonSerializer.Serialize(result, _jsonOptions);
                await context.Response.WriteAsync(json, Encoding.UTF8);
            }
        }
    }
}

public static class ApiExceptionMiddlewareExtensions
{
    /// <summary>
    /// 注册全局异常兜底中间件，建议在所有其他中间件之前调用。
    /// </summary>
    public static IApplicationBuilder UseApiExceptionMiddleware(this IApplicationBuilder app)
        => app.UseMiddleware<ApiExceptionMiddleware>();
}
