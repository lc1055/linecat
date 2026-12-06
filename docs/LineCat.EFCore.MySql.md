# LineCat.EFCore.MySql

## 简介
`LineCat.EFCore.MySql` 是 `LineCat.EFCore` 的 MySQL 数据库适配器。它使用 `Pomelo.EntityFrameworkCore.MySql` 提供者来支持 MySQL 数据库。

## 依赖项
- **Target Framework**: `net8.0`
- **Projects**:
  - `LineCat.EFCore`
- **Packages**:
  - `Pomelo.EntityFrameworkCore.MySql` (8.0.2)
  - `System.Text.Json` (8.0.4)
  - `System.Text.RegularExpressions` (4.3.1)

## 主要模块
- `MySqlDbContextOptionsBuilderDriveHandler`: 实现了 `IDbContextOptionsBuilderDriveHandler` 接口，`Type` 固定为 `DatabaseType.MySql`。
- 构造函数会从 DI 中获取 `MySqlServerVersion`；未注册时使用 `MySqlServerVersion.LatestSupportedServerVersion`。
- `Handle` 根据是否传入已有连接，调用 `UseMySql(connectionString, serverVersion, action)` 或 `UseMySql(existingConnection, serverVersion, action)`。
- 迁移程序集配置相关代码当前被注释禁用；可通过重写 `DbContextOptionsBuilderAction`、`MySqlDbContextOptionsBuilderAction` 扩展选项。
- 本模块只提供 MySQL 驱动处理器，不提供完整 DbContext Pack。应用需要自定义 `DbContextPackBase<TDbContext>` 子类，并在 `AddDriver` 中注册 `MySqlDbContextOptionsBuilderDriveHandler`。
