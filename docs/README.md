# LineCat 框架文档

LineCat 是一个基于 .NET 8 构建的模块化通用开发框架，旨在简化 Web 应用程序的开发。本目录包含框架各核心组件的详细文档。

## 模块索引

| 模块 | 说明 | 文档链接 |
| :--- | :--- | :--- |
| **LineCat.Infrastructure** | 基础设施层，提供最基础的数据结构和扩展方法。 | [查看文档](LineCat.Infrastructure.md) |
| **LineCat.Utility** | 工具库，提供配置、加密、文本处理等通用工具。 | [查看文档](LineCat.Utility.md) |
| **LineCat.Core** | 核心库，定义了模块化、依赖注入、领域实体等核心抽象。 | [查看文档](LineCat.Core.md) |
| **LineCat.EFCore** | 数据访问层，基于 EF Core 实现仓储和工作单元模式。包含 MySQL 和 SQLite 适配。 | [查看文档](LineCat.EFCore.md) |
| **LineCat.Identity** | 身份认证模块，提供用户管理和 JWT 认证支持。 | [查看文档](LineCat.Identity.md) |
| **LineCat.Web** | Web 扩展库，提供 MVC 控制器基类、过滤器和后台服务支持。 | [查看文档](LineCat.Web.md) |
| **LineCat.Log4Net** | 日志扩展模块，集成 log4net。 | [查看文档](LineCat.Log4Net.md) |

## 快速概览

LineCat 采用分层架构设计：

1.  **基础设施层 (`Infrastructure`, `Utility`)**: 提供与业务无关的基础代码。
2.  **核心层 (`Core`)**: 定义系统的骨架和核心协议。
3.  **实现层 (`EFCore`, `Identity`, `Log4Net`)**: 提供具体的技术实现。
4.  **应用层 (`Web`)**: 提供 Web 开发所需的组件。

## 开发指南

使用本框架开发新项目时，建议遵循以下流程：
1.  引用 `LineCat.Web` 及所需的数据访问层（如 `LineCat.EFCore.MySql`）。
2.  创建自定义模块类继承自 `CorePack` 或 `WebAppPack`。
3.  使用 `LineCatBuilder` 进行应用启动配置。
