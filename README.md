# MYear.ODA

MYear.ODA 是一个面向 .NET 的数据库访问与 ORM 组件。它把 SQL 的查询、连接、分组、分页、增删改、事务和常用函数映射为可组合的 C# 链式调用，也支持 Lambda 写法；数据库差异由独立适配器封装。

当前源码版本为 **3.0.2**。仓库同时包含 ORM 核心、11 个数据库适配器、Windows 开发工具和可交互的 WinForms Demo。

> **开始之前**
> - 各数据库的连接串、驱动、目标框架和能力差异，请先阅读对应适配器的独立 README。
> - 未经验证的 SQL 片段接口（`SQLCmd`、`Function.Express` 等）只应接收受信任的 SQL，不能直接拼接用户输入。
> - 安全审查范围、已验证内容、已知限制见 [安全审查与验证说明](docs/SECURITY_AUDIT.md)。

## 目录

- [特性概览](#特性概览)
- [仓库结构](#仓库结构)
- [数据库适配器](#数据库适配器)
- [构建与测试](#构建与测试)
- [快速开始](#快速开始)
- [MYear.Demo 示例](#myeardemo-示例)
- [新增 Lambda 示例](#新增-lambda-示例)
- [原开发方式示例与对应 SQL](#原开发方式示例与对应-sql)
- [常用写法速查](#常用写法速查)
- [安全与兼容性约定](#安全与兼容性约定)
- [开发工具](#开发工具)
- [文档与许可](#文档与许可)

## 特性概览

- 链式 SQL 风格语法：`Where`、`And`、`Or`、`InnerJoin`、`LeftJoin`、`RightJoin`、`Groupby`、`Having`、`OrderbyAsc/Desc`、`Union/UnionAll`。
- 查询结果可直接返回 `DataTable`、动态模型，或映射到任意具有可写属性的实体类型。
- 支持插入指定列、按实体插入、`INSERT ... SELECT`、批量导入、按条件更新/删除、字段运算更新。
- 内置 `MAX`、`MIN`、`COUNT`、`SUM`、`AVG`、`LENGTH`、`LTRIM`、`RTRIM`、`TRIM`、`ASCII`、`UPPER`、`LOWER`。
- 数据库函数之外，还提供 `CaseWhen`、`Case`、`Decode`、`NullDefault`、`VisualColumn`、`Exists` 等表达式构造。
- 事务支持提交、回滚和超时回滚；`ODAContext` 和 `DBAccess` 均实现 `IDisposable`。
- 提供 SQL 生成前事件 `OnGenerateSql`、SQL 下发前事件 `OnIssueSql` 和全局执行观察事件 `OnSQLExecuted`。
- SQL 值通过 `ODAParameter` / 列比较构造器绑定；原样 SQL 片段和标识符属于受信开发者接口。

## 仓库结构

| 路径 | 说明 |
|---|---|
| [MYear.ODA](MYear.ODA) | ORM 核心：`DBAccess`、`ODAContext`、`ODACmd`、查询构造器、反射映射等 |
| `MYear.ODA.Adapter.*` | 各数据库的独立适配器项目，详见[数据库适配器](#数据库适配器) |
| [MYear.Demo](MYear.Demo) | WinForms 示例程序，按功能分组演示 ODA 语法 |
| [MYear.ODA.DevTools](MYear.ODA.DevTools) | WinForms 开发工具：生成实体/命令/Context、执行 SQL、数据库复制 |
| [MYear.ODA.Tests](MYear.ODA.Tests) | xUnit 回归测试与 SQLite、MariaDB 集成测试 |
| [docs/SECURITY_AUDIT.md](docs/SECURITY_AUDIT.md) | 安全审查、修复范围、验证记录和残留风险 |
| [MYear.sln](MYear.sln) | Visual Studio 解决方案 |

## 数据库适配器

核心 ORM 不直接依赖某个数据库驱动。业务项目选择所需适配器包即可：

| 数据库 | 适配器与独立说明 | ADO.NET 驱动 | 项目目标框架 |
|---|---|---|---|
| SQLite | [MYear.ODA.Adapter.SQLite](MYear.ODA.Adapter.SQLite/README.md) `SQLite` | Microsoft.Data.Sqlite 10.0.12 | netstandard2.0 |
| SQLite | [MYear.ODA.Adapter.SQLite2](MYear.ODA.Adapter.SQLite2/README.md) `SQLite2` | System.Data.SQLite.Core 1.0.119 | netstandard2.0 |
| MySQL / MariaDB | [MYear.ODA.Adapter.MySql2](MYear.ODA.Adapter.MySql2/README.md) `MySql2`（推荐） | MySqlConnector 2.6.2 | netstandard2.0 |
| MySQL / MariaDB | [MYear.ODA.Adapter.MySql](MYear.ODA.Adapter.MySql/README.md) `MySql` | MySql.Data 26.7.0 | netstandard2.0 |
| SQL Server | [MYear.ODA.Adapter.MsSql](MYear.ODA.Adapter.MsSql/README.md) `MsSQL` | Microsoft.Data.SqlClient 7.1.1 | netstandard2.0 |
| Oracle | [MYear.ODA.Adapter.Oracle](MYear.ODA.Adapter.Oracle/README.md) `Oracle` | Oracle.ManagedDataAccess.Core 23.26.301 | net10.0-windows7.0 |
| PostgreSQL | [MYear.ODA.Adapter.PostgreSQL](MYear.ODA.Adapter.PostgreSQL/README.md) `PostgreSQL` | Npgsql 10.0.3 | net10.0-windows7.0 |
| IBM DB2 | [MYear.ODA.Adapter.DB2](MYear.ODA.Adapter.DB2/README.md) `DB2` | Net.IBM.Data.Db2 10.0.0.200 | net10.0-windows7.0 |
| Microsoft Access | [MYear.ODA.Adapter.Access](MYear.ODA.Adapter.Access/README.md) `OledbAccess` | System.Data.OleDb 10.0.12 | netstandard2.0（实际需 Windows OLE DB 驱动） |
| IBM Informix | [MYear.ODA.Adapter.Informix](MYear.ODA.Adapter.ODBC.Informix/README.md) `OdbcInformix` | System.Data.Odbc 10.0.12 | netstandard2.0 |
| Sybase ASE | [MYear.ODA.Adapter.Sybase](MYear.ODA.Adapter.Sybase/README.md) `Sybase` | AdoNetCore.AseClient 0.19.2 | netstandard2.1 |

说明：

1. 新项目优先选择 `SQLite`（Microsoft.Data.Sqlite）和 `MySql2`（MySqlConnector）；两个 SQLite 适配器、两个 MySQL 适配器的取舍分别见各自的 README。
2. `MySql2` 与 `MySql` 的 `DBMS` 标识不同；其余适配器的 `DBMS` 见各自 README。
3. 当前自动化测试实际覆盖 SQLite 的两种驱动和 MariaDB 上的 `MySql2`。其他适配器已参与解决方案编译，但未连接真实数据库验证，**不能仅凭编译通过视为生产可用**。具体限制见各适配器 README 和审计说明。
4. 本仓库中的适配器项目已通过 `ProjectReference` 引用本地 `MYear.ODA`；以 NuGet 包发布时则改为依赖对应版本的核心包。

## 构建与测试

环境要求：Windows 下使用 .NET SDK 10（当前开发环境为 SDK 11）；WinForms 项目 `MYear.Demo`、`MYear.ODA.DevTools` 只在 Windows 上构建。

```powershell
dotnet restore MYear.sln
dotnet build MYear.sln -c Release
```

测试项目为 [MYear.ODA.Tests.csproj](MYear.ODA.Tests/MYear.ODA.Tests.csproj)，共有 41 个用例：

| 范围 | 用例数 | 内容 |
|---|---:|---|
| 核心回归 | 17 | 条件顺序、全表操作保护、虚拟列参数化、递归注入/环、反射读取器、事务状态等 |
| Microsoft.Data.Sqlite | 8 | CRUD、查询构造、分页、事务、Import、元数据等 |
| System.Data.SQLite | 8 | 同上，验证 `SQLite2` |
| MariaDB / MySqlConnector | 8 | 同上，在真实 MariaDB 服务上执行 |

MariaDB 测试通过环境变量接收凭据，请不要把真实密码写进命令历史或源码：

```powershell
$env:MYEAR_TEST_MARIADB_PASSWORD = '<本机 MariaDB 密码>'
# 可选：MYEAR_TEST_MARIADB_HOST、MYEAR_TEST_MARIADB_PORT、MYEAR_TEST_MARIADB_USER
dotnet test .\MYear.ODA.Tests\MYear.ODA.Tests.csproj -c Release
```

未设置 `MYEAR_TEST_MARIADB_PASSWORD` 时，MariaDB 用例会报告为跳过；SQLite 用例始终运行。每种 MariaDB 测试使用随机命名的临时数据库并在测试后清理，SQLite 使用独立临时文件。

> 最新一次验证记录与当前工作树中可能存在的失败用例，请查看 [安全审查与验证说明](docs/SECURITY_AUDIT.md) 的“验证记录”一节。

## 快速开始

### 1. 引用包

核心包：

```powershell
dotnet add package MYear.ODA --version 3.0.2
```

再按数据库选择一个适配器，例如 MariaDB：

```powershell
dotnet add package MYear.ODA.Adapter.MySql2 --version 3.0.2
```

其他数据库把包名替换为上表中的适配器包。源码联合调试时，直接添加对应项目和 `MYear.ODA` 的 `ProjectReference` 即可。

### 2. 创建上下文

连接字符串从环境变量、用户密钥或密钥管理服务读取，不要硬编码密码：

```csharp
using MYear.ODA;
using MYear.ODA.Adapter;

string connectionString =
    Environment.GetEnvironmentVariable("MYEAR_ODA_CONNECTION")
    ?? throw new InvalidOperationException("Set MYEAR_ODA_CONNECTION first.");

using DBAccess db = new MySql2(connectionString);
using ODAContext ctx = new ODAContext { DBAccess = db };
```

SQLite 可改为：

```csharp
using DBAccess db = new SQLite("Data Source=./app.db;Pooling=True");
```

### 3. 执行查询

`SYS_USER`、`From<SysUser>()` 等强类型入口通常由 [MYear.ODA.DevTools](MYear.ODA.DevTools) 根据数据库结构生成；[MYear.Demo/Gen](MYear.Demo/Gen) 提供了完整示例。

MYear.ODA 基础语法

```csharp
//Lambda查询
List<SYS_ROLE> data = new Context().From<SysRole>()
      .Where(r => r.ROLE_CODE == "Role" & r.CREATED_DATE > DateTime.Now.AddSeconds(-1))
      .Select<SYS_ROLE>(f => [f.AllColumn])
//链式查询
 var U = new Context().GetCmd<SysUser>();
 List<SYS_USER> data = U.Where(U.USER_NAME == "Lambda")
                  .And(U.IS_LOCKED == "N")
                  .And(U.STATUS == "O")
                  .SelectM();

 //insert 
 new Context().From<SysRole>().Insert(r => [r.ROLE_CODE == "USER_ACCOUNT1",
                r.ROLE_NAME == "系统角色",
                r.ROLE_DESC, r.CREATED_BY == "Insert",
                r.LAST_UPDATED_BY == "Insert",
                r.STATUS == "O",
                r.LAST_UPDATED_DATE == DateTime.Now,
                r.CREATED_DATE == DateTime.Now]);
// update 
 new Context().From<SysRole>()
                .Where(r => r.ROLE_CODE == "Role" & r.CREATED_DATE > DateTime.Now.AddSeconds(-30))
                .Update(r => [r.LAST_UPDATED_BY == "update", r.ROLE_NAME == "Update系统角色", r.CREATED_DATE == DateTime.Now]);


```
> 首个示例依赖 DevTools 生成的 `SYS_USER` 模型和 `SYS_USER()` 扩展方法。尚未生成模型前，可先使用第二个 `DBAccess.Select` 示例，或先用开发工具生成代码。

### 4. 开启可回滚操作

```csharp
ctx.BeginTransaction(); // 默认 30 秒超时
try
{
    // 通过 ctx.GetCmd<T>() / ctx.From<T>() 执行插入、更新或删除
    ctx.Commit();
}
catch
{
    ctx.RollBack();
    throw;
}
```

`BeginTransaction(0)`（或负数）按当前实现表示不启用超时计时器；生产环境建议保留超时并显式处理异常回滚。

## MYear.Demo 示例

Demo 是 WinForms 程序，位于 [MYear.Demo](MYear.Demo)，目标框架 `net10.0-windows7.0`。它通过 `[Demo]` 特性自动发现静态示例方法，并按 `FuncType` 显示按钮。

运行方式：

```powershell
dotnet run --project .\MYear.Demo\MYear.Demo.csproj -c Release
```

> Demo 的数据源在 [Gen/BizContext.cs](MYear.Demo/Gen/BizContext.cs) 中固定为当前工作目录下的 SQLite2 文件 `./MYEAR.db`。首次使用前请按 [DBScript/SYS_TABLE.sql](MYear.Demo/DBScript/SYS_TABLE.sql) 准备演示库。Demo 中有删除、清表、主键冲突等破坏性示例，只应指向可丢弃的演示数据库；不要在生产库上运行。

### 示例分组

| 分类 | Demo 按钮（方法名） | 示例文件与关注点 |
|---|---|---|
| **Insert** | `Insert`、`InsertSelect`、`InsertModel`、`Import`、`Lambda` | [InsertDemo.cs](MYear.Demo/InsertDemo.cs)：按列插入、`INSERT ... SELECT` 复制数据、实体插入、1 万行批量导入、Lambda 插入 |
| **UpdateDelete** | `Update`、`UpdateModel`、`UpdateCompute`、`Delete`、`DeleteLambda`、`UpdateLambda` | [UpdateDeleteDemo.cs](MYear.Demo/UpdateDeleteDemo.cs)：条件更新、按非空实体属性更新、`+ - * / %` 字段运算、按条件删除和链式 Lambda 写法 |
| **Select** | `Select`、`SelectM`、`Select<>`、`SelectPaging`、`SelectFirst`、`SelectDynamic`、`Distinct`、`Join`、`List`、`SubQuery`、`Union`、`OrderBy`、`Where`、`GroupByHaving`、`IN/NOT IN`、`Exists/NOT Exists`、`Recursion` | [SelectDemo.cs](MYear.Demo/SelectDemo.cs)：DataTable/实体/动态模型、分页、连接、子查询、联合查询、分组统计、集合/存在判断、树形递归 |
| **Function** | `Function`、`Express`、`VisualColumn`、`UserDefined`、`CaseWhen`（含 `CaseWhenExt`）、`NullDefault`（含 `NullDefaultExt`）、`Case`（含 `CaseExt`）、`Decode`（含 `DecodeExt`）、`MD5` | [FunctionDemo.cs](MYear.Demo/FunctionDemo.cs)：聚合与字符串函数、自定义表达式、虚拟列、数据库函数、条件/空值转换、哈希性能演示 |
| **Advance** | `TransactionSucc`、`TransactionFail`、`ColumnJoin`、`ConvertModel`、`UserSQL`、`Procedure`、`RecommendProcedure` | [Advance.cs](MYear.Demo/Advance.cs)：成功事务、因主键冲突回滚的失败事务、DataTable 计算列、`ODADataReader.ConvertToList<T>`、自定义 SQL、存储过程入口 |
| **Lambda** | `Lambda`、`Select`、`Insert`、`Update`、`Delete`、`Transaction` | **[LambdaExpress.cs](MYear.Demo/LambdaExpress.cs)（新增）**：强类型 Lambda 连接查询、分组/分页、增删改和事务 |

### 如何阅读 Demo

1. 在 Demo 窗口勾选左侧功能分类，右侧显示该分类的示例按钮；点击按钮执行示例。
2. 查询结果绑定到表格；窗口下方显示本次执行的 SQL（由 `ODAContext.OnSQLExecuted` 收集）。
3. 建议先看 `Select` 分类熟悉查询构造，再看 `Insert`、`UpdateDelete`，最后看 `Lambda` 和 `Advance`。
4. [MYear.Demo/Gen](MYear.Demo/Gen) 展示了 DevTools 生成的实体模型、命令类和 `BizContext`；实际业务项目应通过环境变量或密钥管理注入数据库凭据。
5. 部分演示代码使用 C# 12 的集合表达式（如 `[a, b]`）。若项目语言版本较低，可改用 `new[] { a, b }`，两种写法都在新增的 Lambda 示例中出现。

## 新增 Lambda 示例

本节对应 [MYear.Demo/LambdaExpress.cs](MYear.Demo/LambdaExpress.cs) 及 [InsertDemo.cs](MYear.Demo/InsertDemo.cs) 的 `Lambda` 示例。以下代码为便于阅读做了变量命名与省略，原始可运行版本见文件链接。

### 1. 多表 Lambda 查询、分组和分页

```csharp
using MYear.ODA;
using MYear.ODA.Cmd;
using MYear.ODA.Model;

int total = 0;
var data = BizContext.GetContext()
    .From<SysUser>()
    .InnerJoin<SysUserRole>((u, ur) =>
        u.USER_ACCOUNT == ur.USER_ACCOUNT & ur.STATUS == "O")
    .InnerJoin<SysRole>((u, ur, r) =>
        ur.ROLE_CODE == r.ROLE_CODE & r.STATUS == "O")
    .InnerJoin<SysRoleAuthorization>((u, ur, r, ra) =>
        r.ROLE_CODE == ra.ROLE_CODE & ra.IS_FORBIDDEN == "O" & ra.STATUS == "O")
    .Where((u, ur, r, ra) =>
        u.STATUS == "O"
        & (r.ROLE_CODE == "Administrator" | r.ROLE_CODE == "Admin")
        & u.IS_LOCKED == "N")
    .Groupby((u, ur, r, ra) => [r.ROLE_CODE, u.USER_ACCOUNT])
    .Having((u, ur, r, ra) => ra.RESOURCE_ID.Count > 10)
    .OrderbyAsc((u, ur, r, ra) => [ra.RESOURCE_ID.Count])
    .Select(0, 20, out total, (u, ur, r, ra) =>
        [r.ROLE_CODE, u.USER_ACCOUNT, ra.RESOURCE_ID.Count.As("ResourceCount")]);
```

要点：

- `From<T>` 会创建带别名的强类型命令；后续 `InnerJoin<T>` 的 Lambda 参数会依次增加。
- ODA 条件是重载了运算符的列对象，Lambda 中组合多个条件请使用 `&`、`|`，不要使用会短路求值的 `&&`、`||`。
- `Groupby` / `OrderbyAsc` / `Select` 的返回列使用 `IODAColumns[]`；Demo 同时展示了集合表达式 `[...]` 与经典写法 `new[] { ... }`。
- `Select(startIndex, maxRecord, out total, ...)` 同时返回分页数据和总记录数。
- `ra.RESOURCE_ID.Count` 生成聚合列，`.As("ResourceCount")` 为其指定结果列别名。

同一文件中的 `Select()` 按钮演示了等效的 `From<SysUser, SysUserRole, SysRole, SysRoleAuthorization>()` 一次传入多表、再用 `Where/Groupby/Having/OrderbyAsc/Select` 的写法。

### 2. Lambda 插入

```csharp
ODAContext ctx = BizContext.GetContext();
string roleCode = Guid.NewGuid().ToString("N");

ctx.From<SysRole>().Insert(r => [
    r.ROLE_CODE == roleCode,
    r.ROLE_NAME == "系统角色",
    r.ROLE_DESC == "Lambda 插入示例",
    r.STATUS == "O",
    r.CREATED_DATE == DateTime.Now
]);
```

`Insert(Func<T, IODAColumns[]>)` 只插入 Lambda 中列出的列。返回列数组同样可用 `new[] { ... }` 写法；[InsertDemo.cs](MYear.Demo/InsertDemo.cs) 的 `Lambda` 按钮展示了这一兼容形式。

### 3. Lambda 更新与删除

```csharp
// 更新：只写需要修改的列
ctx.From<SysRole>()
    .Where(r => r.ROLE_CODE == roleCode & r.STATUS == "O")
    .Update(r => [
        r.ROLE_NAME == "更新后的角色",
        r.LAST_UPDATED_BY == "Lambda",
        r.LAST_UPDATED_DATE == DateTime.Now
    ]);

// 删除：Where 中必须给出明确过滤条件
ctx.From<SysRole>()
    .Where(r => r.ROLE_CODE == roleCode & r.CREATED_BY == "Lambda")
    .Delete();
```

`Update(Func<T, IODAColumns[]>)` 的列表达式既可以是赋值，也可以是 `r.FAIL_TIMES == r.FAIL_TIMES + 1` 这样的数据库端运算。为避免全表误操作，`Update`、`Delete` 在无筛选条件时默认抛出 `ODAException`；如确有整表操作需求，须显式设置 `ODAContext.CanFullTable = true`。

### 4. Lambda 事务

```csharp
ODAContext ctx = BizContext.GetContext();
ctx.BeginTransaction();
try
{
    string account = Guid.NewGuid().ToString("N");

    ctx.From<SysUser>().Insert(u => [
        u.USER_ACCOUNT == account,
        u.USER_NAME == "事务中的用户",
        u.STATUS == "O",
        u.IS_LOCKED == "N",
        u.CREATED_DATE == DateTime.Now
    ]);

    ctx.From<SysUser>()
        .Where(u => u.USER_ACCOUNT == account & u.IS_LOCKED == "N")
        .Update(u => [u.USER_NAME == "事务中已更新", u.IS_LOCKED == "Y"]);

    ctx.Commit();
}
catch
{
    ctx.RollBack();
    throw; // Demo 为便于展示未重新抛出；业务代码应保留异常以便排查。
}
```

对应的可运行示例是 [LambdaExpress.cs](MYear.Demo/LambdaExpress.cs) 的 `Transaction` 方法。传统的显式列条件事务示例见 [Advance.cs](MYear.Demo/Advance.cs)：

- `TransactionSucc`：普通插入 + 事务内插入/更新 → 提交；
- `TransactionFail`：事务内第一条插入成功，第二条因主键冲突失败 → 回滚，验证第一条也不落库。

## 原开发方式示例与对应 SQL

本节保留原 README 的**原生链式语法（非 Lambda）**开发方式，覆盖 `Context` 构造、简单查询、动态条件、嵌套子查询、递归查询、Insert、Update、Delete、Function 和 Transaction。

代码使用当前版本仍存在的 API，并取自 [MYear.Demo](MYear.Demo) 的对应示例。下面的 SQL 是使用当前 ORM 的 SQL 生成器实际生成的语句（仅增加换行和缩进）；`@T...` 是参数占位符，每段末尾列出绑定值。**实际执行通过参数绑定，不会把这些值拼接进 SQL 字面量**；表别名和参数序号可能随列构造顺序变化，业务代码不应依赖固定编号。

### 1. Context 构造与事件入口

原开发方式通常从专用 `Context : ODAContext` 开始，在构造函数中安装数据库适配器并注册事件，再通过 `BizContext.GetContext()` 或 `new Context()` 创建上下文。

```csharp
using MYear.ODA;
using MYear.ODA.Adapter;

internal sealed class Context : ODAContext
{
    static Context()
    {
        // 每条 SQL 执行后的全局观察入口，可用于审计/诊断。
        ODAContext.OnSQLExecuted += (sender, args) =>
        {
            // args.SQL、args.SqlParams
        };
    }

    public Context()
    {
        string connectionString =
            Environment.GetEnvironmentVariable("MYEAR_ODA_CONNECTION")
            ?? throw new InvalidOperationException("Set MYEAR_ODA_CONNECTION first.");

        this.DBAccess = new SQLite2(connectionString); // 可替换为 MySql2、SQLite 等

        // ODACmd 生成 SQL 前后的事件，可补充列值、审计、路由等。
        this.OnGenerateSql += (sender, args) => { };
        this.OnIssueSql += (sender, args) => { };
    }
}

internal static class BizContext
{
    internal static ODAContext GetContext() => new Context();
}
```

[MYear.Demo/Gen/BizContext.cs](MYear.Demo/Gen/BizContext.cs) 的实际 Demo 版本使用 SQLite2 连接 `./MYEAR.db`；生产项目应将连接串放入环境变量或密钥管理。后续示例沿用原 Demo 的 `BizContext.GetContext()` 风格。

### 2. 简单 Select

```csharp
ODAContext ctx = BizContext.GetContext();
var U = ctx.GetCmd<SysUser>();

object data = U
    .Where(U.USER_NAME == "Lambda")
    .And(U.IS_LOCKED == "N")
    .And(U.STATUS == "O")
    .Select(
        U.USER_ACCOUNT,
        U.USER_PASSWORD.As("PWD"),
        U.USER_NAME,
        U.PHONE_NO,
        U.EMAIL_ADDR,
        U.ADDRESS,
        U.CREATED_DATE);
```

```sql
SELECT T0.USER_ACCOUNT,
       T0.USER_PASSWORD AS PWD,
       T0.USER_NAME,
       T0.PHONE_NO,
       T0.EMAIL_ADDR,
       T0.ADDRESS,
       T0.CREATED_DATE
FROM SYS_USER T0
WHERE T0.USER_NAME = @T1
  AND T0.IS_LOCKED = @T2
  AND T0.STATUS = @T3;
-- 参数绑定：@T1 = 'Lambda'，@T2 = 'N'，@T3 = 'O'
```

只选择需要的列；`.As("PWD")` 给结果列设置别名。`Select(...)` 返回 `DataTable`，`SelectM(...)` 返回默认实体列表，`Select<T>(...)` 可映射到自定义类型。

### 3. 动态增加查询条件

`ODACmd` 是可变查询构造器：先调用 `Where`，再根据业务开关调用 `And` / `Where` 追加条件；条件不成立时不调用，对应谓词就不会出现在 SQL 中。

```csharp
ODAContext ctx = BizContext.GetContext();
var U = ctx.GetCmd<SysUser>();
string userNamePrefix = "张";
bool onlyUnlocked = true;

U.Where(U.STATUS == "O");

if (!string.IsNullOrWhiteSpace(userNamePrefix))
    U.And(U.USER_NAME.ContainLeft(userNamePrefix)); // LIKE '张%'

if (onlyUnlocked)
    U.And(U.IS_LOCKED == "N");

var data = U
    .OrderbyDesc(U.CREATED_DATE)
    .Select(U.USER_ACCOUNT, U.USER_NAME, U.CREATED_DATE);
```

两个可选条件都传入时生成：

```sql
SELECT T0.USER_ACCOUNT, T0.USER_NAME, T0.CREATED_DATE
FROM SYS_USER T0
WHERE T0.STATUS = @T1
  AND T0.USER_NAME LIKE @T2
  AND T0.IS_LOCKED = @T3
ORDER BY T0.CREATED_DATE DESC;
-- 参数绑定：@T1 = 'O'，@T2 = '张%'，@T3 = 'N'
```

若 `onlyUnlocked` 为 `false`，生成的 WHERE 就只有 `T0.STATUS = @T1 AND T0.USER_NAME LIKE @T2`。每个请求应创建新的 `ODACmd`/`ODAContext`，不要把带条件的查询对象跨请求复用。

> 当前工作树中 `Where(A).Or(B).And(C)` 的混合优先级存在已记录回归（见[审查说明](docs/SECURITY_AUDIT.md)）。动态拼接 `Or` 与后续 `And` 时要加明确分组并做 SQL 断言；只用 `And` 追加的上面示例不受影响。

### 4. 嵌套子查询

先用 `ToView(...)` 把一段查询转换成带别名的子查询视图，再用 `ViewColumns` 引用视图列，将它当作普通表参与 JOIN、WHERE 或 SELECT。

```csharp
ODAContext ctx = BizContext.GetContext();
var U = ctx.GetCmd<SysUser>();
var R = ctx.GetCmd<SysRole>();
var UR = ctx.GetCmd<SysUserRole>();
var UA = ctx.GetCmd<SysUserAuthorization>();
var RA = ctx.GetCmd<SysRoleAuthorization>();

var Admin = U
    .InnerJoin(UR, U.USER_ACCOUNT == UR.USER_ACCOUNT, UR.STATUS == "O")
    .InnerJoin(R, UR.ROLE_CODE == R.ROLE_CODE, R.STATUS == "O")
    .Where(U.STATUS == "O")
    .ToView(
        U.USER_ACCOUNT.As("SYS_USER"),
        U.USER_NAME,
        R.ROLE_CODE.As("SYS_ROLE"),
        R.ROLE_NAME);

var data = Admin
    .InnerJoin(UA, UA.USER_ACCOUNT == Admin.ViewColumns[1], UA.IS_FORBIDDEN == "N")
    .InnerJoin(RA, RA.ROLE_CODE == Admin.ViewColumns[2], RA.IS_FORBIDDEN == "N")
    .Where(
        Admin.ViewColumns[0] == "MYEAR_Insert",
        Admin.ViewColumns[2] == "Administrator")
    .Select();
```

```sql
SELECT *
FROM (
    SELECT T0.USER_ACCOUNT AS SYS_USER,
           T0.USER_NAME,
           T1.ROLE_CODE AS SYS_ROLE,
           T1.ROLE_NAME
    FROM SYS_USER T0
    INNER JOIN SYS_USER_ROLE T2
        ON T0.USER_ACCOUNT = T2.USER_ACCOUNT
       AND T2.STATUS = @T7
    INNER JOIN SYS_ROLE T1
        ON T2.ROLE_CODE = T1.ROLE_CODE
       AND T1.STATUS = @T8
    WHERE T0.STATUS = @T9
) T6
INNER JOIN SYS_USER_AUTHORIZATION T3
    ON T3.USER_ACCOUNT = T6.USER_NAME
   AND T3.IS_FORBIDDEN = @T10
INNER JOIN SYS_ROLE_AUTHORIZATION T4
    ON T4.ROLE_CODE = T6.SYS_ROLE
   AND T4.IS_FORBIDDEN = @T11
WHERE T6.SYS_USER = @T12
  AND T6.SYS_ROLE = @T13;
-- 参数绑定：@T7='O'，@T8='O'，@T9='O'，@T10='N'，@T11='N'，
--           @T12='MYEAR_Insert'，@T13='Administrator'
```

`ToView` 的参数顺序就是 `ViewColumns` 的索引顺序；子查询字段需要别名以便外层按名称引用。

### 5. 递归查询（Tree）

`Tree(...)` 接收起始筛选表达式、父列、子列、路径列、连接符和最大深度。它在取回基础数据后于内存中递归组装路径，因此 SQL 只执行一次普通 `SELECT`，**不会生成** `START WITH ... CONNECT BY` 或 `WITH RECURSIVE`。递归所需字段必须全部出现在 `Select`/`SelectM` 的结果中。

```csharp
ODAContext ctx = BizContext.GetContext();
var RS = ctx.GetCmd<SysResource>();

var rlt = RS
    .Where(RS.STATUS == "O", RS.RESOURCE_TYPE == "MENU")
    .Tree(
        RS.RESOURCE_NAME.ColumnName + "='根菜单'",
        RS.PARENT_ID.ColumnName, // 父列
        RS.ID.ColumnName,        // 子列
        "MENU_PATH",             // 路径列
        "->",                    // 路径连接符
        10)                      // 深度上限，允许 1~32
    .Select(
        RS.RESOURCE_NAME.As("MENU_PATH"),
        RS.ID,
        RS.PARENT_ID,
        RS.RESOURCE_NAME,
        RS.RESOURCE_TYPE,
        RS.RESOURCE_SCOPE,
        RS.RESOURCE_LOCATION,
        RS.RESOURCE_INDEX);
```

```sql
SELECT T0.RESOURCE_NAME AS MENU_PATH,
       T0.ID,
       T0.PARENT_ID,
       T0.RESOURCE_NAME,
       T0.RESOURCE_TYPE,
       T0.RESOURCE_SCOPE,
       T0.RESOURCE_LOCATION,
       T0.RESOURCE_INDEX
FROM SYS_RESOURCE T0
WHERE T0.STATUS = @T1
  AND T0.RESOURCE_TYPE = @T2;
-- 参数绑定：@T1 = 'O'，@T2 = 'MENU'
-- MENU_PATH 的初始值由查询返回的 RESOURCE_NAME 填充，随后在内存中递归拼接父路径。
```

起始表达式是 `DataTable.Select` 的表达式语法；字段名包含保留字或特殊字符时使用方括号，例如 `[STATUS]='O'`。反向从叶子到根时交换父列/子列参数。完整 Demo 及正反方向示例见 [SelectDemo.cs](MYear.Demo/SelectDemo.cs) 的 `Recursion`。

### 6. Insert（只插入指定列）

```csharp
ODAContext ctx = BizContext.GetContext();
var U = ctx.GetCmd<SysUser>();

U.Insert(
    U.STATUS == "O",
    U.CREATED_BY == "Insert",
    U.LAST_UPDATED_BY == "User1",
    U.LAST_UPDATED_DATE == new DateTime(2026, 12, 29, 10, 0, 0),
    U.EMAIL_ADDR == "demo@example.com",
    U.USER_ACCOUNT == "MYEAR_Insert",
    U.USER_NAME == "多年",
    U.FE_MALE == "M",
    U.FAIL_TIMES == 0,
    U.IS_LOCKED == "N");
```

```sql
INSERT INTO SYS_USER
    (STATUS, CREATED_BY, LAST_UPDATED_BY, LAST_UPDATED_DATE, EMAIL_ADDR,
     USER_ACCOUNT, USER_NAME, FE_MALE, FAIL_TIMES, IS_LOCKED)
VALUES
    (@T1, @T2, @T3, @T4, @T5, @T6, @T7, @T8, @T9, @T10);
-- 参数绑定：@T1='O'，@T2='Insert'，@T3='User1'，@T4=2026-12-29 10:00:00 (DateTime)，
--           @T5='demo@example.com'，@T6='MYEAR_Insert'，@T7='多年'，@T8='M'，
--           @T9=0，@T10='N'
```

没有列出的字段不会出现在 INSERT 中，由数据库默认值或可空规则处理。按实体插入时，属性为 `null` 的字段会被忽略；`INSERT ... SELECT`、实体插入和批量导入见 [InsertDemo.cs](MYear.Demo/InsertDemo.cs)。

### 7. Update

```csharp
ODAContext ctx = BizContext.GetContext();
var U = ctx.GetCmd<SysUser>();

U.Where(
    U.LAST_UPDATED_BY == "InsertModel",
    U.IS_LOCKED == "N",
    U.STATUS == "O",
    U.EMAIL_ADDR.IsNotNull)
 .Update(
    U.USER_NAME == "新的名字",
    U.IS_LOCKED == "Y");
```

```sql
UPDATE SYS_USER
SET USER_NAME = @T1,
    IS_LOCKED = @T2
WHERE LAST_UPDATED_BY = @T3
  AND IS_LOCKED = @T4
  AND STATUS = @T5
  AND EMAIL_ADDR IS NOT NULL;
-- 参数绑定：@T1='新的名字'，@T2='Y'，@T3='InsertModel'，@T4='N'，@T5='O'
```

更新表达式也可以引用列做数据库端运算：

```csharp
ODAContext ctx = BizContext.GetContext();
var U = ctx.GetCmd<SysUser>();
U.Where(U.CREATED_BY == "Lambda", U.IS_LOCKED == "N", U.EMAIL_ADDR.IsNotNull)
 .Update(
    U.FAIL_TIMES == U.FAIL_TIMES + 1,
    U.USER_NAME == U.USER_ACCOUNT + U.EMAIL_ADDR);
```

```sql
UPDATE SYS_USER
SET FAIL_TIMES = FAIL_TIMES + @T1,
    USER_NAME = USER_ACCOUNT + EMAIL_ADDR
WHERE CREATED_BY = @T2
  AND IS_LOCKED = @T3
  AND EMAIL_ADDR IS NOT NULL;
-- 参数绑定：@T1=1，@T2='Lambda'，@T3='N'
```

`Update(new SYS_USER { ... })` 是模型更新写法：只更新非 `null` 属性，仍应先 `Where(...)` 给出范围（见 [UpdateDeleteDemo.cs](MYear.Demo/UpdateDeleteDemo.cs)）。

### 8. Delete

```csharp
ODAContext ctx = BizContext.GetContext();
var U = ctx.GetCmd<SysUser>();

var data = U
    .Where(
        U.USER_ACCOUNT.ContainLeft("User1"),
        U.IS_LOCKED == "N",
        U.EMAIL_ADDR.IsNotNull)
    .Delete();
```

```sql
DELETE FROM SYS_USER
WHERE USER_ACCOUNT LIKE @T1
  AND IS_LOCKED = @T2
  AND EMAIL_ADDR IS NOT NULL;
-- 参数绑定：@T1='User1%'，@T2='N'
```

无 WHERE 的 `Delete`/`Update` 默认被核心保护拒绝；确有整表操作需求时显式设置 `ctx.CanFullTable = true`。删除前建议在同一事务中验证影响范围或备份。

### 9. Function（数据库函数与虚拟列）

内置函数由列属性带出，自动生成相应聚合/标量函数 SQL：

```csharp
ODAContext ctx = BizContext.GetContext();
var U = ctx.GetCmd<SysUser>();

var data = U
    .Where(U.STATUS == "O", U.IS_LOCKED == "N")
    .Groupby(U.USER_ACCOUNT)
    .Select(
        U.Function.Count.As("CountAll"),
        U.USER_ACCOUNT.Count.As("CountOne"),
        U.USER_ACCOUNT.Upper.As("UPPER_ACC"),
        U.USER_ACCOUNT.Lower.As("LOWER_ACC"));
```

```sql
SELECT COUNT(*) AS CountAll,
       COUNT(T0.USER_ACCOUNT) AS CountOne,
       UPPER(T0.USER_ACCOUNT) AS UPPER_ACC,
       LOWER(T0.USER_ACCOUNT) AS LOWER_ACC
FROM SYS_USER T0
WHERE T0.STATUS = @T1
  AND T0.IS_LOCKED = @T2
GROUP BY T0.USER_ACCOUNT;
-- 参数绑定：@T1='O'，@T2='N'
```

`Function.VisualColumn` 用参数绑定创建虚拟列，值作为数据返回而不是拼入 SQL 文本：

```csharp
ODAContext ctx = BizContext.GetContext();
var U = ctx.GetCmd<SysUser>();
var data = U
    .Where(U.STATUS == "O", U.IS_LOCKED == "N")
    .Select(
        U.Function.VisualColumn("HELLO").As("STRING_COLUMN"),
        U.Function.VisualColumn(new DateTime(2026, 12, 29, 10, 0, 0)).As("APPLICATION_DATETIME"),
        U.Function.VisualColumn(0).As("DIGIT_COLUMN"));
```

```sql
SELECT @T1 AS STRING_COLUMN,
       @T2 AS APPLICATION_DATETIME,
       @T3 AS DIGIT_COLUMN
FROM SYS_USER T0
WHERE T0.STATUS = @T4
  AND T0.IS_LOCKED = @T5;
-- 参数绑定：@T1='HELLO'，@T2=2026-12-29 10:00:00 (DateTime)，@T3=0，@T4='O'，@T5='N'
```

`Function.Express("1+1").As("COMPUTED")` 可加入原始 SQL 表达式／数据库函数，但属于**受信 SQL**接口。`CaseWhen`、`Case`、`Decode`、`NullDefault` 与 `CreateFunc` 的示例见 [FunctionDemo.cs](MYear.Demo/FunctionDemo.cs)。

### 10. Transaction（原生链式写法）

事务中的 DML 继续使用相同 `ODAContext`，因此共享同一个事务连接；`BeginTransaction()` 默认超时 30 秒（`BeginTransaction(seconds)` 可调整）。

```csharp
ODAContext ctx = BizContext.GetContext();
ctx.BeginTransaction();

try
{
    var U = ctx.GetCmd<SysUser>();
    U.Where(U.USER_ACCOUNT == "User1", U.IS_LOCKED == "N", U.STATUS == "O")
     .Update(U.USER_NAME == "新的名字", U.IS_LOCKED == "Y");

    var U1 = ctx.GetCmd<SysUser>();
    U1.Insert(
        U1.STATUS == "O",
        U1.USER_ACCOUNT == "Nyear",
        U1.USER_NAME == "多年",
        U1.IS_LOCKED == "N");

    ctx.Commit();
}
catch
{
    ctx.RollBack();
    throw;
}
```

事务内执行的 DML SQL：

```sql
-- 事务开始/结束由 ADO.NET 数据提供程序执行（ODA 不生成固定的 BEGIN 文本）；
-- 下面两条 DML 在同一个 IDbTransaction 中执行。
UPDATE SYS_USER
SET USER_NAME = @T2,
    IS_LOCKED = @T3
WHERE USER_ACCOUNT = @T4
  AND IS_LOCKED = @T5
  AND STATUS = @T6;
-- 参数绑定：@T2='新的名字'，@T3='Y'，@T4='User1'，@T5='N'，@T6='O'

INSERT INTO SYS_USER (STATUS, USER_ACCOUNT, USER_NAME, IS_LOCKED)
VALUES (@T7, @T8, @T9, @T10);
-- 参数绑定：@T7='O'，@T8='Nyear'，@T9='多年'，@T10='N'

-- 全部成功：COMMIT（ctx.Commit()）；任一异常：ROLLBACK（ctx.RollBack()）。
```

`TransactionSucc` / `TransactionFail` 的可运行版本见 [Advance.cs](MYear.Demo/Advance.cs)：失败事务中第二条插入触发主键冲突，`RollBack()` 后第一条插入也不落库。

## 常用写法速查

### 查询与条件

```csharp
var U = ctx.SYS_USER();

var data = U
    .Where(U.STATUS == "O", U.IS_LOCKED == "N")
    .And(U.EMAIL_ADDR.IsNotNull)
    .Where(U.USER_ACCOUNT.In("User1", "User2", "User3"))
    .OrderbyDesc(U.CREATED_DATE)
    .Select(U.USER_ACCOUNT, U.USER_NAME, U.EMAIL_ADDR);
```

条件支持 `==`、`!=`、`>`、`>=`、`<`、`<=`、`Like`、`NotLike`、`Contain`、`ContainLeft`、`ContainRight`、`In`、`NotIn`、`IsNull`、`IsNotNull`，以及 `+ - * / %` 字段运算。值通过参数绑定，不拼进 SQL 字面量。

### 分页、排序和计数

```csharp
int total = 0;
var page = ctx.SYS_USER()
    .Where(U.CREATED_BY == "Import")
    .OrderbyAsc(U.USER_ACCOUNT)
    .SelectM(0, 20, out total, U.USER_ACCOUNT, U.USER_NAME);

int count = ctx.SYS_USER().Where(U.STATUS == "O").Count();
```

### 连接、子查询和联合查询

```csharp
var U = ctx.SYS_USER();
var R = ctx.SYS_ROLE();
var UR = ctx.SYS_USER_ROLE();

var roles = U
    .InnerJoin(UR, U.USER_ACCOUNT == UR.USER_ACCOUNT, UR.STATUS == "O")
    .LeftJoin(R, UR.ROLE_CODE == R.ROLE_CODE, R.STATUS == "O")
    .Where(U.STATUS == "O")
    .Select(U.USER_ACCOUNT, R.ROLE_CODE, R.ROLE_NAME);
```

`ToView` 可把查询转为子查询视图，再参与连接或 `Union`；`In(cmd, column)` 生成 `IN (SELECT ...)`；`Function.Exists(...)` 生成 `EXISTS`。完整示例见 [SelectDemo.cs](MYear.Demo/SelectDemo.cs)。

### 实体插入、更新与导入

```csharp
var U = ctx.GetCmd<SysUser>();

U.Insert(new SYS_USER
{
    USER_ACCOUNT = "demo_user",
    USER_NAME = "演示用户",
    STATUS = "O",
    IS_LOCKED = "N",
    CREATED_DATE = DateTime.Now
});

U.Where(U.USER_ACCOUNT == "demo_user", U.STATUS == "O")
 .Update(new SYS_USER { USER_NAME = "新名字", IS_LOCKED = "N" });
```

按实体更新时，为 `null` 的属性不会进入 `SET` 子句，因此需要更新为 NULL 的字段应使用显式列条件更新。批量导入可先准备列名对应的 `DataTable`，再：

```csharp
var users = ctx.GetCmd<SYSUser>();
bool ok = users.Import(dataTable);
```

DataTable 中与生成列同名的列会被导入；具体列和类型见 [InsertDemo.cs](MYear.Demo/InsertDemo.cs) 的 `Import` 与 `Advance.cs` 的 `ConvertModel`。

### 函数、空值与条件转换

```csharp
var U = ctx.SYS_USER();

var summary = U.Where(U.STATUS == "O")
    .Groupby(U.USER_ACCOUNT)
    .Select(
        U.USER_ACCOUNT,
        U.USER_ACCOUNT.Count.As("USER_COUNT"),
        U.USER_ACCOUNT.Upper.As("UPPER_ACCOUNT"),
        U.Function.NullDefault(U.ADDRESS, "未填写").As("ADDRESS")
    );
```

还支持 `CaseWhen(...).When(...).Then(...).Else(...).End()` 和 `Decode` 等链式写法；`NullDefault` 也有列扩展写法 `U.ADDRESS.NullDefault("未填写")`。各数据库函数兼容性不同，`Function.Express` / `CreateFunc` 的 SQL 方言由调用者负责。

### 自定义 SQL 与参数

```csharp
var sql = ctx.GetCmd<SQLCmd>();
var result = sql.Select(
    "SELECT * FROM SYS_USER WHERE USER_ACCOUNT = @account AND STATUS = @status",
    ODAParameter.CreateParam("@account", "User1"),
    ODAParameter.CreateParam("@status", "O"));
```

### Lambda语法支持
```csharp
       ///Lambda语法支持最多九个表连接查询
            int total = 0;
            var data = new Context().From<SysUser>()
                .InnerJoin<SysUserRole>((u, ur) => u.USER_ACCOUNT == ur.USER_ACCOUNT & ur.STATUS == "O")
                 .InnerJoin<SysRole>((u, ur, r) => ur.ROLE_CODE == r.ROLE_CODE & r.STATUS == "O")
                 .InnerJoin<SysRoleAuthorization>((u, ur, r, ra) => r.ROLE_CODE == ra.ROLE_CODE & ra.IS_FORBIDDEN == "O" & ra.STATUS == "O")
                 .Where((u, ur, r, ra) => u.STATUS == "O" & (r.ROLE_CODE == "Administrator" | r.ROLE_CODE == "Admin") & u.IS_LOCKED == "N")
                 .Groupby((u, ur, r, ra) => [r.ROLE_CODE, u.USER_ACCOUNT])
                 .Having((u, ur, r, ra) => ra.RESOURCE_ID.Count > 10)
                 .OrderbyAsc((u, ur, r, ra) => [ra.RESOURCE_ID.Count])
                 .Select(0, 20, out total, (u, ur, r, ra) => [r.ROLE_CODE, u.USER_ACCOUNT, ra.RESOURCE_ID.Count.As("ResourceCount")]);
            return data;
```
```sql
    SELECT COUNT(*) AS TOTAL_RECORD FROM (SELECT T2.ROLE_CODE,T0.USER_ACCOUNT,COUNT(T3.RESOURCE_ID) AS ResourceCount 
    FROM SYS_USER T0 
    INNER JOIN SYS_USER_ROLE T1 ON (T0.USER_ACCOUNT = T1.USER_ACCOUNT AND T1.STATUS = 'O') 
    INNER JOIN SYS_ROLE T2 ON (T1.ROLE_CODE = T2.ROLE_CODE AND T2.STATUS = 'O') 
    INNER JOIN SYS_ROLE_AUTHORIZATION T3 ON (T2.ROLE_CODE = T3.ROLE_CODE AND T3.IS_FORBIDDEN = 'O' AND T3.STATUS = 'O') 
    WHERE (T0.STATUS = 'O' AND (T2.ROLE_CODE = 'Administrator' OR T2.ROLE_CODE = 'Admin') AND T0.IS_LOCKED = 'N') 
    GROUP BY T2.ROLE_CODE,T0.USER_ACCOUNT HAVING COUNT(T3.RESOURCE_ID) > 10) T14

```
也可以使用 `Update`、`Insert`、`Delete` 等 `SQLCmd` 方法。`SQLCmd`、`Function.Express` 和 `DBAccess.GetExpressResult` 接受原样 SQL，**不能传入不可信输入**。

### 观察 SQL 和扩展执行流程

```csharp
ctx.OnGenerateSql += (sender, args) =>
{
    // args.Type: Insert / Update / Delete / Select / ...
};
ctx.OnIssueSql += (sender, args) =>
{
    // 可在执行前切换 DBAccess（如读写分离）、审计或拒绝请求
};
```

全局的 `ODAContext.OnSQLExecuted` 为静态事件，适合统一日志/监控；使用完毕或关闭窗口时应解除订阅。`ctx.LastSQL`、`ctx.SQLParams`、`ctx.DebugSQL` 可用于调试，但 `DebugSQL` 只用于显示，不能当作可执行 SQL。

## 安全与兼容性约定

- **参数化优先**：业务值使用列比较、`ODAParameter` 或 `Select(sql, params)`；表名、列名、排序和原样 SQL 片段属于受信代码/配置。
- **字符串保真**：适配器不会自动 `Trim` 字符串，也不会把空串/纯空白改成 NULL，由数据库列类型和业务校验决定。
- **全表保护**：无 WHERE 的 `Update/Delete` 默认被拒绝。确有需要时在对应 `ODAContext` 上设置 `CanFullTable = true`，并尽量只对可丢弃的测试数据使用。
- **资源释放**：`DBAccess` 和 `ODAContext` 均支持 `using`；事务结束后会清理事务状态。
- **凭据管理**：连接串通过环境变量、`dotnet user-secrets`、系统凭据存储或部署平台密钥服务注入；不要写入源码、README、日志或生成的 Context。
- **原始 SQL 风险**：`SQLCmd`、`Function.Express`、`GetExpressResult` 用于受信 SQL/数据库方言表达式；如果 SQL 必须来自外部，应先经过严格白名单/解析而非只做字符串转义。
- **适配器边界**：各适配器对分页、元数据、批量导入、存储过程、零日期和标识符的处理不同，使用前阅读对应 README 的“兼容性与已知限制”。

更详细的漏洞分析、修复记录和未验证风险见 [docs/SECURITY_AUDIT.md](docs/SECURITY_AUDIT.md)。

## 开发工具

[MYear.ODA.DevTools](MYear.ODA.DevTools) 是 Windows WinForms 工具（`net10.0-windows10.0.17763.0`），主要功能：

1. **ORM 代码生成**：选择表/视图，生成实体模型、`ODACmd` 命令类和 `Context`；生成器校验 C# 标识符与类型映射。
2. **SQL 编辑与执行**：连接数据库、浏览对象树、执行 SQL、查看结果。
3. **数据库复制/建表脚本**：按 `DbType.json` 做跨库数据类型映射并导出建表脚本。

界面预览（从原 README 的内嵌截图整理为独立图片文件）：

| ORM 代码生成 | SQL 编辑器 | 数据库复制 |
|---|---|---|
| ![ORM 代码生成](docs/images/devtools-codegen.png) | ![SQL 编辑器](docs/images/devtools-sql-editor.png) | ![数据库复制](docs/images/devtools-dbcopy.png) |

工具生成的 Context 默认从环境变量 **`MYEAR_ODA_CONNECTION`** 读取连接字符串，不把密码嵌入源码。连接历史只保存在进程内存中。DevTools 的 SQL 命令是受信开发者功能，可执行任意 SQL；数据库复制可能执行 `DROP TABLE` 和清表，请先备份并确认目标连接。

## 文档与许可

- 根 README：解决方案概览、构建、Demo 索引和通用用法。
- 适配器 README：位于各 `MYear.ODA.Adapter.*` 项目根目录，并作为对应 NuGet 包的自述文件打包。
- [安全审查与验证说明](docs/SECURITY_AUDIT.md)：详细审计、验证命令与残留风险。
- [MYear.Demo](MYear.Demo)：可直接运行的示例源码是 API 行为的最具体说明。

本项目使用 [MIT License](LICENSE)。
