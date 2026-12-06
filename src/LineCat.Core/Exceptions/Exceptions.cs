using Microsoft.AspNetCore.Http;

namespace LineCat.Core.Exceptions;

/// <summary>
/// 请求参数错误 / 业务规则失败，对应 HTTP 400。
/// </summary>
public class BadRequestException : HttpExceptionBase
{
    public BadRequestException(string message = "请求参数错误")
        : base(message, StatusCodes.Status400BadRequest) { }

    public BadRequestException(string message, Exception innerException)
        : base(message, StatusCodes.Status400BadRequest, innerException) { }
}

/// <summary>
/// 未授权异常，对应 HTTP 401。
/// </summary>
public class UnauthorizedException : HttpExceptionBase
{
    public UnauthorizedException(string message = "未授权，请先登录")
        : base(message, StatusCodes.Status401Unauthorized) { }
}

/// <summary>
/// 禁止访问异常，对应 HTTP 403。
/// </summary>
public class ForbiddenException : HttpExceptionBase
{
    public ForbiddenException(string message = "禁止访问")
        : base(message, StatusCodes.Status403Forbidden) { }
}

/// <summary>
/// 资源不存在异常，对应 HTTP 404。
/// </summary>
public class NotFoundException : HttpExceptionBase
{
    public NotFoundException(string message = "资源不存在")
        : base(message, StatusCodes.Status404NotFound) { }

    public NotFoundException(string message, Exception innerException)
        : base(message, StatusCodes.Status404NotFound, innerException) { }
}
