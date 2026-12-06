
namespace LineCat.Web.GlobalException;

/// <summary>
/// 全局异常处理配置，对应 appsettings.json 中的 "ApiException" 节。
/// </summary>
public class ApiExceptionOptions
{
    public const string SectionName = "ApiException";

    /// <summary>
    /// 是否在响应体中暴露异常详情（异常类型、堆栈等）。
    /// <list type="bullet">
    ///   <item><c>null</c>（默认）：跟随环境，Development = true，其他 = false。</item>
    ///   <item><c>true</c>：始终暴露，方便排查生产问题（注意安全）。</item>
    ///   <item><c>false</c>：始终隐藏，生产安全模式。</item>
    /// </list>
    /// </summary>
    public bool? ExposeDetails { get; set; }
}
