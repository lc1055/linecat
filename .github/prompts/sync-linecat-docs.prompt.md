---
description: "分析 LineCat 框架代码变化，并用中文更新 docs/LineCat.*.md 以匹配当前实现"
---

# 同步 LineCat 框架文档

分析 LineCat 框架源码，只更新与当前实现不一致且确实需要调整的文档文件。所有生成或更新的文档必须使用中文。

## 输入

- 可选关注范围：`${input:focus:需要同步哪个模块、API 或近期代码变化？}`

## 工作流程

1. 确定受影响的 `src/LineCat.*` 框架模块。
2. 先阅读最近的实现文件，再与 `docs/LineCat.*.md` 中的对应文档和 [docs/README.md](../../docs/README.md) 比对。
3. 更新文档，使其准确描述实际行为、公开扩展点、配置项、验证命令和已知限制。
4. 链接已有文档，不要重复复制模块总览。
5. 保留仍然准确的标题、既有中文表达风格，以及已有的 Markdown 表格结构。
6. 用最窄的可用检查验证结果。若文档中的示例或说明依赖编译期 API，运行 `dotnet build linecat.sln`。

## 重要锚点

- 框架启动与 Pack 注册：`src/LineCat.Core/ServiceExtensions.cs`、`src/LineCat.Core/Builder/LineCatBuilder.cs`
- Pack 生命周期：`src/LineCat.Core/Packs/_IocPack.cs`、`src/LineCat.Core/Packs/CorePack.cs`、`src/LineCat.Core/Packs/DependencyPack.cs`
- 依赖注入标记：`src/LineCat.Core/Dependency/*`
- EF Core 配置与数据库提供程序处理：`src/LineCat.EFCore/DbContextPackBase.cs`、`src/LineCat.EFCore.MySql/*`、`src/LineCat.EFCore.Sqlite/*`
- Web 集成：`src/LineCat.Web/WebAppPack.cs`、`src/LineCat.Web/Mvc/*`、`src/LineCat.Web/Middleware/*`
- 真实消费端参考：`../linecms/webhost/LineCat.Host/Startup/StartupExtensions.cs`

## 约束

- 不要编造代码中不存在的数据库支持、命令、路由或配置键。
- 不要把 `sample/WebHost` 当作权威集成示例；真实 Pack 组合以兄弟仓库 `linecms` 为参考。
- 不要把 appsettings 文件中的密钥或连接字符串复制进文档。