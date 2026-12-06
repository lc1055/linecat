
namespace LineCat.Core.Exceptions;

/// <summary>
/// HTTP 业务异常基类。框架将使用 <see cref="ExceptionBase.StatusCode"/> 作为 HTTP 响应状态码，
/// 并将 <see cref="ExceptionBase.ErrorMessage"/> 作为面向客户端的错误消息。
/// </summary>
public abstract class HttpExceptionBase : ExceptionBase
{
    protected HttpExceptionBase(string message, int httpStatusCode)
        : base(message, httpStatusCode)
    {
        StatusCode = httpStatusCode;
        ErrorMessage = message;
    }

    protected HttpExceptionBase(string message, int httpStatusCode, Exception innerException)
        : base(message, httpStatusCode, innerException)
    {
        StatusCode = httpStatusCode;
        ErrorMessage = message;
    }
}
