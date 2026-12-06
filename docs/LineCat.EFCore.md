# LineCat.EFCore 系列

## 简介
`LineCat.EFCore` 是基于 Entity Framework Core 的数据访问层实现，实现了 `LineCat.Core` 中定义的仓储 (`IRepository`)、工作单元 (`IUnitOfWork`) 和实体管理接口。它提供了一套标准化的数据访问模式，简化了数据库操作。

此外，本项目还包含针对特定数据库的适配扩展：
- `LineCat.EFCore.MySql`: MySQL 数据库适配。
- `LineCat.EFCore.Sqlite`: SQLite 数据库适配。

## LineCat.EFCore

### 依赖项
- **Target Framework**: `net8.0`
- **Projects**:
  - `LineCat.Core`
  - `LineCat.Utility`
  - `LineCat.Identity`
- **Packages**:
  - `Microsoft.EntityFrameworkCore` (8.0.8)
  - `Microsoft.EntityFrameworkCore.Relational` (8.0.8)
  - `Microsoft.EntityFrameworkCore.Proxies` (8.0.8) - 支持延迟加载
  - `Microsoft.Extensions.DependencyModel` (8.0.1)
  - `Z.EntityFramework.Plus.EFCore` (8.103.4) - 提供更强大的 EF Core 扩展功能（如批量操作、缓存等）
  - `Mapster` (7.4.0) - 对象映射支持

### 主要模块

#### 核心实现
- `DbContextBase`: `DbContext` 的基类。`SaveChanges` / `SaveChangesAsync` 会通知 `IUnitOfWork` 开启或复用同连接事务；`OnModelCreating` 通过 `IEntityManager.GetEntityRegisters(contextType)` 注册实体映射。审计事件发布相关代码当前被注释禁用，软删除不是 `DbContextBase` 的自动行为。
- `DbContextPackBase<TDbContext>`: 数据访问 Pack 基类，`Level` 为 `PackLevel.Framework`。`AddServices` 注册 `IRepository<,>`、`IUnitOfWork`、`IEntityManager` 并调用 `AddDbContext<TDbContext>`；子类需要提供 `DatabaseType`、`AddDriver(IServiceCollection)` 和 `CreateDbContext(IServiceProvider)`。`UsePack` 只在配置的数据库类型与当前 Pack 匹配时初始化实体管理器。自动迁移、种子数据和模型缓存逻辑当前被注释禁用。
- `Repository`: 通用仓储实现，提供 `Query`、`QueryAsNoTracking`、新增、删除、更新、条件批量删除、条件批量更新和存在性检查。新增、删除、更新会获取 `IUnitOfWork` 并启用事务；条件删除和条件更新使用 `Z.EntityFramework.Plus`，当前条件删除是物理删除。数据权限、审计字段、软删除处理代码当前被注释禁用。
- `UnitOfWork`: 工作单元实现，按 `DbConnection` 缓存 `DbContextBase` 和事务。`EnableTransaction` 使用事务栈支持嵌套事务标识；`Commit` / `CommitAsync` 在未启用事务时会抛出异常；创建上下文时会检查关系型数据库是否存在，不存在时提示通过 Migration 创建数据库；`Dispose` 会释放缓存的上下文和事务。
- `EntityManager`: 实体管理器，通过 `AssemblyManager.FindTypesByBase<IEntityRegister>()` 扫描实体映射，并按 `IEntityRegister.DbContextType` 建立 DbContext 与实体映射关系。未初始化、没有映射或找不到实体所属上下文时会抛出明确异常。
- `EntityConfigurationBase<TEntity,TKey>`: 实体配置基类，同时实现 `IEntityTypeConfiguration<TEntity>` 和 `IEntityRegister`，用于声明实体所属 `DbContextType` 并注册 Fluent API 映射。

#### Defaults (默认实现)
- `DefaultDbContext`: 默认的数据库上下文实现。
- `DefaultEntityServiceBase`: 默认的实体服务基类，提供 `Info`、`InfoDto`、`GetPage`、`Save`、`Delete`、`UpdateToDeleted` 等标准业务方法，以及 `CreateNewId`、`QueryWhere`、`BeforeSave`、`BeforeInsert`、`BeforeUpdate` 等可重写钩子。其中 `Info`、`InfoDto`、`GetPage`、`Delete`、`UpdateToDeleted` 均为 `virtual`：需要附加状态过滤或自定义投影时重写 `Info`/`InfoDto`/`GetPage`；需要软删除的实体重写 `Delete` 并转调 `UpdateToDeleted`（基类 `Delete` 是物理删除）；需要额外业务状态时重写 `UpdateToDeleted`。`Save` 保持非 `virtual`，扩展点统一走 `BeforeSave`/`BeforeInsert`/`BeforeUpdate`，避免绕过主键生成、审计字段回填等内建流程。
- `MapsterExtensions`: Mapster 配置扩展，用于 DTO 和实体之间的映射。

#### 扩展与接口
- `DbContextExtensions`: `DbContext` 的扩展方法。
- `IDbContextOptionsBuilderDriveHandler`: 数据库驱动处理接口，用于多数据库支持策略模式。

### 配置
EF Core 集成由 `LineCat:DbContexts` 配置驱动。每个上下文配置项通常包含：

- `DbContextTypeName`: DbContext 类型全名，运行时通过 `Type.GetType` 解析。
- `ConnectionString`: 主数据库连接字符串。
- `DatabaseType`: 数据库类型，用于匹配 `IDbContextOptionsBuilderDriveHandler`。
- `LazyLoadingProxiesEnabled`: 为 `true` 时调用 `UseLazyLoadingProxies`。
- `AuditEntityEnabled`: 配置项存在，但当前审计采集和事件发布逻辑被注释禁用。
- `AutoMigrationEnabled`: 配置项存在，但当前自动迁移逻辑被注释禁用。

如果不存在 `LineCat:DbContexts`，配置绑定会尝试读取 `ConnectionStrings:DefaultDbContext` 并构造 `LineCat.EFCore.DefaultDbContext`、`DatabaseType.SqlServer` 的默认配置；当前仓库没有 SqlServer 驱动处理器，实际运行仍需要注册与配置匹配的数据库驱动。多个配置项指向同一个 DbContext 类型时会抛出异常。

---

## LineCat.EFCore.MySql

### 简介
提供 MySQL 数据库的驱动支持。

### 依赖项
- **Projects**: `LineCat.EFCore`
- **Packages**:
  - `Pomelo.EntityFrameworkCore.MySql` (8.0.2)

### 主要功能
- `MySqlDbContextOptionsBuilderDriveHandler`: 实现 `IDbContextOptionsBuilderDriveHandler`，数据库类型为 `DatabaseType.MySql`。应用仍需自定义 `DbContextPackBase<TDbContext>` 子类，并在 `AddDriver` 中注册该处理器。

---

## LineCat.EFCore.Sqlite

### 简介
提供 SQLite 数据库的驱动支持。

### 依赖项
- **Projects**: `LineCat.EFCore`
- **Packages**:
  - `Microsoft.EntityFrameworkCore.Sqlite` (8.0.8)

### 主要功能
- `SqliteDbContextOptionsBuilderDriveHandler`: 实现 `IDbContextOptionsBuilderDriveHandler`，数据库类型为 `DatabaseType.Sqlite`。应用仍需自定义 `DbContextPackBase<TDbContext>` 子类，并在 `AddDriver` 中注册该处理器。
