# LineCat.Web

## 简介
`LineCat.Web` 是 LineCat 框架针对 Web 应用程序（ASP.NET Core）的扩展库。它提供了 MVC 开发所需的控制器基类、过滤器、后台服务基类以及常用的 Web 服务（如邮件发送）。

## 依赖项
- **Target Framework**: `net8.0`
- **Framework References**:
  - `Microsoft.AspNetCore.App`
- **Projects**:
  - `LineCat.Core`
  - `LineCat.Infrastructure`
- **Packages**:
  - `MailKit` (4.5.0) - 用于邮件发送

## 主要模块

### Mvc
- **Controllers**:
  - `_ApiController`: API 控制器基类，继承 `ControllerBase`，提供 `ApiSuccess`、`ApiFail` 快捷方法，本身不集成过滤器。
  - `_MvcController`: MVC 视图控制器基类，继承 `Controller`，提供 API 成功/失败、数据不存在、HTML 内容，以及 400/403/404 页面结果方法。
  - `_CRUDController`: 通用增删改查控制器基类，依赖 `IEntityServiceBase`，提供 `Info`、`InfoDto`、`Delete`、`UpdateToDeleted`、`GetPage`、`Save` 等接口；删除、假删除和保存方法标记 `[UnitOfWork]`。
- **Filters**:
  - `UnitOfWorkAttribute` / `UnitOfWorkImpl`: 工作单元过滤器。`UnitOfWorkAttribute` 是 `ServiceFilterAttribute`，只有应用到类或方法时才启用事务；`UnitOfWorkImpl` 在 `OnActionExecuted` 中根据执行结果提交或回滚。异常时记录日志，AJAX/JSON 请求会返回 `ApiResult(false, ex.Message)` 并标记异常已处理；成功的 `IApiResult` 或普通成功结果会提交，异常会回滚。

### Middleware (中间件)
- `ApiResultMiddleware`: 统一响应包装中间件，由 `WebAppPack.UsePack` 注册。它跳过 WebSocket 和 `304`，拦截响应体，已有 `{ code, msg, data }` 结构时不重复包装；JSON 响应、空 `200/201` 响应会包装，错误状态仅在 JSON 内容或 API 请求时包装。API 请求判断包括 AJAX、JSON `Content-Type` / `Accept`、`/api` 和 `/openapi` 路径；`204` 包装后 HTTP 状态码会归一为 `200`。

### BackgroundServices (后台服务)
- `_BackgroundQueueServiceBase`: 基于队列的后台任务服务基类。队列项需实现 `IQueueMember`；内部使用静态 `BlockingCollection<T>`，构造函数可设置容量，默认 50；提供静态 `Add`、`TryAdd`、`TryTakeAll`、`MoveTo`、`GetQueueList`、`Switch` 等队列操作；子类实现 `DoWork(T item)`。
- `_BackgroundTimerServiceBase`: 基于定时器的后台任务服务基类。默认间隔 10 秒，构造参数大于 0 时覆盖；循环执行 `DoWork(0)` 后按间隔 `Task.Delay`，子类实现 `DoWork(object state)`。

### Services
- `EmailService`: 邮件发送服务接口和 `EmailServiceImpl` 实现，读取 `LineCatOptions.MailSender` 配置并使用 MailKit 发送邮件。缺少正文、收件人或 SMTP 配置时只记录警告并返回；`textFormat="html"` 时发送 HTML 正文，否则发送纯文本；当前 SMTP 证书校验回调固定返回 `true`。
- `HttpContextCancellationTokenProvider`: 基于 `HttpContext.RequestAborted` 的取消令牌提供者，没有当前 HTTP 上下文时返回 `CancellationToken.None`。
- `HttpExtensions`: HTTP 请求扩展，提供 AJAX 判断、JSON 请求判断和 IP 获取；IP 获取优先读取 `X-Forwarded-For`，否则使用 `Connection.RemoteIpAddress`。
- `WebAppPack`: Web 模块的引导包。`AddServices` 注册 `IHttpContextAccessor`、`UnitOfWorkImpl`、`UnitOfWorkAttribute`，用 `HttpContextCancellationTokenProvider` 替换 `ICancellationTokenProvider`，并注册 `EmailService -> EmailServiceImpl`；`UsePack` 添加 `ApiResultMiddleware` 后调用基类 `UsePack`。
