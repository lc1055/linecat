---
description: "用于编辑 LineCat 框架文档 docs/**/*.md 时，要求以代码为准并使用中文"
applyTo: "docs/**/*.md"
---

# LineCat 文档说明

修改框架文档前，先查看受影响模块在 `src/LineCat.*` 下的当前实现。文档与实现不一致时，以代码为准。

文档更新应保持聚焦：

- 所有生成或更新的文档统一使用中文。
- 只更新受代码变化影响的模块文档。
- 将 [docs/README.md](../../docs/README.md) 保持为模块索引；模块列表或顶层职责变化时同步更新它。
- 链接相邻模块文档，避免复制重复说明。
- 明确写出当前限制，以及被禁用或注释掉的行为。
- 保持现有中文文档风格和 Markdown 表格格式。

校对文档时优先查看这些实现锚点：

- Pack 加载：`src/LineCat.Core/Builder/LineCatBuilder.cs`、`src/LineCat.Core/Packs/_IocPack.cs`
- 自动依赖注入：`src/LineCat.Core/Packs/DependencyPack.cs`、`src/LineCat.Core/Dependency/*`
- EF Core：`src/LineCat.EFCore/DbContextPackBase.cs`、`src/LineCat.EFCore/EntityConfigurationBase.cs`、`src/LineCat.EFCore.*` 下的提供程序项目
- Identity：`src/LineCat.Identity/*`
- Web 集成：`src/LineCat.Web/WebAppPack.cs`、`src/LineCat.Web/Mvc/*`、`src/LineCat.Web/Middleware/*`

编辑文档后执行最便宜的验证。若文档示例或说明涉及框架引用，运行 `dotnet build linecat.sln`；否则至少检查已修改 Markdown 文件的诊断信息。