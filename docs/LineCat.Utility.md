# LineCat.Utility

## 简介
`LineCat.Utility` 是一个通用的工具类库，构建在 `LineCat.Infrastructure` 之上。它提供了丰富的辅助方法，涵盖集合操作、配置读取、加密安全、文本处理等常见场景，旨在简化日常开发工作。

## 依赖项
- **Target Framework**: `net8.0`
- **Projects**:
  - `LineCat.Infrastructure`
- **Packages**:
  - `Microsoft.Extensions.Configuration.Binder`
  - `Microsoft.Extensions.DependencyInjection`
  - `Microsoft.Extensions.Logging`

## 主要模块

### Collections (集合)
提供集合操作的增强功能。
- `CollectionExtensions`: 集合的通用扩展方法。
- `EnumerableExtensions`: `IEnumerable` 的扩展方法。
- `CollectionPropertySorter`: 集合属性排序工具。

### Conf (配置)
处理应用程序配置。
- `AppSettings`: 应用程序设置的读取和管理。
- `PathUtil`: 路径处理工具，用于处理文件系统路径。

### Security (安全)
提供常用的加密和哈希算法。
- `AESHelper`: AES 对称加密工具。
- `HashHelper`: 哈希计算工具（如 MD5, SHA）。

### Text (文本)
文本处理和验证工具。
- `StringExtensions`: 字符串操作扩展。
- `TextValidate`: 文本格式验证，覆盖邮箱、手机号、IP、数字、整数、小数、电话、URL、HTML、GUID 等常见格式。
- `InputHelper`: 输入过滤与清洗工具，提供 `SafeText`、`HtmlFilter`、`SqlFilter`，可裁剪长度、移除 HTML，并替换 SQL 风险词和字符。
- `RandHelper`: 随机数字、数字与大写字母混合字符串、大写字母字符串生成器；当前实现默认会短暂 `Thread.Sleep(100)` 以降低连续生成重复的概率。

### Extensions
- `ServiceExtensions`: 位于 `Microsoft.Extensions.DependencyInjection` 命名空间，提供服务替换 `Replace<TService,TImplement>`，以及从 `IServiceProvider` 获取 `ILogger` 的多个重载。

### 根目录
- `Utils`: 包含版本字符串、GUID、URL 编解码、周数/月初/月末/星期中文转换、枚举描述、Base64 编解码与 Base64 判断等综合性工具方法。
