# LineCat.Infrastructure

## 简介
`LineCat.Infrastructure` 是 LineCat 框架的最底层基础设施库，提供通用的数据结构、扩展方法和基础类型定义。它不依赖于任何特定的业务逻辑，旨在为上层模块提供稳定的基础支持。

## 依赖项
- **Target Framework**: `net8.0`
- **Packages**:
  - `Newtonsoft.Json` (13.0.3)

## 主要模块

### Data
包含基础的数据处理工具。
- `Check`: 提供参数检查和断言功能，用于防御性编程。
- `Singleton`: 单例模式的实现辅助。
- `ValueConvertExtensions`: 值类型转换的扩展方法。

### Dtos (Data Transfer Objects)
定义了通用的数据传输对象，用于 API 响应和数据交互。
- `ApiResult`: 标准化的 API 返回结果封装，并提供 `Success`、`Fail`、`NotFound`、`Forbidden` 等状态设置方法；同时包含泛型结果 `ApiResult<T>` 和接口 `IApiResult`、`IApiResult<T>`。
- `PageResult`: 分页查询结果封装，包含总数和当前页数据。
- `PageCondition`: 分页查询条件封装；同时包含 `Paging`、`PageCondition<TModel>`、`SortCondition`、`SortCondition<T>` 等分页与排序条件类型。
- `AjaxResultType`: AJAX/API 请求结果枚举，当前状态码包括 `Success=200`、`Error=400`、`UnAuth=401`、`Forbidden=403`、`NoFound=404`、`UnSupportedMethod=405`、`UnSupportedMideaType=415`、`Locked=423`。
- `UI`: 提供树形 UI 节点 DTO `TreeNode`，包含 `id`、`text`、`checked`、`state`、`iconCls`、`children`、`attributes` 等字段。

### Relflection (反射)
提供反射操作的便捷扩展。
- `TypeExtensions`: `Type` 类的扩展方法。
- `EntityExtensions`: 实体相关的反射扩展。
- `EnumExtensions`: 枚举类型的扩展方法。

### 根目录
- `JSON`: JSON 序列化/反序列化的辅助类（基于 Newtonsoft.Json），提供 `ToJSON`、`ToObject`、`ParseAnonymousType`、`GlobalSetting`、`FormatUrl` 等方法。`GlobalSetting` 会设置 Newtonsoft 的默认日期格式并忽略空值；`FormatUrl` 用于将 URL 查询串转换为 JSON 字符串。
