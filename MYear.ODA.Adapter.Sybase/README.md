# MYear.ODA.Adapter.Sybase

面向 **SAP/Sybase ASE** 的适配器，类名 `Sybase`，使用 `AdoNetCore.AseClient`。用于已有 ASE 数据库或兼容 TDS 的老系统的 .NET 集成。

[返回主 README](../README.md) · [安全审查与验证说明](../docs/SECURITY_AUDIT.md)

## 包信息

| 项目 | 值 |
|---|---|
| NuGet 包 | `MYear.ODA.Adapter.Sybase` |
| 命名空间 / 类 | `MYear.ODA.Adapter.Sybase` |
| `DBMS` | `Sybase` |
| ADO.NET 驱动 | `AdoNetCore.AseClient` 0.19.2 |
| 目标框架 | `netstandard2.1`（不是 netstandard2.0） |
| 参数标记 | 适配器内部 `ParamsMark=':'`；ODA SQL 中仍写 `@name` |
| 标识符引用 | 未声明专用 `ObjectFlag`，核心回退到严格简单标识符校验 |

## 兼容性说明

- 本项目目标为 **netstandard2.1**，适用于 .NET Core 3.x / .NET 5+ 等支持 netstandard2.1 的消费项目；面向 .NET Framework 或 netstandard2.0-only 的项目不能直接引用。
- 驱动类库是社区/兼容实现，不是 SAP 官方驱动；不同 ASE 版本、登录加密策略、字符集需验证。
- 当前没有真实 ASE 服务的自动化测试，建议先作为维护/迁移适配器评估。

## 安装与引用

```powershell
dotnet add package MYear.ODA --version 3.0.2
dotnet add package MYear.ODA.Adapter.Sybase --version 3.0.2
```

## 连接配置

```csharp
using MYear.ODA;
using MYear.ODA.Adapter;

string connectionString =
    Environment.GetEnvironmentVariable("MYEAR_SYBASE_CONNECTION")
    ?? throw new InvalidOperationException("Set MYEAR_SYBASE_CONNECTION first.");

using DBAccess db = new Sybase(connectionString);
using ODAContext ctx = new ODAContext { DBAccess = db };
```

连接串示例：

```text
Data Source=myase.example.local;Port=5000;Database=app;UID=oda_app;PWD=<secret>;Encrypt=True;
```

按实际 ASE 驱动支持情况调整加密参数；不要写入真实密码或使用旧示例里的弱口令。

## 最小示例

```csharp
using MYear.ODA;
using MYear.ODA.Adapter;

using DBAccess db = new Sybase(connectionString);
var rows = db.Select(
    "SELECT id, name FROM app_item WHERE id = @id",
    ODAParameter.CreateParam("@id", 1));
```

## 能力范围

| 能力 | 当前实现 |
|---|---|
| 查询构造、Lambda、CRUD、事务 | 核心 ORM |
| 表/视图/列元数据 | 适配器覆写系统表查询（`sysobjects`/`syscolumns` 等）；列元数据以实际 ASE 版本为准 |
| 主键 | `GetPrimarykey` 返回 `null`/空字典，**不提供主键元数据** |
| 存储过程元数据 | `GetUserProcedure` / `GetUserProcedureArguments` 抛出 `NotImplementedException` |
| 分页 | 使用核心基类的内存跳过/截取实现（先读出再跳过），不是 ASE 端分页；大数据分页应使用受信自定义 SQL |
| 批量导入 | 无 ASE 专用批量导入；基类 `Import` 通过参数化逐行插入并管理事务 |
| 序列 | 未覆写专用方法，可沿用通用 `SEQUENCE_TABLE` 约定（需在 ASE 上验证表类型/锁/事务语义） |
| 日期时间 | 使用 AseClient 参数映射，需按 ASE 日期时间类型和区域设置实测 |

## 重要限制

1. **未在真实 Sybase ASE 上验证**：当前仅编译通过。AseClient 连接握手、TLS、字符集、过程调用和日期类型都需实际服务回归。
2. **参数前缀约定存在风险**：当前适配器把 `@name` 全局替换成 `:name`，并把 `AseParameter.ParameterName` 也设为 `:name`；而 AdoNetCore.AseClient 的常见命名约定是 `@name`。这可能导致参数未识别或错绑。请先用两个以上参数、逆序参数、重复参数、`IN` 列表与字符串内 `@` 做最小验证；在确认前不要把该适配器直接用于写生产数据。
3. **没有存储过程支持/主键元数据**：DevTools 不能依靠它生成完整模型；相关调用会返回空/抛异常。
4. **没有原生批量导入**：基类逐行 `INSERT` 性能受往返延迟限制；大表迁移建议数据库原生工具（如 `bcp`）或实现并验证批处理。
5. **标识符大小写/保留字**：ASE 默认大小写敏感性取决于排序规则/数据库设置；约束/表名应使用受控元数据并验证。
6. **凭据与资源**：连接串由环境变量/密钥服务注入；使用 `using` 释放 `DBAccess`/`ODAContext`，不要并发共享同一适配器实例。`SQLCmd`、`Function.Express`、`GetExpressResult` 为受信 SQL 接口。

## 测试与验证

当前 [MYear.ODA.Tests](../MYear.ODA.Tests) 不连接 Sybase。CI 中若提供 ASE 实例，至少应验证：AseClient 连接与 TLS、位置/命名参数全组合、CRUD、回滚/提交、分页结果、日期/字符集、元数据与事务超时。

