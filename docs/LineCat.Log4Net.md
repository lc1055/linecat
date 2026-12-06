# LineCat.Log4Net

## 简介
`LineCat.Log4Net` 是 LineCat 框架的日志扩展模块，集成了 Apache log4net 日志库。它实现了 Microsoft.Extensions.Logging 的适配器，使得开发者可以使用标准的 ASP.NET Core 日志接口，底层由 log4net 记录日志。

## 依赖项
- **Target Framework**: `net8.0`
- **Projects**:
  - `LineCat.Core`
- **Packages**:
  - `log4net` (2.0.15)

## 主要功能
- `Log4NetLogger`: `ILogger` 接口的 log4net 实现。日志级别映射为 `Trace/Debug -> Debug`、`Information -> Info`、`Warning -> Warn`、`Error -> Error`、`Critical -> Fatal`；`BeginScope` 当前返回 `null`，不支持实际日志作用域。
- `Log4NetLoggerProvider`: `ILoggerProvider` 实现，用于向日志工厂注册 log4net。构造时会查找传入的配置文件或 `log4net.config`，文件存在则使用 `XmlConfigurator.ConfigureAndWatch`；文件不存在时，会创建内置 `RollingFileAppender` 回退配置，日志写入 `log/log_`，按小时滚动，当前只添加了 `LevelMatchFilter(Debug)`。
- `Log4NetPack`: 模块定义，`PackLevel` 为 `Application`，`Order=0`，实际注册 `ILoggerProvider -> Log4NetLoggerProvider` 单例。
- `log4net.config`: 可选的 log4net 配置文件。宿主目录存在该文件时优先按文件配置运行；不存在时使用代码内置回退配置。
