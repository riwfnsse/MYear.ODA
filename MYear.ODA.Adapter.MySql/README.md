# MYear.ODA.Adapter.MySql

基于 **MySQL 官方 ADO.NET 驱动 MySql.Data** 的 MySQL / MariaDB 适配器，类名 `MySql`。用于已经依赖 `MySql.Data` 或需要其专有类型的项目；新项目建议优先选择 [MySql2（MySqlConnector）](../MYear.ODA.Adapter.MySql2/README.md)。

[返回主 README](../README.md) · [安全审查与验证说明](../docs/SECURITY_AUDIT.md)

## 包信息

| 项目 | 值 |
|---|---|
| NuGet 包 | `MYear.ODA.Adapter.MySql` |
| 命名空间 / 类 | `MYear.ODA.Adapter.MySql` |
| `DBMS` | `MySql` |
| ADO.NET 驱动 | `MySql.Data` 26.7.0 |
| 目标框架 | `netstandard2.0` |
| 参数占位符 | `@name` |
| 标识符引用 | 反引号 `` `name` `` |
| 分页语法 | `LIMIT StartIndex, MaxRecord` |

## 适用建议

- 已有项目使用 `MySql.Data.MySqlClient`、`MySqlDateTime`、`MySqlGeometry` 或 Oracle 官方驱动特有的连接选项时，保留本适配器。
- 需要更轻的 MIT 许可驱动、期待现代 MySQL/MariaDB 兼容性时，使用 `MySql2`。
- 两者不能同时作为同一个 `ODAContext` 的主适配器；选择其中一个并保持依赖清晰。

## 安装与引用

```powershell
dotnet add package MYear.ODA --version 3.0.2
dotnet add package MYear.ODA.Adapter.MySql --version 3.0.2
```

若测试项目目标框架为 `net10.0`，还原 `MySql.Data` 会额外解析 `System.Diagnostics.EventLog` 等依赖；离线/受限环境需确认包缓存完整。仓库的 MariaDB 自动化测试目前只引用 `MySql2`。

## 连接配置

```csharp
using MYear.ODA;
using MYear.ODA.Adapter;

string connectionString =
    Environment.GetEnvironmentVariable("MYEAR_MYSQL_CONNECTION")
    ?? throw new InvalidOperationException("Set MYEAR_MYSQL_CONNECTION first.");

using DBAccess db = new MySql(connectionString);
using ODAContext ctx = new ODAContext { DBAccess = db };
```

连接串示例：

```text
Server=localhost;Port=3306;User ID=oda_app;Password=<secret>;Database=app;Charset=utf8mb4;SslMode=Preferred;Pooling=true;
```

不要照搬旧示例中的 `Old Guids=true`、`Allow Zero Datetime=True` 或过时的 `utf8` 字符集；它们分别影响 GUID、日期和 4 字节 Unicode 支持。

## 最小示例

```csharp
using MYear.ODA;
using MYear.ODA.Adapter;

using DBAccess db = new MySql(connectionString);
var dt = db.Select(
    "SELECT ID, NAME FROM APP_ITEM WHERE ID = @id",
    ODAParameter.CreateParam("@id", 1));

db.ExecuteSQL(
    "UPDATE APP_ITEM SET NAME = @name WHERE ID = @id",
    ODAParameter.CreateParam("@name", "更新后的名称"),
    ODAParameter.CreateParam("@id", 1));
```

完整的 `ODACmd`/Lambda/事务语法与驱动无关，见[根 README](../README.md#常用写法速查)和 [MYear.Demo](../MYear.Demo)。

## 能力范围

| 能力 | 说明 |
|---|---|
| 查询、Lambda、CRUD、事务 | 由核心实现 |
| 分页 | `LIMIT StartIndex, MaxRecord` |
| 表/视图/列/主键元数据 | `INFORMATION_SCHEMA`，主键按序号排序 |
| 序列 | 通用 `SEQUENCE_TABLE(SEQUENCE_NAME, CURRENCE_VALUE, SETVAL)`，事务内递增并读取 |
| 存储过程元数据 | 当前返回 `null`（未实现元数据发现） |
| 批量导入 | 不含 `OBinary` 时使用 `MySqlBulkLoader`+临时 CSV；含 `OBinary` 时回退基类逐行参数化导入 |

## 重要限制

1. **未纳入本仓库的真实 MariaDB 自动化测试**：本适配器参与整个解决方案编译，但当前 `MYear.ODA.Tests` 的 MariaDB 用例使用 `MySql2`/MySqlConnector。使用前请在目标 MariaDB/MySQL 版本上完成 CRUD、事务、分页、元数据和导入回归。
2. **与 MySql2 相同的导入风险**：非二进制 `Import` 使用 `MySqlBulkLoader` 与手写 CSV，依赖本地文件加载权限（`AllowLoadLocalInfile=true`）、逗号/引号/换行/NULL 的兼容边界；失败时可能只返回 `false` 而没有原始异常。重要数据建议使用显式参数化 `Insert` 或含 `OBinary` 的回退路径，并检查返回值。
3. **日期类型**：`MySql.Data` 会返回 `MySqlDateTime`。`Allow Zero Datetime=True` 时零日期无法直接写入 `DateTime` 列，DataTable 读取没有完整的零值保护；请使用合法日期，建议连接串不要开启零日期。
4. **驱动依赖与许可**：`MySql.Data` 的包依赖/许可与 MySqlConnector 不同；发布时连同其传递依赖一起做许可证与漏洞审计。
5. **连接、参数和标识符**：同 MySql2，业务值必须参数化；不要通过字符串拼接生成 SQL；`DBAccess` 不保证线程安全，应按请求创建/释放适配器。

## 测试与验证

建议以 [MySql2 README 的测试说明](../MYear.ODA.Adapter.MySql2/README.md#测试与验证)为基础，把连接工厂替换为 `MySql` 后运行同一套 `DatabaseContract` 集成检查。实际完成目标数据库验证前，不把本适配器标为“已实测”。
