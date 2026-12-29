# MYear.ODA.Adapter.Oracle

面向 **Oracle Database** 的适配器，类名 `Oracle`，使用 Oracle 官方托管驱动 `Oracle.ManagedDataAccess.Core`。提供 Oracle 原生序列、存储过程/包元数据以及数组绑定批量导入。

[返回主 README](../README.md) · [安全审查与验证说明](../docs/SECURITY_AUDIT.md)

## 包信息

| 项目 | 值 |
|---|---|
| NuGet 包 | `MYear.ODA.Adapter.Oracle` |
| 命名空间 / 类 | `MYear.ODA.Adapter.Oracle` |
| `DBMS` | `Oracle` |
| ADO.NET 驱动 | `Oracle.ManagedDataAccess.Core` 23.26.301 |
| 目标框架 | `net10.0-windows7.0`（当前项目定义） |
| 参数占位符 | ODA SQL 中写 `@name`，适配器转换为 `:name` 并设置 `BindByName=true` |
| 标识符引用 | 双引号 `"name"`（区分大小写） |

## 安装与引用

```powershell
dotnet add package MYear.ODA --version 3.0.2
dotnet add package MYear.ODA.Adapter.Oracle --version 3.0.2
```

项目当前把 Oracle 适配器目标框架定为 `net10.0-windows7.0`；即使驱动包名为 Core，部署到 Linux 前仍需评估/调整适配器 TFM 并重新回归。

## 连接配置

```csharp
using MYear.ODA;
using MYear.ODA.Adapter;

string connectionString =
    Environment.GetEnvironmentVariable("MYEAR_ORACLE_CONNECTION")
    ?? throw new InvalidOperationException("Set MYEAR_ORACLE_CONNECTION first.");

using DBAccess db = new Oracle(connectionString);
using ODAContext ctx = new ODAContext { DBAccess = db };
```

连接串示例（使用实际的服务名/PDB 和 TLS 配置）：

```text
User Id=oda_app;Password=<secret>;Data Source=localhost:1521/FREEPDB1;
```

也可以在 `tnsnames.ora` 中配置别名后使用 `Data Source=MYAPP_TLS;`。不要在源码或 README 写真实口令。

## 最小示例

```csharp
using MYear.ODA;
using MYear.ODA.Adapter;

using DBAccess db = new Oracle(connectionString);
var rows = db.Select(
    "SELECT ID, NAME FROM APP_ITEM WHERE ID = @id",
    ODAParameter.CreateParam("@id", 1));

db.ExecuteSQL(
    "INSERT INTO APP_ITEM (ID, NAME) VALUES (@id, @name)",
    ODAParameter.CreateParam("@id", 2),
    ODAParameter.CreateParam("@name", "中文原值"));
```

如 SQL 需要原生 Oracle 函数或分页，请使用 `SQLCmd` 控制 SQL；业务值仍通过 `ODAParameter` 绑定。

## 能力范围

| 能力 | 说明 |
|---|---|
| 查询、Lambda、CRUD、事务 | 核心 ORM；Oracle 参数名前缀自动由 `@` 转 `:`，并命名绑定避免按位置错配 |
| 字符串参数 | `Varchar2` / `Char`，通过驱动绑定 |
| 分页 | Oracle 适配器重写分页 SQL（基于 Oracle 版本使用其支持的限定方式） |
| 表/视图/列/主键元数据 | 读取 `USER_*` / `ALL_*` 数据字典视图；主键列按 `POSITION` 排序 |
| 存储过程与包 | `GetUserProcedure` 可返回独立存储过程/包；`GetUserProcedureArguments` 返回名称、方向、类型、长度等（UTF-8 中文注释以外，类型映射以代码为准） |
| 批量导入 | 覆写 `Import`，使用 `OracleParameter` 数组 + `ArrayBindCount` 批量绑定；按列顺序构造 `INSERT` |
| 序列 | 使用 Oracle 原生 `sequence.NEXTVAL`；序列名必须匹配简单标识符/`schema.sequence`，结果为空或未命中会抛 `ODAException` |

## 兼容性与已知限制

1. **未在真实 Oracle 上执行自动化集成测试**：当前只验证编译与静态代码。生产使用前需在目标 Oracle 版本验证普通 SQL、存储过程、序列、批量导入和元数据。
2. **日期精度**：`ODatetime` 当前映射为 `OracleDbType.Date`，只能保留到秒精度且可能丢失时区/小数秒；高精度时间字段应使用显式参数类型/自定义 `SQLCmd`，或改进适配器类型映射后再用。
3. **参数替换仍非词法级**：`SetCmdParameters` 对 SQL 文本做参数名 `Replace`。若 SQL 字符串字面量/注释中出现相同 `@name`，可能被误改；请保持参数名唯一，不要让普通表值内容包含相同占位符文本。
4. **批量导入使用原始标识符**：`Oracle.Import` 将表名、列名直接拼入 `INSERT`，与基类 `DBAccess.Import` 的引用方式不同；只应对受信元数据/开发常量使用，含小写、空格或引号的标识符需先在目标库验证。大批量导入异常时检查事务和数组绑定状态。
5. **`QUOTED IDENTIFIERS` / 大小写**：Oracle 未加引号标识符默认大写；用 `QuoteIdentifier` 后保留大小写，生成模型/自写 SQL 必须保持一致。
6. **凭据与连接**：连接串通过密钥管理/环境变量注入，启用服务端 TLS；`using` 释放 `DBAccess`/`ODAContext`，不要多线程共享同一适配器。
7. **数据库特定 SQL**：`Function.Express`、`CreateFunc`、`GetExpressResult` 的 Oracle 方言兼容性由调用者保证。

## 测试与验证

当前 [MYear.ODA.Tests](../MYear.ODA.Tests) 不包含 Oracle 服务实例。可参照 `DatabaseContract` 的通用 CRUD/Import/元数据契约，在具备 Oracle 容器的 CI 中添加 Oracle 工厂，并额外覆盖 `Sequence`（原生序列）、存储过程与 `DATE/TIMESTAMP` 精度。

