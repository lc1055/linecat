using LineCat.Core;
using LineCat.Core.Entity;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using LineCat.Infrastructure.Dtos;

namespace LineCat.Web.Mvc.Filters;

/// <summary>
/// 自动事务提交过滤器，在<see cref="ActionFilterAttribute.OnResultExecuted"/>方法中执行<see cref="IUnitOfWork.Commit()"/>进行事务提交
/// </summary>
internal class UnitOfWorkImpl : IActionFilter
{
    private readonly IServiceProvider _provider;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger _logger;

    public UnitOfWorkImpl(IServiceProvider provider)
    {
        _provider = provider;
        _unitOfWork = provider.GetUnitOfWork(true);
        _logger = provider.GetLogger<UnitOfWorkImpl>();
    }

    /// <summary>
    /// Called before the action executes, after model binding is complete.
    /// </summary>
    /// <param name="context">The <see cref="T:Microsoft.AspNetCore.Mvc.Filters.ActionExecutingContext" />.</param>
    public void OnActionExecuting(ActionExecutingContext context)
    { }

    /// <summary>
    /// Called after the action executes, before the action result.
    /// </summary>
    /// <param name="context">The <see cref="T:Microsoft.AspNetCore.Mvc.Filters.ActionExecutedContext" />.</param>
    public void OnActionExecuted(ActionExecutedContext context)
    {
        //ScopedDictionary dict = _provider.GetService<ScopedDictionary>();
        ApiResultCode type = ApiResultCode.Success;
        string? message = null;
        if (context.Exception != null && !context.ExceptionHandled)
        {
            Exception ex = context.Exception;
            _logger.LogError(ex, ex.Message);
            type = ApiResultCode.Fail;
            message = ex.Message;
            if (context.HttpContext.Request.IsAjaxRequest() || context.HttpContext.Request.IsJsonContextType())
            {
                if (!context.HttpContext.Response.HasStarted)
                {
                    context.Result = new JsonResult(new ApiResult(false, ex.Message));
                }
                context.ExceptionHandled = true;
            }

            _unitOfWork?.Rollback();
            return;
        }

        if (context.Result is JsonResult result1)
        {
            if (result1.Value is IApiResult ajax)
            {
                type = ajax.code;
                message = ajax.msg;
                if (ajax.code == ApiResultCode.Success)
                {
                    _unitOfWork?.Commit();
                }
            }
        }
        else if (context.Result is ObjectResult result2)
        {
            if (result2.Value is IApiResult ajax)
            {
                type = ajax.code;
                message = ajax.msg;
                if (ajax.code == ApiResultCode.Success)
                {
                    _unitOfWork?.Commit();
                }
            }
            else
            {
                _unitOfWork?.Commit();
            }
        }
        //普通请求
        else if (context.HttpContext.Response.StatusCode >= 400)
        {
            switch (context.HttpContext.Response.StatusCode)
            {
                case 401:
                    type = ApiResultCode.UnAuth;
                    break;
                case 403:
                    type = ApiResultCode.Forbidden;
                    break;
                case 404:
                    type = ApiResultCode.NotFound;
                    break;
                case 423:
                    type = ApiResultCode.Locked;
                    break;
                case 500:
                    type = ApiResultCode.ServerError;
                    break;
                default:
                    type = ApiResultCode.Fail;
                    break;
            }
        }
        else
        {
            type = ApiResultCode.Success;
            _unitOfWork?.Commit();
        }

        //if (dict.AuditOperation != null)
        //{
        //    dict.AuditOperation.ResultType = type;
        //    dict.AuditOperation.Message = message;
        //}
    }

}