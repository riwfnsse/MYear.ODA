# MYear.ODA.Adapter.MsSql

面向 **Microsoft SQL Server / Azure SQL** 的适配器，类名 `MsSQL`。使用现代 `Microsoft.Data.SqlClient` 驱动，支持中文 Unicode 参数、`SqlBulkCopy` 导入和数据库分页。

[返回主 README](../README.md) · [安全审查与验证说明](../docs/SECURITY_AUDIT.md)

## 包信息

| 项目 | 值 |
|---|---|
| NuGet 包 | `MYear.ODA.Adapter.MsSql` |
| 命名空间 / 类 | `MYear.ODA.Adapter.MsSQL` |
| `DBMS` | `MsSQL` |
| ADO.NET 驱动 | `Microsoft.Data.SqlClient` 7.1.1 |
| 目标框架 | `netstandard2.0` |
| 参数占位符 | `@name` |
| 标识符引用 | 方括号 `[name]` |

## 安装与引用

```powershell
dotnet add package MYear.ODA --version 3.0.2
dotnet add package MYear.ODA.Adapter.MsSql --version 3.0.2
```

## 连接配置

```csharp
using MYear.ODA;
using MYear.ODA.Adapter;

string connectionString =
    Environment.GetEnvironmentVariable("MYEAR_SQLSERVER_CONNECTION")
    ?? throw new InvalidOperationException("Set MYEAR_SQLSERVER_CONNECTION first.");

using DBAccess db = new MsSQL(connectionString);
using ODAContext ctx = new ODAContext { DBAccess = db };
```

连接串示例（按实际证书/域名调整）：

```text
Server=localhost,1433;Database=app;User ID=oda_app;Password=<secret>;Encrypt=True;TrustServerCertificate=False;
```

也可使用 `Integrated Security=True`。生产环境不要关闭证书验证；不要把 SA 账号或密码写入源码。

## 最小示例

```csharp
using MYear.ODA;
using MYear.ODA.Adapter;

using DBAccess db = new MsSQL(connectionString);
var rows = db.Select(
    "SELECT ID, NAME FROM dbo.APP_ITEM WHERE ID = @id",
    ODAParameter.CreateParam("@id", 1));

db.ExecuteSQL(
    "INSERT INTO dbo.APP_ITEM (ID, NAME) VALUES (@id, @name)",
    ODAParameter.CreateParam("@id", 2),
    ODAParameter.CreateParam("@name", "中文及 emoji 😀 原值保存"));
```

`ODACmd`、Lambda、事务等用法见[根 README](../README.md#常用写法速查)与 [MYear.Demo](../MYear.Demo)。

## 能力范围

| 能力 | 说明 |
|---|---|
| 查询、Lambda、CRUD、事务 | 核心 ORM 实现 |
| 字符串参数 | `OChar` / `OVarchar` 绑定为 `NChar` / `NVarChar`，避免 ANSI 代码页丢失中文 |
| 分页 | 适配器用 `ROW_NUMBER() OVER(...)` 包装原 SQL；DataTable 与实体列表两条路径均有重写 |
| 表/视图/列/主键元数据 | SQL Server 系统表与 `INFORMATION_SCHEMA`，主键按列序号排序 |
| 存储过程 | 提供过程清单和参数元数据读取 |
| 批量导入 | `SqlBulkCopy`（`KeepIdentity`、`KeepNulls`、`TableLock`）；事务存在时加入当前事务，否则使用内部事务 |
| 序列 | 当前未覆写专用序列方法；`GetSequenceNextVal(name)` 走通用 `SEQUENCE_TABLE` 约定，而不是 SQL Server 原生 `CREATE SEQUENCE` |

## 兼容性与已知限制

1. **未在真实 SQL Server 上执行自动化集成测试**：本适配器参与解决方案编译与静态检查，当前自动化数据库测试只覆盖 SQLite 和 MariaDB/MySqlConnector。使用前必须在目标 SQL Server 版本验证。
2. **分页重写有边界**：当前分页实现通过定位首层 `SELECT` 并重写 `ROW_NUMBER()`，对 `DISTINCT`、CTE、前导注释、换行 `SELECT`、含重复 `SELECT` 子串或复杂 `ORDER BY` 的语句可能改变语义或抛错；跨页稳定性未得到保证。此类查询建议使用 `SQLCmd` 手写带 `OFFSET/FETCH` 或键集分页的 SQL，并针对真实库回归。
3. **`SqlBulkCopy` 的列映射/目标名来自参数**：请使用受信的列名和表名，先确保目标表结构与 DataTable 类型匹配；批量写入失败可能只得到包装后的 `ODAException(60003)`。在业务事务中复用时注意超时与锁范围（`TableLock`）。
4. **日期精度/范围**：`ODatetime` 当前绑定为 `SqlDbType.DateTime`，不是 `DateTime2`；需要高精度或 1753 年以前日期时请评估改用 `SQLCmd` 和明确参数类型。
5. **连接与凭据**：`DBAccess` 持有可复用的连接对象，不应跨线程共享或并发写入；`using` 释放。连接串由环境变量/密钥存储注入；启用传输加密并校验证书。
6. **原始 SQL 受信**：`SQLCmd`、`Function.Express`、`GetExpressResult` 仍执行调用者 SQL。

## 测试与验证

当前仓库没有接入真实 SQL Server 的 CI 实例；[MYear.ODA.Tests](../MYear.ODA.Tests) 可复用 `DatabaseContract` 检查结构，在具有服务实例时补充 `MsSQL` 工厂并运行相同 CRUD/事务/分页/导入/元数据用例。完成前请把本适配器视为“可编译、待目标库验证”。

