# MYear.ODA.Adapter.SQLite2

基于 **System.Data.SQLite.Core** 的 SQLite 适配器，类名为 `SQLite2`。适用于已有项目依赖 `System.Data.SQLite`、需要其原生写法或历史数据库文件的场景。

[返回主 README](../README.md) · [安全审查与验证说明](../docs/SECURITY_AUDIT.md)

## 包信息

| 项目 | 值 |
|---|---|
| NuGet 包 | `MYear.ODA.Adapter.SQLite2` |
| 命名空间 / 类 | `MYear.ODA.Adapter.SQLite2` |
| `DBMS` | `SQLite`（与轻量适配器保持同一数据库类型标识） |
| ADO.NET 驱动 | `System.Data.SQLite.Core` 1.0.119 |
| 目标框架 | `netstandard2.0` |
| 参数占位符 | `@name` |
| 标识符引用 | 双引号 `"name"` |

## 与 Microsoft.Data.Sqlite 适配器的区别

| 对比项 | [SQLite](../MYear.ODA.Adapter.SQLite/README.md) | SQLite2（本包） |
|---|---|---|
| 驱动 | Microsoft.Data.Sqlite | System.Data.SQLite.Core |
| 部署 | 由 NuGet 运行时资产提供 SQLite 原生库，通常更简单 | 依赖 System.Data.SQLite 的 native interop 加载 |
| 类型 | `SQLite` | `SQLite2`，另提供 `SQLite2.CreateDataBase(string fileName)` |
| 新项目建议 | **首选** | 仅在已有 System.Data.SQLite 依赖或明确需要其特性时选择 |

两者的 ORM 查询语法相同，均通过 `MYear.ODA` 核心使用。

## 安装与引用

```powershell
dotnet add package MYear.ODA --version 3.0.2
dotnet add package MYear.ODA.Adapter.SQLite2 --version 3.0.2
```

## 连接配置

```csharp
using MYear.ODA;
using MYear.ODA.Adapter;

string connectionString = "Data Source=./app.db;Version=3;Pooling=True;";
using DBAccess db = new SQLite2(connectionString);
using ODAContext ctx = new ODAContext { DBAccess = db };
```

`System.Data.SQLite` 常用关键字包括 `Data Source`、`Version=3`、`Pooling`、`Read Only`、`Fail If Missing`、`Busy Timeout` 等。请以所选版本驱动文档为准；密码/加密能力取决于 System.Data.SQLite 的发行版和许可，不要假定免费包内置可用的加密功能。

## 最小示例

```csharp
using MYear.ODA;
using MYear.ODA.Adapter;

using DBAccess db = new SQLite2("Data Source=./app.db;Version=3;Pooling=True;");
db.ExecuteSQL("CREATE TABLE IF NOT EXISTS APP_ITEM (ID INTEGER PRIMARY KEY, NAME TEXT NOT NULL)");
db.ExecuteSQL(
    "INSERT INTO APP_ITEM (ID, NAME) VALUES (@id, @name)",
    ODAParameter.CreateParam("@id", 1),
    ODAParameter.CreateParam("@name", "演示值"));

var rows = db.Select("SELECT ID, NAME FROM APP_ITEM WHERE ID = @id", ODAParameter.CreateParam("@id", 1));
```

新建 SQLite 文件也可以使用驱动封装：

```csharp
SQLite2.CreateDataBase("./new.db");
```

## 能力范围

- 查询构造、Lambda、CRUD、事务、分页（`LIMIT/OFFSET`）、虚拟列/函数表达式与 SQLite 适配器一致。
- 表、视图、列和主键元数据查询复用 SQLite 的系统表/PRAGMA 思路；主键按 PK 序号返回。
- 批量导入走基类参数化逐行事务；序列使用 `SEQUENCE_TABLE(SEQUENCE_NAME, CURRENCE_VALUE, SETVAL)`。
- SQLite 不支持存储过程，`GetUserProcedure` / `GetUserProcedureArguments` 抛出 `NotImplementedException`。
- 事务、连接池、参数值保真与资源释放约定同核心 ORM；`DBAccess` 和 `ODAContext` 都支持 `using`。

## 部署与已知限制

1. **原生库是部署重点**：`SQLite2` 的静态构造函数会按当前操作系统/架构，尝试从程序集嵌入资源释放 `SQLite.Interop.dll` 或相关原生文件到 `AppDomain.CurrentDomain.BaseDirectory`。请确认目标进程对该目录有写权限，并避免与 `System.Data.SQLite` 自己部署的同名 native 文件冲突。若目录只读或已存在旧版文件，可能加载失败；这属于当前实现的实际部署边界。
2. **按目标 RID 实测**：当前自动化测试仅在 Windows x64 环境覆盖 `SQLite2`；Linux、macOS、Windows ARM64 等分支虽有代码入口。
3. **单写者模型**：SQLite 并发写需要业务控制、设置 busy timeout 并处理短暂锁冲突；不要跨线程共享同一个 `DBAccess`。
4. **内存库生命周期**：命令结束后连接会关闭，`Data Source=:memory:` 不适合直接跨命令保存数据；需要共享缓存内存库时使用锚定连接。
5. **存储过程/分页性能**：不支持存储过程；批量写入和大结果分页应采用事务、索引和明确的筛选条件。
6. **受信 SQL**：所有原样 SQL 与 `Function.Express` 都按受信代码处理，业务值必须参数化。

## 测试

[MYear.ODA.Tests](../MYear.ODA.Tests) 包含 `System.Data.SQLite` 的集成用例，覆盖与 `SQLite` 适配器相同的 CRUD、条件、分页、事务、Import、虚拟列、序列和元数据场景。结果与当前未通过项以[审计验证记录](../docs/SECURITY_AUDIT.md)为准。
