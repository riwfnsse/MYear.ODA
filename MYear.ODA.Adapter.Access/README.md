# MYear.ODA.Adapter.Access

通过 **System.Data.OleDb / OLE DB** 访问 **Microsoft Access**（`.accdb`、`.mdb`）的适配器，类名 `OledbAccess`。它保留给已有 Access 桌面库的迁移或维护场景，不是跨平台/高并发方案。

[返回主 README](../README.md) · [安全审查与验证说明](../docs/SECURITY_AUDIT.md)

## 包信息

| 项目 | 值 |
|---|---|
| NuGet 包 | `MYear.ODA.Adapter.Access` |
| 命名空间 / 类 | `MYear.ODA.Adapter.OledbAccess` |
| `DBMS` | `Access` |
| ADO.NET 驱动 | `System.Data.OleDb` 10.0.12（调用系统 OLE DB Provider） |
| 目标框架 | `netstandard2.0`；**实际运行依赖 Windows 及已安装的 ACE/Jet OLE DB 驱动** |
| 参数标记 | 适配器 `ParamsMark=':'`；ODA SQL 中仍写 `@name` |
| 标识符引用 | 方括号 `[name]` |

## 运行环境

1. 仅支持 Windows。Linux/macOS 没有 Microsoft Access 数据库引擎。
2. `.accdb` 使用 **Microsoft Access Database Engine（ACE）**，常见 Provider 为 `Microsoft.ACE.OLEDB.12.0` 或 `Microsoft.ACE.OLEDB.16.0`；需要按目标机器安装位数匹配的 Access Database Engine Redistributable。
3. 旧 `.mdb` 可能使用 `Microsoft.Jet.OLEDB.4.0`（仅 32 位）或 ACE。**进程平台（x86/x64）必须与 Provider 位数一致**，否则会在打开连接时失败。
4. 不需要连接字符串时不必安装驱动包之外的内容；本适配器不能“免驱动”打开 Access。

## 安装与引用

```powershell
dotnet add package MYear.ODA --version 3.0.2
dotnet add package MYear.ODA.Adapter.Access --version 3.0.2
```

## 连接配置

```csharp
using MYear.ODA;
using MYear.ODA.Adapter;

string connectionString =
    "Provider=Microsoft.ACE.OLEDB.12.0;" +
    "Data Source=" + Environment.GetEnvironmentVariable("MYEAR_ACCESS_DB") + ";";

using DBAccess db = new OledbAccess(connectionString);
using ODAContext ctx = new ODAContext { DBAccess = db };
```

`.accdb` 示例：

```text
Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\data\app.accdb;
```

旧 `.mdb` 示例（仅 32 位进程对应 Jet 时）：

```text
Provider=Microsoft.Jet.OLEDB.4.0;Data Source=C:\data\legacy.mdb;
```

若数据库设有密码，请从环境变量/凭据存储取密码并拼接 `Jet OLEDB:Database Password=<secret>;`，不要把密码写死在源码。不要使用 `..\..\` 相对路径作为长期配置；文件路径应固定为受控目录。

## 最小示例

```csharp
using MYear.ODA;
using MYear.ODA.Adapter;

using DBAccess db = new OledbAccess(connectionString);
var rows = db.Select(
    "SELECT [ID], [NAME] FROM [APP_ITEM] WHERE [ID] = @id",
    ODAParameter.CreateParam("@id", 1));
```

## 能力范围

| 能力 | 当前实现 |
|---|---|
| 查询构造、Lambda、CRUD、事务、Return | 核心 ORM |
| 表/视图清单 | 查询 `MSysObjects` 并过滤 Access 系统表；系统表本身仍可能受 Access 安全设置限制 |
| 列信息 | 通过核心只读 `SELECT ... WHERE 1=0` 的 schema 获取 |
| 主键 | `GetPrimarykey` 当前返回 `null`/空字典，**不提供主键元数据** |
| 存储过程 | Access 不支持 T-SQL 式存储过程，清单/参数方法抛 `NotImplementedException` |
| 分页 | 使用核心基类的内存跳过/截取实现，不是 Access SQL 的数据库端分页；数据量大时性能有限 |
| 批量导入 | 使用基类 `DBAccess.Import` 的参数化逐行插入 + 事务；无 Access 专用高速导入 |
| 序列 | 可沿用通用 `SEQUENCE_TABLE` 约定，但应在目标 Access 版本验证字段类型与事务语义 |

## 重要限制

1. **未在真实 Access/ACE 驱动上执行本仓库自动化测试**：目前仅编译通过。OLE DB Provider 的版本、位数、安装状态对运行影响很大，使用前需在目标 Windows 机器上做真实读写/事务回归。
2. **OLE DB 参数占位符风险**：`OleDbCommand` 的 `CommandType.Text` 通常按位置使用 `?` 占位符，而当前适配器主要把 ODA 的 `@name` 替换为 `:name` 并按名称添加参数。该映射对不同 Provider/驱动模式的兼容性未获验证，可能出现参数绑定失败或值错位。上线前请用多参数、逆序参数、重复参数及含引号字符串逐一验证；关键 SQL 建议评估原生 `?` 位置参数或重构适配器。
3. **不要使用通配符全表删除/更新**：核心的 `ODAContext.CanFullTable` 默认关闭无 WHERE 的 Update/Delete；Access 没有事务覆盖所有 DDL 行为，操作前备份 `.accdb` 文件。
4. **保留字与类型**：Access SQL 对字段名/保留字敏感，用 `[标识符]` 引用；日期字面量、布尔（Yes/No 为 -1/0）、Memo/OLE 对象等应使用 `ODAParameter` 并实测。
5. **并发与网络共享**：Access/Jet 是文件型数据库，多用户共享目录并发有限，不适合高并发 Web 服务；仅建议桌面工具或受控维护程序使用。
6. **凭据**：若启用数据库密码，必须通过外部密钥注入；连接串日志、异常与生成 Context 不应包含密码。`DBAccess`/`ODAContext` 使用 `using` 释放。

## 测试建议

建议在 Windows x64（ACE x64）与 x86（Jet 或 ACE x86）分别建立夹具，覆盖 Provider 打开、参数化 CRUD、事务回滚/提交、日期/布尔/Unicode、OLE 对象、表/视图/列元数据和带空格/保留字标识符。

