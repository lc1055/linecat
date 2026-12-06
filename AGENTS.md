# LineCat 代理说明

LineCat 是基于 .NET 8 的模块化应用框架。修改代码时应限定在对应的 `src/LineCat.*` 模块内，并以 [docs/README.md](docs/README.md) 作为框架公开文档索引。

## 常用命令

- 还原依赖：`dotnet restore linecat.sln`
- 构建框架：`dotnet build linecat.sln`
- 仅做基础宿主检查时运行示例：`dotnet run --project sample/WebHost/WebHost.csproj`
- 当前仓库尚无测试项目；如果后续添加测试项目，优先使用 `dotnet test linecat.sln`。

验证集成行为时，兄弟仓库 [../linecms](../linecms) 是真实消费端。优先在该仓库执行 `dotnet build linecms.sln`，并用 `dotnet run --project webhost/LineCat.Host/LineCat.Host.csproj` 检查宿主启动。

## 架构边界

- `LineCat.Infrastructure` 和 `LineCat.Utility` 是基础库，不要让它们依赖更高层模块。
- `LineCat.Core` 负责 Pack 加载、自动依赖注入、实体抽象、配置选项和当前用户契约。
- `LineCat.EFCore`、`LineCat.EFCore.MySql`、`LineCat.EFCore.Sqlite` 负责仓储、工作单元和数据库提供程序的 DbContext 选项处理。
- `LineCat.Identity`、`LineCat.Log4Net`、`LineCat.Web` 是建立在底层模块之上的框架/应用集成模块。
- 公开模块说明应写入 [docs](docs) 下对应文档，不要堆在本说明文件中。

## 框架约定

- 通过 `services.CreateLineCatBuilder().AddPack<TPack>()` 注册框架模块；Pack 依赖不会自动展开，宿主项目必须显式添加所需 Pack。
- 新 Pack 类应继承 `_IocPack` 或 `WebAppPack`，仅在确有需要时设置 `PackLevel`/`Order`，在 `AddServices` 注册服务，在 `UsePack` 配置运行期中间件或路由。
- 自动依赖注入由 `DependencyPack` 处理。需要自动注册的服务应实现 `ISingletonDependency`、`IScopeDependency`、`ITransientDependency`，或使用 `DependencyAttribute`，避免分散手写注册。
- EF Core 集成由 `LineCat:DbContexts` 配置驱动。新增 DbContext 需要 `DbContextPackBase<TDbContext>` 子类、正确的数据库驱动 Pack、实现 `IEntity<TKey>` 的实体，以及基于 `EntityTypeConfigurationBase` 的映射类。
- `WebAppPack` 会添加 HTTP 上下文访问、工作单元过滤器、邮件服务、取消令牌提供程序和 `ApiResultMiddleware`；应用模块可继承它并在 `UsePack` 中添加路由。

## 文档工作

- 所有生成或更新的文档统一使用中文，包括说明文件、Prompt、Instruction 和 `docs/**/*.md`。
- 框架代码变化后，应把变更后的公开 API 与行为同 [docs/LineCat.Core.md](docs/LineCat.Core.md)、[docs/LineCat.EFCore.md](docs/LineCat.EFCore.md)、[docs/LineCat.Identity.md](docs/LineCat.Identity.md)、[docs/LineCat.Web.md](docs/LineCat.Web.md) 及其他受影响模块文档进行比对。
- 链接已有文档，不要把大段说明复制到新的定制文件中。
- 新增模块时，更新 [docs/README.md](docs/README.md)，并创建或更新对应的 `docs/LineCat.*.md` 文件。
- 文档必须忠实反映当前实现，包括被注释掉或有意禁用的行为。

## 跨仓库说明

- [../linecms/webhost/LineCat.Host/Startup/StartupExtensions.cs](../linecms/webhost/LineCat.Host/Startup/StartupExtensions.cs) 展示了真实的 Pack 组合和 MVC Area 视图路径定制。
- LineCMS 通过兄弟目录源码项目引用 LineCat，不是通过 NuGet 包引用。
- 不要复用或扩散 `appsettings*.json` 中的凭据；这些配置只能视为本地示例。