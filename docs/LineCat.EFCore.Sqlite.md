# LineCat.EFCore.Sqlite

## 简介
`LineCat.EFCore.Sqlite` 是 `LineCat.EFCore` 的 SQLite 数据库适配器。它使用 `Microsoft.EntityFrameworkCore.Sqlite` 提供者来支持 SQLite 数据库。

## 依赖项
- **Target Framework**: `net8.0`
- **Projects**:
  - `LineCat.EFCore`
- **Packages**:
  - `Microsoft.EntityFrameworkCore.Sqlite` (8.0.8)

## 主要模块
- `SqliteDbContextOptionsBuilderDriveHandler`: 实现了 `IDbContextOptionsBuilderDriveHandler` 接口，`Type` 固定为 `DatabaseType.Sqlite`。
- `Handle` 根据是否传入已有连接，调用 `UseSqlite(connectionString, action)` 或 `UseSqlite(existingConnection, action)`。
- 迁移程序集配置和额外 builder action 当前被注释禁用。
- 本模块只提供 SQLite 驱动处理器，不提供完整 DbContext Pack。应用需要自定义 `DbContextPackBase<TDbContext>` 子类，并在 `AddDriver` 中注册 `SqliteDbContextOptionsBuilderDriveHandler`。
