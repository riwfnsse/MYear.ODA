using System;
using System.Data;
using System.Globalization;
using System.Text.RegularExpressions;

namespace MYear.ODA
{
    /// <summary>
    /// 数据库访问上下文
    /// </summary>
    public class ODAContext : IDisposable
    {
        #region 全局设定
        private readonly object _timeSync = new object();
        private double? _DBTimeDiff = null;
        private DateTime _DBTimeSyncAt = DateTime.MinValue;
        private IDBAccess _hookedDBAccess;
        private Action<IDbCommand> _executedHandler;
        public static event ODAExecutedEventHandler OnSQLExecuted;
        //public static ODAConfiguration ODAConfig { get; private set; }
        #endregion

        #region 数据库连接上下文管理
        /// <summary>
        /// 数据库访问代理
        /// </summary>
        public IDBAccess DBAccess { get;set;}
        public ODATransaction Transaction { get; private set; }
        /// <summary>
        /// 事务资源名称，事务锁定资源的顺序
        /// </summary>
        public string[] RegularObject { get; set; }

        /// <summary>
        /// 是否允许 不带where条件全表 delete 或 update 
        /// </summary>
        public bool CanFullTable { get; set; } = false;
        /// <summary>
        /// 语句执行超时设定，默认为30秒。
        /// </summary>
        public event GenerateSqlEventHandler OnGenerateSql;
        public event IssueSqlEventHandler OnIssueSql; 
        public ODAContext()
        {
            this.Transaction = new ODATransaction();
        }

        /// <summary>
        /// 数据库当前的时间
        /// </summary>
        public DateTime DBDatetime
        {
            get
            {
                DateTime dateTime = DateTime.Now;
                /////第一次取数据库时间,并保存与本地的时间差异,下一次取本地时间
                lock (_timeSync)
                {
                    if (_DBTimeDiff != null && dateTime - _DBTimeSyncAt < TimeSpan.FromDays(1) && dateTime >= _DBTimeSyncAt)
                    {
                        return dateTime.AddSeconds(_DBTimeDiff.Value);
                    }
                    if (DBAccess == null)
                        throw new ODAException(30002, "DBAccess Not setted!");
                    DateTime dbDateTime = DBAccess.GetDBDateTime();
                    _DBTimeDiff = (dbDateTime - dateTime).TotalSeconds;
                    _DBTimeSyncAt = dateTime;
                    return dbDateTime;
                }
            }
        }

        private int _Alias = 0;
        protected virtual string GetAlias()
        {
            int index = System.Threading.Interlocked.Increment(ref _Alias) - 1;
            string Alias = string.Format("T{0}", index);
            return Alias;
        }

        /// <summary>
        /// 获取当前数据库访问上下文的访问命令实列
        /// </summary>
        /// <typeparam name="U">命令类型</typeparam>
        /// <param name="Schema">别名</param>
        /// <returns></returns>
        public virtual U GetCmd<U>(string Schema = "") where U : IODACmd, new()
        {
            U cmd = new U(); 
            if (!string.IsNullOrWhiteSpace(Schema))
                cmd.Schema = Schema;
            cmd.Alias = this.GetAlias();
            cmd.GetAlias = this.GetAlias;
            cmd.GetDBAccess = this.GetDBAccess;
            cmd.GenerateSql = this.OnGenerateSql;
            cmd.CanFullTable = this.CanFullTable;
            return cmd;
        }
        /// <summary>
        /// Cmd下发SQL获取数据库访问代理 DBAccess,
        /// 每个DML执行前都要获取 IDBAccess。
        /// </summary>
        /// <param name="ODASql"></param>
        /// <returns></returns>
        protected virtual IDBAccess GetDBAccess(ODAScript ODASql)
        {
            var arg = new IssueSqlEventArg() { Transaction = this.Transaction, DBAccess = this.DBAccess, SqlParams = ODASql };
            this.OnIssueSql?.Invoke(this, arg);

            if (arg.DBAccess == null)
                throw new ODAException(30001, string.Format("DBAccess Not setted!"));

            if (this.Transaction.IsBegined && ODASql.ScriptType != DMLType.Select)
            {
                this.CheckTransaction(ODASql);
            }

            if (!ReferenceEquals(arg.DBAccess, _hookedDBAccess))
            {
                if (_hookedDBAccess != null && _executedHandler != null)
                    _hookedDBAccess.ExecutedSqlCommand -= _executedHandler;
                IDBAccess hookedDBAccess = arg.DBAccess;
                _hookedDBAccess = hookedDBAccess;
                _executedHandler = (cmd) =>
                {
                    this.LastSQL = cmd.CommandText;
                    this.SQLParams = null;
                    if (cmd.Parameters != null && cmd.Parameters.Count > 0)
                    {
                        this.SQLParams = new object[cmd.Parameters.Count]; 
                        for(int i = 0; i < cmd.Parameters.Count; i++) 
                            this.SQLParams[i] = cmd.Parameters[i];
                    }
                    OnSQLExecuted?.Invoke(this, new ExecutedEventArgs()
                    {
                        DBA = hookedDBAccess,
                        SQL = this.LastSQL,
                        SqlParams = this.SQLParams
                    });
                };
                hookedDBAccess.ExecutedSqlCommand += _executedHandler;
            }
            return arg.DBAccess;
        }

        #endregion

        #region 事务管理
        /// <summary>
        /// 指示是否已启动了事务
        /// </summary>
        // private  bool _IsTransactionBegined = false;
        //private int _TransactionTimeout = 30;
        /// <summary>
        /// 开启事务，默认30秒超时
        /// </summary>
        public virtual void BeginTransaction()
        {
            BeginTransaction(30);
        }
        /// <summary>
        /// 开启事务
        /// </summary>
        /// <param name="TimeOut">事务超时时长，小于或等于0时事务不会超时,单位:秒</param>
        /// <returns></returns>
        public void BeginTransaction(int TimeOut)
        {
            if (this.Transaction.IsBegined )
                throw new ODAException(30021, "Transaction had begun!");
            if (this.DBAccess == null)
                throw new ODAException(30001, "DBAccess Not setted!");
            this.Transaction.Begin(TimeOut);
            try
            {
                this.DBAccess.SetTransaction(this.Transaction);
            }
            catch
            {
                try
                {
                    if (this.Transaction.IsBegined)
                        this.Transaction.RollBack();
                }
                catch { }
                throw;
            }
        }

        /// <summary>
        /// 提交事务
        /// </summary>
        public void Commit()
        {
            Transaction.Commit();
        }
        /// <summary>
        /// 回滚事务
        /// </summary>
        public void RollBack()
        {
            Transaction.RollBack();
        }
        /// <summary>
        /// 检查事务对象的顺序，防止死锁。
        /// </summary>
        /// <param name="Cmd"></param>
        protected void CheckTransaction(ODAScript Cmd)
        {
            // 没有设定事务对象的顺序，或者命令没有可追踪的表
            if (RegularObject == null || RegularObject.Length < 2 || Cmd.TableList == null || Cmd.TableList.Count == 0)
                return;

            int LastIdx = -1;
            int NextIdx = -1;
            string nextTable = Cmd.TableList[0];
            ///在事务中，最近锁定的数据库资源的序号。
            for (int i = 0; i < RegularObject.Length; i++)
            {
                ///上一次锁定的数据库对象
                if (RegularObject[i] == Transaction.LastTranObject)
                {
                    LastIdx = i;
                    continue;
                }
                ///这一次要锁定的对象
                if (RegularObject[i] == nextTable)
                {
                    NextIdx = i;
                    break;
                }
            }
            if (NextIdx < 0)
                return;
            if (LastIdx >= 0 && NextIdx < LastIdx)
                throw new ODAException(30022, string.Format("Access object [{0}] Not orderly", nextTable));
            Transaction.LastTranObject = nextTable;
        }

        #endregion

        #region SQL语句执行。
        public string LastSQL { get; private set; }
        public object[] SQLParams { get; private set; }
        public string DebugSQL
        {
            get
            {
                return GetDebugSql(LastSQL, SQLParams);
            }
        }
        /// <summary>
        /// Detach this context from adapter callbacks without closing the adapter.
        /// </summary>
        public void Dispose()
        {
            if (_hookedDBAccess != null && _executedHandler != null)
                _hookedDBAccess.ExecutedSqlCommand -= _executedHandler;
            _executedHandler = null;
            _hookedDBAccess = null;
        }
        /// <summary>
        /// Produce a human-readable, clearly non-executable representation for diagnostics.
        /// Values are quoted for display only; use the real parameters when executing SQL.
        /// </summary>
        private string GetDebugSql(string Sql, params object[] prms)
        {
            string debugSql = Sql;
            if (prms != null)
            {
                foreach (object op in prms)
                {
                    IDataParameter p = op as IDataParameter;
                    if (p != null)
                    {
                        string ParamsValue;
                        if (p.Value == null || p.Value == DBNull.Value)
                            ParamsValue = "NULL";
                        else
                        {
                            switch (p.DbType)
                            {
                                case DbType.Byte:
                                case DbType.Currency:
                                case DbType.Decimal:
                                case DbType.Double:
                                case DbType.Int16:
                                case DbType.Int32:
                                case DbType.Int64:
                                case DbType.UInt16:
                                case DbType.UInt32:
                                case DbType.UInt64:
                                case DbType.VarNumeric:
                                case DbType.SByte:
                                case DbType.Single:
                                    ParamsValue = Convert.ToString(p.Value, CultureInfo.InvariantCulture);
                                    break;
                                case DbType.Binary:
                                    byte[] bytes = p.Value as byte[];
                                    ParamsValue = bytes == null ? "NULL" : "<binary:" + bytes.Length.ToString(CultureInfo.InvariantCulture) + ">";
                                    break;
                                default:
                                    ParamsValue = "'" + Convert.ToString(p.Value, CultureInfo.InvariantCulture).Replace("'", "''") + "'";
                                    break;
                            }
                        }
                        string ParamsName = p.ParameterName;
                        if (string.IsNullOrEmpty(ParamsName))
                            continue;
                        Regex rgx = new Regex(Regex.Escape(ParamsName) + "(?![A-Za-z0-9_])");
                        debugSql = rgx.Replace(debugSql, match => ParamsValue);
                    }
                }
            }
            return debugSql;
        }
        #endregion
    }
}
