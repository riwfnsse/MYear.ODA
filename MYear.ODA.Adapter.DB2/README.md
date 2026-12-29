# MYear.ODA.Adapter.DB2

面向 **IBM Db2** 的适配器，类名 `DB2`，使用 `Net.IBM.Data.Db2` 驱动。支持表/视图/列/主键/过程元数据、数据库端分页和 `DB2BulkCopy` 批量导入。

[返回主 README](../README.md) · [安全审查与验证说明](../docs/SECURITY_AUDIT.md)

## 包信息

| 项目 | 值 |
|---|---|
| NuGet 包 | `MYear.ODA.Adapter.DB2` |
| 命名空间 / 类 | `MYear.ODA.Adapter.DB2` |
| `DBMS` | `DB2` |
| ADO.NET 驱动 | `Net.IBM.Data.Db2` 10.0.0.200 |
| 目标框架 | `net10.0-windows7.0`（当前项目定义） |
| 参数占位符 | `@name` |
| 标识符引用 | 双引号 `"name"` |

## 安装与引用

```powershell
dotnet add package MYear.ODA --version 3.0.2
dotnet add package MYear.ODA.Adapter.DB2 --version 3.0.2
```

IBM Db2 的原生客户端/运行时必须按目标平台安装并与其位数匹配；本 csproj 当前指向 Windows 的 .NET 10。

## 连接配置

```csharp
using MYear.ODA;
using MYear.ODA.Adapter;

string connectionString =
    Environment.GetEnvironmentVariable("MYEAR_DB2_CONNECTION")
    ?? throw new InvalidOperationException("Set MYEAR_DB2_CONNECTION first.");

using DBAccess db = new DB2(connectionString);
using ODAContext ctx = new ODAContext { DBAccess = db };
```

连接串示例（数据库别名/服务名按实际环境调整）：

```text
Server=localhost:50000;Database=app;UID=oda_app;PWD=<secret>;
```

不要把管理员账号或密码写进仓库；按 IBM 驱动文档启用 TLS/加密连接。

## 最小示例

```csharp
using MYear.ODA;
using MYear.ODA.Adapter;

using DBAccess db = new DB2(connectionString);
var rows = db.Select(
    "SELECT ID, NAME FROM APP_ITEM WHERE ID = @id",
    ODAParameter.CreateParam("@id", 1));

db.ExecuteSQL(
    "INSERT INTO APP_ITEM (ID, NAME) VALUES (@id, @name)",
    ODAParameter.CreateParam("@id", 2),
    ODAParameter.CreateParam("@name", "中文原值"));
```

## 能力范围

| 能力 | 说明 |
|---|---|
| 查询、Lambda、CRUD、事务 | 核心 ORM |
| 分页 | 适配器用 `ROW_NUMBER() OVER()` 包装 SQL，DataTable 路径返回时移除行号列 |
| 表/视图/列元数据 | 读取 `SYSCAT`/`SYSIBM` 字典视图；当前查询与 `TBSPACE='USERSPACE1'` 关联 |
| 主键 | 查询系统索引字典并按表名聚合；字典键为 `TABLE_NAME` |
| 存储过程元数据 | `GetUserProcedure` / `GetUserProcedureArguments` 读取 `SYSCAT.ROUTINES` 与 `SYSCAT.ROUTINEPARMS`（以当前默认 schema 为主） |
| 批量导入 | `DB2BulkCopy`（`BulkCopyTimeout=600000`），按列映射写入；异常时关闭 bulk copy |
| 序列 | 当前未覆写专用方法；`GetSequenceNextVal(name)` 走通用 `SEQUENCE_TABLE(SEQUENCE_NAME, CURRENCE_VALUE, SETVAL)`，而非 Db2 原生 `SEQUENCE` 对象 |
| 日期时间 | 参数映射为 Db2 `Timestamp`（不再是仅 `Date`） |

## 兼容性与已知限制

1. **未在真实 Db2 上执行自动化集成测试**：当前仅编译通过；使用前必须在目标 Db2 版本/兼容模式验证。
2. **泛型分页会重复跳过行**：`Select<T>(..., StartIndex, MaxRecord, ...)` 已经由 SQL 限制了页范围，随后又调用 `GetList<T>(dr, StartIndex, MaxRecord)` 再跳 `StartIndex` 行；`StartIndex > 0` 时 `Select<T>` 可能返回空或偏少。`DataTable` 分页路径不受这一重复跳过影响。生产使用前建议改用 DataTable 或在目标库回归后修复再使用泛型分页。
3. **元数据假定特定表空间/schema**：`GetTableColumns` 等仅查 `TBSPACE='USERSPACE1'` 并以表名连接，其他 tablespace 或不同 schema 的同名对象可能缺失/重复。请将业务表放在对应空间，或使用受控自定义 SQL/完善适配器。
4. **批量导入**：`DB2BulkCopy` 列映射按参数名/列名匹配；`DestinationTableName` 原样使用；标识符与表名必须受信并验证大小写。不同 Db2 驱动版本对 bulk copy 支持有差异。
5. **日期/精度**：时间参数为 `Timestamp`；小数秒精度和高精度数值/货币类型需按目标列测试。
6. **原生依赖与凭据**：Db2 驱动/客户端需单独安装和许可配置；凭据通过环境变量/密钥服务注入；`using` 释放适配器/上下文，避免多线程共享。
7. **原始 SQL 受信**：`SQLCmd`、`Function.Express`、`GetExpressResult` 仅可执行受信 SQL。

## 测试与验证

建议在 CI 中准备 Db2 容器/实例并复用 [MYear.ODA.Tests](../MYear.ODA.Tests) 的 `DatabaseContract`，重点额外验证：表空间/schema 过滤、复合主键、`StartIndex>0` 的 DataTable 与 `Select<T>` 一致性、日期时间参数和 `DB2BulkCopy`。

