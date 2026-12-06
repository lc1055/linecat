# LineCat.Core

## 简介
`LineCat.Core` 是 LineCat 框架的核心库，定义了整个框架的架构骨架和核心抽象。它提供了模块化系统、依赖注入机制、实体定义、仓储接口、身份认证抽象以及配置选项等核心功能。

## 依赖项
- **Target Framework**: `net8.0`
- **Projects**:
  - `LineCat.Utility`
- **Framework References**:
  - `Microsoft.AspNetCore.App`
- **Packages**:
  - `Microsoft.Extensions.DependencyModel`

## 主要模块

### Packs (模块化)
实现了框架的模块化系统。
- `CorePack`: 核心模块定义。
- `DependencyPack`: 依赖管理模块。
- `PackLevel`: 定义模块的加载优先级。
- `_IocPack`: IOC 容器相关的模块基类。

### Dependency (依赖注入)
定义了依赖注入的生命周期接口和特性，实现自动注册。
- `ISingletonDependency`: 单例生命周期接口。
- `IScopeDependency`: 作用域生命周期接口。
- `ITransientDependency`: 瞬态生命周期接口。
- `DependencyAttribute`: 用于标记服务的依赖注入特性。
- `MultipleDependencyAttribute`: 支持多重实现的依赖注入特性。

### Entity (实体与数据访问)
定义了领域实体和数据访问层的核心接口。
- `IEntity<TKey>`: 泛型实体接口，定义实体主键 `Id`。
- `ICreatedDate` / `IUpdatedDate` / `IDeletedDate` / `ISortNum`: 创建时间、更新时间、删除时间和排序号等通用实体字段接口。
- `EntityBase<TKey>`: 实体基类，包含主键和 `IsKeyEqual` 主键比较方法。
- `EntityBaseCreator<TKey,TUserKey>`、`EntityBaseUpdater<TKey,TUserKey>`、`EntityBaseDeleter<TKey,TUserKey>`、`EntityBaseOperator<TKey,TUserKey>`: 带创建人、更新人、删除人信息的实体基类。
- `IRepository`: 仓储接口定义。
- `IUnitOfWork`: 工作单元接口。
- `IDbContext`: 数据库上下文抽象接口。
- `DatabaseType`: 数据库类型枚举。
- `QueryableExtensions`: 提供动态 `OrderBy` 和 `PageQuery` 分页查询扩展。未显式传入排序条件时，会按 `ISortNum.SortNum`、`ICreatedDate.CreatedDate` 或实体 `Id` 自动选择默认排序。
- `EntityTypeExtensions`: 提供实体类型检测，用于判断类型是否为非抽象、非接口的 `IEntity<TKey>` 实体类型。

### Identity (身份认证)
提供了用户身份的抽象定义。
- `IUser<TKey>`: 用户接口，定义用户标识、用户名、昵称、头像等基础属性。
- `IIdentityUser<TKey>`: 身份用户接口，扩展密码、盐值、密码格式、登录统计、失败次数、锁定状态等身份字段。
- `ICurrentUser<TUserKey>`: 当前用户接口，定义当前请求用户的 `Id`、`UserName` 和认证状态。当前模块只定义抽象接口，Web/Identity 层负责提供具体实现。

### Authorization (授权)
- `DataAuthOperation`: 数据权限操作定义。

### Options (配置选项)
定义了框架的核心配置项。
- `LineCatOptions`: 框架总配置。
- `LineCatDbContextOptions`: 数据库上下文配置，来自 `LineCat:DbContexts` 节点，包含 `DbContextTypeName`、`ConnectionString`、`DatabaseType`、`LazyLoadingProxiesEnabled`、`AuditEntityEnabled`、`AutoMigrationEnabled` 等字段。
- `JwtOptions`: JWT 认证配置，来自 `LineCat:Jwt` 节点。
- `MailSenderOptions`: 邮件发送配置，来自 `LineCat:MailSenderOptions` 节点。
- `LineCatOptionsSetup`: 负责把配置绑定到 `LineCatOptions`。当不存在 `LineCat:DbContexts` 时，会尝试读取 `ConnectionStrings:DefaultDbContext` 并生成 `LineCat.EFCore.DefaultDbContext`、`DatabaseType.SqlServer` 的默认配置；但当前仓库没有提供 SqlServer 驱动处理器，实际使用仍需注册匹配的数据库驱动。

### Builder (构建器)
框架启动和构建的核心逻辑。
- `LineCatBuilder`: 框架构建器入口，负责发现可用 Pack、按 `PackLevel` 和 `Order` 排序，并执行各 Pack 的 `AddServices`。
- `ServiceExtensions`: 提供 `CreateLineCatBuilder` 启动入口，以及 `GetLineCatOptions`、`GetUnitOfWork`、`GetDbContext<TEntity,TKey>`、`GetAllPacks` 等服务访问扩展。
- `BuilderLogContainer`: 在日志组件尚未注入时缓存 Pack 注册日志，待应用启动阶段统一输出。

### Assembly (程序集与类型发现)
- `AssemblyManager`: 基于 `DependencyContext` 加载程序集并缓存类型，默认过滤 `dotnet-`、`Microsoft.`、`System`、`Windows`、`Pomelo.` 等程序集前缀；提供按条件、基类和特性查找类型的能力，是 Pack、依赖注入和实体映射扫描的基础。

### Threading (线程)
- `ICancellationTokenProvider`: 取消令牌提供者接口。
- `NoneCancellationTokenProvider`: 默认取消令牌提供者，返回 `CancellationToken.None`。
