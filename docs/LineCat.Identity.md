# LineCat.Identity

## 简介
`LineCat.Identity` 是 LineCat 框架的轻量级身份认证模块，提供用户管理、登录验证、Claims 生成、当前用户读取和 JWT 令牌颁发相关工具。它没有直接集成完整的 ASP.NET Core Identity 管线，认证方案和具体服务注册通常由宿主或派生 Pack 完成。

## 依赖项
- **Target Framework**: `net8.0`
- **Projects**:
  - `LineCat.Core`
  - `LineCat.Infrastructure`
- **Packages**:
  - `Microsoft.AspNetCore.Authentication.JwtBearer` (8.0.8)

## 主要模块

### Models
定义了身份认证相关的数据模型。
- `IdentityUser`: 身份用户模型，通常作为数据库实体的基类或 DTO。
- `JwtSettings`: JWT 配置模型，但当前 JWT 注册与签发主流程使用的是 `LineCat.Core.Options.JwtOptions`。
- `LoginResult`: 登录结果封装（包含 Token 等信息）。

### 核心服务
- `UserManager<TUser,TKey>`: 基于 `IRepository<TUser,TKey>` 提供按用户名查询、创建、更新、删除用户的轻量封装。
- `SignInManager<TUser,TKey>`: 登录管理器。`SignInAsync` 会按用户名查询用户，支持明文、MD5、MD5+Salt 三种 `PasswordFormat`；密码失败次数通过 `IMemoryCache` 记录，5 分钟内失败次数大于 4 会返回连续失败。非 JWT 登录使用 Cookie 方案写入 ClaimsPrincipal；JWT 模式只把 claims 放入 `LoginResult.data`，真正的 JWT 字符串由 `GetToken` 生成。
- `IUserClaimsProvider` / `UserClaimsProviderBase`: 用户 Claims 提供者接口与基类。默认 `GenerateClaimsAsync` 只生成 `ClaimTypes.NameIdentifier` 和 `ClaimTypes.Name`；默认 `Delete()` 会抛出 `NotImplementedException`，使用登出流程时应由派生类覆盖。
- `HttpContextCurrentUser<TKey>`: 当前用户实现，从 `IHttpContextAccessor.HttpContext.User` 读取 Claims。`Id` 来自 `ClaimTypes.NameIdentifier` 并转换为 `TKey`，`UserName` 来自 `ClaimTypes.Name`，未取到时返回“游客”，`IsAuthenticated` 读取当前 `HttpContext.User.Identity.IsAuthenticated`。未认证且 `TKey` 不是 `string` 时，空字符串转换可能失败。

### 扩展
- `JwtExtensions`: 提供 `AddJWT(this AuthenticationBuilder)`，从 `LineCat:Jwt` 读取 `JwtOptions` 并调用 `AddJwtBearer`。该方法不负责调用 `AddAuthentication`；令牌校验会验证发行人和签名，`ValidateAudience=false`，`ValidateLifetime=true`，当前没有使用 `JwtOptions.ValidateLifetime`。`ClockSkew` 使用 `Expires` 秒，而 `SignInManager.GetToken` 生成令牌时使用 `Expires` 分钟。
- `IdentityPackBase<TUser,TKey>`: 身份认证模块的基类，`PackLevel` 为 `Framework`。当前 `AddServices` 原样返回，`UsePack` 为空，不会自动注册认证、JWT、用户服务或当前用户，具体注册应由宿主或派生 Pack 完成。
