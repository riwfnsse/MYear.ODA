# MYear.ODA.Adapter.MySql2

基于 **MySqlConnector** 的 MySQL / MariaDB 适配器，类名 `MySql2`。这是新项目访问 MySQL 或 MariaDB 时**优先推荐**的适配器，也是当前仓库中经过真实 MariaDB 集成测试的 MySQL 适配器。

[返回主 README](../README.md) · [安全审查与验证说明](../docs/SECURITY_AUDIT.md)

## 包信息

| 项目 | 值 |
|---|---|
| NuGet 包 | `MYear.ODA.Adapter.MySql2` |
| 命名空间 / 类 | `MYear.ODA.Adapter.MySql2` |
| `DBMS` | `MySql2`（开发工具的映射会自动归一到 `MySql`） |
| ADO.NET 驱动 | `MySqlConnector` 2.6.2 |
| 目标框架 | `netstandard2.0` |
| 参数占位符 | `@name` |
| 标识符引用 | 反引号 `` `name` `` |
| 分页语法 | `LIMIT StartIndex, MaxRecord` |

## 与 MySql（MySql.Data）适配器的区别

- `MySql2` 使用 MIT 许可的社区驱动 **MySqlConnector**，不依赖 Oracle 的 MySql.Data 程序集；本仓库推荐新项目使用它。
- [MySql 适配器](../MYear.ODA.Adapter.MySql/README.md) 使用 Oracle 官方 **MySql.Data**，适合已有代码/驱动特性依赖该包的场景。
- 两个适配器对外都继承 `DBAccess` 并提供相同的 ODA 查询语法，但 `DBMS` 标识、驱动类型和部分日期/元数据行为不同，不能在同一 `DbType.json` 映射中混为一谈。

## 安装与引用

```powershell
dotnet add package MYear.ODA --version 3.0.2
dotnet add package MYear.ODA.Adapter.MySql2 --version 3.0.2
```

## 连接配置

```csharp
using MYear.ODA;
using MYear.ODA.Adapter;

string connectionString =
    Environment.GetEnvironmentVariable("MYEAR_MARIADB_CONNECTION")
    ?? throw new InvalidOperationException("Set MYEAR_MARIADB_CONNECTION first.");

using DBAccess db = new MySql2(connectionString);
using ODAContext ctx = new ODAContext { DBAccess = db };
```

连接串示例（密码请用占位符，不要提交真实值）：

```text
Server=localhost;Port=3306;User ID=oda_app;Password=<secret>;Database=app;SslMode=Preferred;Pooling=True;
```

常用关键字：`Server`、`Port`、`User ID`、`Password`、`Database`、`SslMode`、`Pooling`、`Connection Timeout`、`Default Command Timeout`。本地测试若服务端只允许明文连接才考虑 `SslMode=None`；生产环境建议启用 TLS 并验证服务端证书。

## 最小示例

```csharp
using System.Data;
using MYear.ODA;
using MYear.ODA.Adapter;

using DBAccess db = new MySql2(connectionString);
db.ExecuteSQL(
    "CREATE TABLE IF NOT EXISTS APP_ITEM (ID INT PRIMARY KEY, NAME VARCHAR(200) NOT NULL) " +
    "ENGINE=InnoDB DEFAULT CHARSET=utf8mb4");

db.ExecuteSQL(
    "INSERT INTO APP_ITEM (ID, NAME) VALUES (@id, @name)",
    ODAParameter.CreateParam("@id", 1),
    ODAParameter.CreateParam("@name", "O'Reilly"));

DataTable rows = db.Select(
    "SELECT ID, NAME FROM APP_ITEM WHERE ID = @id ORDER BY ID",
    ODAParameter.CreateParam("@id", 1));
```

`ODAContext.GetCmd<T>()` / `From<T>()` 的 ORM 用法与数据库无关，示例见[根 README 的常用写法](../README.md#常用写法速查)和 [MYear.Demo](../MYear.Demo)。

## 能力范围

| 能力 | 说明 |
|---|---|
| 查询、Lambda、CRUD、事务 | 使用核心实现；SQL 值参数化 |
| 分页 | `LIMIT StartIndex, MaxRecord` |
| 表/视图/列/主键元数据 | 读取 `INFORMATION_SCHEMA`，主键按 `ORDINAL_POSITION` 排序 |
| 日期时间 | 参数绑定为 `MySqlDbType.DateTime`；业务时间建议使用 UTC 并明确列类型 |
| 序列 | 使用通用 `SEQUENCE_TABLE(SEQUENCE_NAME, CURRENCE_VALUE, SETVAL)`，在事务内 UPDATE 后 SELECT |
| 存储过程元数据 | `GetUserProcedure` / `GetUserProcedureArguments` 当前返回 `null`（未实现元数据发现） |
| 批量导入 | 无二进制列时 `MySqlBulkLoader`（LOCAL INFILE）；含 `OBinary` 时回退基类逐行参数化 `Import` |

序列表示例：

```sql
CREATE TABLE SEQUENCE_TABLE (
  SEQUENCE_NAME VARCHAR(200) PRIMARY KEY,
  CURRENCE_VALUE BIGINT NOT NULL,
  SETVAL BIGINT NOT NULL
) ENGINE=InnoDB;
```

## 重要限制与使用建议

1. **批量导入需单独验证**：`MySqlBulkLoader` 路径依赖 `AllowLoadLocalInfile=true`（且服务端允许 local infile），并把数据写入临时 CSV；当前实现只对包含逗号的字符串做简单引号处理，NULL 与空串、换行/单独引号、区域格式、异常信息返回等存在已知边界。除含 `OBinary` 会自动回退基类外，对含引号、换行、首尾空白、NULL 的生产导入，应先小批量验证或改用事务内的参数化 `Insert`/自定义导入。`Import` 返回 `false` 时可能是驱动异常被吞掉，不要静默忽略。
2. **零日期**：不要依赖 MySQL 的 `0000-00-00` 零日期与 `Allow Zero Datetime`；请使用合法的 `DATE/DATETIME` 值。当前 DataTable 结果对提供程序 `MySqlDateTime` 的零值没有完整转换保障。
3. **标识符与排序**：虽然 ORM 生成常用列名，手写 SQL 或元数据名称请使用 `QuoteIdentifier` / 受信标识符；不要传用户输入当表名或 ORDER BY。
4. **连接生命周期**：`DBAccess` 缓存自身连接，不要与另一个 `ODAContext` 并发共享同一适配器；应 `using` 释放。命令结束会关闭非事务连接（连接池可复用）。
5. **字符集与大小写**：MariaDB/MySQL 的数据库、表、列大小写行为受 `lower_case_table_names` 和排序规则影响；表名与连接串统一使用 `utf8mb4` 以支持 emoji。旧库 `utf8` 可能实际是 `utf8mb3`。
6. **存储过程**：核心通过 `Procedure` 调用后端对象；本适配器当前不提供存储过程参数元数据发现。
7. **原样 SQL**：`SQLCmd`、`ExecuteSQL`、`GetExpressResult`、`Function.Express` 必须只接收受信 SQL。

## 测试与验证

[MYear.ODA.Tests](../MYear.ODA.Tests) 的 `MariaDbIntegrationTests` 使用本适配器对真实 MariaDB（本次环境为 11.8.9）执行 CRUD、条件、分页、回滚/提交、带 Unicode/引号/换行/空值/二进制的导入、虚拟列、序列和元数据查询。测试通过环境变量 `MYEAR_TEST_MARIADB_PASSWORD`（以及可选 `MYEAR_TEST_MARIADB_HOST/PORT/USER`）启用，每次创建并清理随机临时数据库。具体运行结果和当前失败项见[审计验证记录](../docs/SECURITY_AUDIT.md)。
