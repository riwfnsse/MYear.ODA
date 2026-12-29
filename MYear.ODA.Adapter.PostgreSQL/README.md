# MYear.ODA.Adapter.PostgreSQL

面向 **PostgreSQL** 的适配器，类名 `PostgreSQL`，基于 `Npgsql`。提供 PostgreSQL 方言分页、主键顺序查询和二进制 `COPY` 导入入口。

[返回主 README](../README.md) · [安全审查与验证说明](../docs/SECURITY_AUDIT.md)

## 包信息

| 项目 | 值 |
|---|---|
| NuGet 包 | `MYear.ODA.Adapter.PostgreSQL` |
| 命名空间 / 类 | `MYear.ODA.Adapter.PostgreSQL` |
| `DBMS` | `PostgreSQL` |
| ADO.NET 驱动 | `Npgsql` 10.0.3 |
| 目标框架 | `net10.0-windows7.0`（当前项目定义） |
| 参数占位符 | `@name` |
| 标识符引用 | 双引号 `"name"` |

## 安装与引用

```powershell
dotnet add package MYear.ODA --version 3.0.2
dotnet add package MYear.ODA.Adapter.PostgreSQL --version 3.0.2
```

当前 csproj 将目标框架限定为 `net10.0-windows7.0`；如需部署到 Linux 容器，请先调整 TFM 并在目标平台回归。Npgsql 本身跨平台，但本仓库当前打包配置并非如此。

## 连接配置

```csharp
using MYear.ODA;
using MYear.ODA.Adapter;

string connectionString =
    Environment.GetEnvironmentVariable("MYEAR_POSTGRESQL_CONNECTION")
    ?? throw new InvalidOperationException("Set MYEAR_POSTGRESQL_CONNECTION first.");

using DBAccess db = new PostgreSQL(connectionString);
using ODAContext ctx = new ODAContext { DBAccess = db };
```

连接串示例：

```text
Host=localhost;Port=5432;Database=app;Username=oda_app;Password=<secret>;SSL Mode=Require
```

生产不要设置 `SSL Mode=Disable`；使用本地测试自签证书时才按实际情况设置信任选项。

## 最小示例

```csharp
using MYear.ODA;
using MYear.ODA.Adapter;

using DBAccess db = new PostgreSQL(connectionString);
var rows = db.Select(
    "SELECT id, name FROM public.app_item WHERE id = @id",
    ODAParameter.CreateParam("@id", 1));

db.ExecuteSQL(
    "INSERT INTO public.app_item (id, name) VALUES (@id, @name)",
    ODAParameter.CreateParam("@id", 2),
    ODAParameter.CreateParam("@name", "中文原值"));
```

ODA SQL 中统一使用 `@name` 参数标记，适配器按当前数据库处理。

## 能力范围

| 能力 | 说明 |
|---|---|
| 查询、Lambda、CRUD、事务 | 核心 ORM |
| 分页 | 追加 `LIMIT MaxRecord OFFSET StartIndex` |
| 表/视图/列元数据 | 查询 `pg_tables` / `pg_views` / `information_schema.columns`；当前实现主要按 `public` schema 过滤 |
| 主键 | 查询 `pg_index`/`pg_attribute`，按主键列序返回真实列名（不再把约束名当列名） |
| 存储过程 | `GetUserProcedure` 查 `pg_proc`（`prokind='p'`、当前 schema）；`GetUserProcedureArguments` 当前返回 `null` |
| 批量导入 | `NpgsqlBinaryImporter` 二进制 `COPY ... FROM STDIN (FORMAT BINARY)` |
| 二进制参数 | `NpgsqlDbType.Bytea` |
| 日期时间参数 | `NpgsqlDbType.Timestamp`（无时区 timestamp；有 `timestamptz` 需求请显式 SQL/参数） |

## 重要限制

1. **未在真实 PostgreSQL 上执行自动化测试**：当前只完成编译和静态审查。请在目标版本（建议受支持的 PostgreSQL 与 Npgsql 组合）验证全部场景。
2. **`Import` 的连接生命周期有已知缺陷**：导入成功后及 `finally` 中都会 `Close/Dispose` 当前连接，而适配器的 `DbConn` 可能仍缓存该对象。不要在活跃事务中调用 `Import`；执行后建议丢弃原 `PostgreSQL` 实例并重新创建，或先修复连接管理再用于生产。二进制 `COPY` 失败时也可能留下未取消的 importer，需在事务/重连策略中处理。
3. **`GetUserProcedureArguments` 未实现**（返回 `null`）；元数据表/视图/列固定 `public` schema，非默认 schema 需要自定义 SQL。
4. **类型精度**：`ODatetime` 当前绑定为无时区 `Timestamp`；`DateTimeOffset`、`timestamptz`、`date` 与 `time` 等应按列类型使用显式 SQL 或自定义 `ODAParameter`，不要假定通用枚举能覆盖全部 PostgreSQL 类型。
5. **批量导入列名/表名**：`COPY` 语句由表名和列名直接拼成；仅使用受信元数据标识符，大小写敏感/含空格时需正确引用。
6. **凭据和连接**：使用环境变量/密钥服务，启用 TLS 并验证证书；`using` 释放 `DBAccess`/`ODAContext`，不要并发共享同一适配器实例。
7. **受信 SQL**：`SQLCmd`、`Function.Express`、`GetExpressResult` 的 SQL 由调用者负责。

## 测试与验证

当前 [MYear.ODA.Tests](../MYear.ODA.Tests) 不连接 PostgreSQL。建议在 CI 中增加 PostgreSQL 容器，至少覆盖：public schema 的表/视图/复合主键、CRUD、回滚/提交、分页、bytea 二进制 round-trip、`COPY` 导入后的连接复用以及 `Timestamp/Timestamptz` 场景。

