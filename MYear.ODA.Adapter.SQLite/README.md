# MYear.ODA.Adapter.SQLite

基于 **Microsoft.Data.Sqlite** 的 SQLite 适配器。适合新项目、跨平台 .NET 服务、桌面工具和测试环境；它是仓库中默认推荐的 SQLite 适配器。

[返回主 README](../README.md) · [安全审查与验证说明](../docs/SECURITY_AUDIT.md)

## 包信息

| 项目 | 值 |
|---|---|
| NuGet 包 | `MYear.ODA.Adapter.SQLite` |
| 命名空间 / 类 | `MYear.ODA.Adapter.SQLite` |
| `DBMS` | `SQLite` |
| ADO.NET 驱动 | `Microsoft.Data.Sqlite` 10.0.12 |
| 目标框架 | `netstandard2.0` |
| 参数占位符 | `@name`（`ODAParameter.ODAParamsMark`） |
| 标识符引用 | 双引号 `"name"` |

## 安装与引用

```powershell
dotnet add package MYear.ODA --version 3.0.2
dotnet add package MYear.ODA.Adapter.SQLite --version 3.0.2
```

源码开发时在项目中引用 `MYear.ODA` 和 `MYear.ODA.Adapter.SQLite` 两个项目即可。

## 连接配置

```csharp
using MYear.ODA;
using MYear.ODA.Adapter;

using DBAccess db = new SQLite("Data Source=./app.db;Pooling=True");
using ODAContext ctx = new ODAContext { DBAccess = db };
```

常用连接串关键字：

| 关键字 | 说明 |
|---|---|
| `Data Source` | SQLite 文件路径，例如 `./app.db`、`C:\data\app.db` |
| `Mode` | `ReadWriteCreate`、`ReadWrite`、`ReadOnly` 或 `Memory` |
| `Cache` | 建议使用 `Shared` 以复用缓存 |
| `Pooling` | 默认 `True`；短生命周期操作建议保持连接池开启 |
| `Foreign Keys` | 是否自动打开外键约束，按业务需要设置 |
| `Password` | Microsoft.Data.Sqlite 的加密支持取决于本机 SQLite 库是否具备相应能力，不要假定官方包自带加密 |

> 不要照搬 `System.Data.SQLite` 的 `Version=3`、`UseUTF16Encoding`、`BinaryGUID` 等专有选项，`Microsoft.Data.Sqlite` 不识别这些关键字。

## 最小示例

```csharp
using System.Data;

using DBAccess db = new SQLite("Data Source=./app.db;Pooling=True");

db.ExecuteSQL(
    "CREATE TABLE IF NOT EXISTS APP_ITEM (ID INTEGER PRIMARY KEY, NAME TEXT NOT NULL)");

db.ExecuteSQL(
    "INSERT INTO APP_ITEM (ID, NAME) VALUES (@id, @name)",
    ODAParameter.CreateParam("@id", 1),
    ODAParameter.CreateParam("@name", "O'Reilly"));

DataTable rows = db.Select(
    "SELECT ID, NAME FROM APP_ITEM WHERE ID = @id",
    ODAParameter.CreateParam("@id", 1));
```

通过生成的 `ODACmd`/`ODAContext` 使用完整 ORM 语法：

```csharp
using ODAContext ctx = new ODAContext { DBAccess = new SQLite("Data Source=./app.db") };
var item = ctx.GetCmd<AppItemCmd>(); // AppItemCmd 由 DevTools 生成
var result = item.Where(item.ID == 1).Select(item.ID, item.NAME);
```

## 能力范围

| 能力 | 说明 |
|---|---|
| 查询构造、Lambda、CRUD、事务 | 由 `MYear.ODA` 核心提供 |
| 分页 | 适配器追加 `LIMIT MaxRecord OFFSET StartIndex` |
| 表 / 视图 / 列元数据 | 查询 `sqlite_master`，列信息通过只读 schema 获取 |
| 主键 | `PRAGMA [main].table_info(...)`，按主键序号排序返回 |
| 批量导入 | 基类 `DBAccess.Import`：参数化逐行 `INSERT`，自动放在事务内 |
| 序列 | 使用 `SEQUENCE_TABLE(SEQUENCE_NAME, CURRENCE_VALUE, SETVAL)`，同一连接事务内递增并读取 |
| 存储过程 | SQLite 不支持，`GetUserProcedure` / `GetUserProcedureArguments` 抛出 `NotImplementedException` |
| 标识符 | `QuoteIdentifier` 用双引号并双写内部双引号 |

## 注意事项

- **不支持存储过程**：这是 SQLite 本身的能力边界，不是适配器遗漏。
- **避免自行切换连接**：`DBAccess` 会缓存并管理自己的连接，不要把它当作共享的 `SqliteConnection` 使用，也不要在多个线程同时复用同一个 `DBAccess` 实例；并发任务各自创建适配器和上下文。
- **并发写入**：SQLite 同一时刻只允许一个写事务。并发写时请设置合理的 `Default Timeout`（连接串 `Default Timeout=...`）并重试短暂锁冲突。
- **内存库生命周期**：不要直接依赖默认的 `Data Source=:memory:` 在多个命令间保留数据；适配器命令结束后会关闭连接。需要共享内存库时，请显式保持一个锚定连接并配置 `Cache=Shared`。
- **值保真**：ODA 不会再把字符串参数统一 `Trim`；`""` 与空白字符串按原值绑定。是否把空串当 NULL 由表约束和业务校验决定。
- **原始 SQL**：`ExecuteSQL`、`Select` 的 SQL 字符串必须是受信 SQL，业务数据请使用参数。
- **释放**：`DBAccess` 和 `ODAContext` 都支持 `using`；适配器的 `Dispose()` 会关闭并释放内部连接。

## 测试

[MYear.ODA.Tests](../MYear.ODA.Tests) 使用独立的临时 SQLite 文件验证该适配器的 CRUD、条件组合、分页、事务、带二进制/引号/空值的参数化导入、虚拟列、序列和元数据。运行方式见[主 README 的构建与测试](../README.md#构建与测试)。

