# MYear.ODA.Adapter.Informix

通过 **ODBC** 访问 **IBM Informix** 的适配器，类名 `OdbcInformix`。项目目录名为 `MYear.ODA.Adapter.ODBC.Informix`，NuGet 包名为 `MYear.ODA.Adapter.Informix`。

[返回主 README](../README.md) · [安全审查与验证说明](../docs/SECURITY_AUDIT.md)

## 包信息

| 项目 | 值 |
|---|---|
| NuGet 包 | `MYear.ODA.Adapter.Informix` |
| 命名空间 / 类 | `MYear.ODA.Adapter.OdbcInformix` |
| `DBMS` | `Informix` |
| ADO.NET 驱动 | `System.Data.Odbc` 10.0.12 + 系统 Informix ODBC 驱动 |
| 目标框架 | `netstandard2.0`；运行时需存在对应平台的 ODBC 驱动管理器与 Informix 驱动 |
| 参数标记 | 适配器内部使用 `?`；ODA SQL 中仍写 `@name` |
| 标识符引用 | 适配器未声明专用 `ObjectFlag`；标识符引用走核心的严格标识符校验回退 |

## 前置条件

1. 安装 **IBM Informix ODBC Driver**（IBM 官方或 Progress 提供的对应版本，参见 <https://www.progress.com/odbc/ibm-informix>）。
2. 在目标系统配置 ODBC 数据源（Windows 的 ODBC 数据源管理器；Linux 使用 `odbc.ini`/`odbcinst.ini`），驱动名、位数、`INFORMIXSERVER`、数据库、locale 要与服务器一致。
3. 测试 `isql`/ODBC 连接可用后再接入 ODA；驱动初始化失败是 ODBC 部署问题，不是 ORM 查询语法问题。

## 安装与引用

```powershell
dotnet add package MYear.ODA --version 3.0.2
dotnet add package MYear.ODA.Adapter.Informix --version 3.0.2
```

## 连接配置

使用 DSN：

```csharp
using MYear.ODA;
using MYear.ODA.Adapter;

string connectionString =
    "DSN=" + Environment.GetEnvironmentVariable("MYEAR_INFORMIX_DSN") +
    ";User ID=" + Environment.GetEnvironmentVariable("MYEAR_INFORMIX_USER") +
    ";PWD=" + Environment.GetEnvironmentVariable("MYEAR_INFORMIX_PASSWORD");

using DBAccess db = new OdbcInformix(connectionString);
using ODAContext ctx = new ODAContext { DBAccess = db };
```

也可以使用无 DSN 的 ODBC 连接串（按驱动文档填写 `DRIVER`、`HOST`、`SERVER`、`DATABASE`、`UID`、`PWD` 等）。凭据通过环境变量/密钥管理，不要保存到源码或日志。

## 最小示例

```csharp
using MYear.ODA;
using MYear.ODA.Adapter;

using DBAccess db = new OdbcInformix(connectionString);
var rows = db.Select(
    "SELECT id, name FROM app_item WHERE id = @id",
    ODAParameter.CreateParam("@id", 1));
```

## 能力范围

| 能力 | 当前实现 |
|---|---|
| 查询构造、Lambda、CRUD、事务 | 核心 ORM |
| 表/视图/列元数据 | 适配器覆写 `GetUserTables` / `GetUserViews` / `GetTableColumns` / `GetViewColumns`；**列顺序、NOT_NULL、SCALE 等有固定值/近似实现，需核对目标系统目录** |
| 主键 | 返回 `null`/空字典，未提供主键元数据 |
| 存储过程元数据 | `GetUserProcedure` / `GetUserProcedureArguments` 当前返回 `null` |
| 分页 | 使用 Informix `SELECT SKIP n FIRST m` 文本改写；当前只适用于以 `SELECT` 开头的简单 SQL |
| 批量导入 | 无 Informix 专用批量实现；使用核心通用导入路径 |
| 序列 | 未覆写专用方法，可沿用通用 `SEQUENCE_TABLE` 表约定（需在 Informix 上验证 DDL/类型） |

## 已知限制与风险

1. **未在真实 Informix 上验证**：当前只参与编译；驱动、数据库版本、locale、隔离级别和元数据系统表都必须实测。
2. **泛型分页实现有明显缺陷**：`Select<T>(sql, params, StartIndex, MaxRecord, ...)` 当前只构造了 `SELECT SKIP ... FIRST ...` 前缀，未拼回原始 SQL 主体；DataTable 分页则假定 `SELECT` 后恰有 6 字符偏移，对换行、CTE、`DISTINCT`、前导注释等复杂语句不健壮。使用 `Select<T>` 分页或复杂查询前必须修复/验证，建议先使用非分页 DataTable 查询或自定义 SQL。
3. **ODBC 参数绑定风险**：`OdbcCommand` 文本 SQL 按位置 `?` 绑定，而当前适配器把每个 `@name` 变成 `?name` 并仍设置带前缀的参数名，且是全局字符串替换；多参数顺序、重复参数、前缀相同的参数名、字符串/注释内出现 `@...` 都可能失败或错绑。上线前必须专项回归或先重构为词法扫描的位置参数绑定。
4. **元数据不完整**：主键/过程方法缺失，列信息部分硬编码；代码生成器不应依赖此适配器生成完整关系模型，除非先完善元数据。
5. **字符集/日期/金额**：Informix 的 `DATE`/`DATETIME`、`DECIMAL`/`MONEY`、`CLOB`/`BLOB` 与 `GL_DATETIME`、locale 相关，需按实际列类型测试；当前 `ODatetime` 映射需重点核对。
6. **线程与释放**：`DBAccess`/`ODAContext` 用 `using` 释放，不共享同一实例到并发线程；ODBC 连接池由驱动管理器配置，按目标平台设置。
7. **原始 SQL 受信**：`SQLCmd`、`Function.Express`、`GetExpressResult` 仍执行调用者 SQL。

## 测试与验证

建议在具备 Informix ODBC 的 Windows/Linux CI 中建立专用 DSN，至少验证：带 2+ 参数的查询与插入、`IN` 列表、空值、分页两类 API、Unicode/中文、事务回滚、CLOB/BLOB、真实表列元数据与显式关闭连接。

