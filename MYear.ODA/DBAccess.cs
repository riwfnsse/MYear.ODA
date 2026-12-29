using System;
using System.Collections.Generic; 
using System.Data;
using System.Data.Common;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace MYear.ODA
{
    public abstract class DBAccess : IDBAccess, IDBSchemaInfo, IDisposable //: MarshalByRefObject,
    {
        /// <summary>
        /// DML执行过程中，最长的等待时间，默认为-1无限期等待
        /// </summary>
        public int CommandTimeOut { get; set; } = -1;
        /// <summary>
        /// 数据库连接字符串
        /// </summary>
        public string ConnString { get;  set; }
        public DBAccess(string ConnectionString)
        {
            ConnString = ConnectionString;
        }

        protected IDbTransaction Transaction;
        
        protected IDbConnection DbConn; 

        /// <summary>
        /// Closes and disposes the cached connection owned by this adapter.
        /// </summary>
        public void Dispose()
        {
            IDbTransaction tx = this.Transaction;
            this.Transaction = null;
            IDbConnection conn = this.DbConn;
            this.DbConn = null;
            try
            {
                if (tx != null)
                {
                    try { tx.Rollback(); }
                    catch { }
                    tx.Dispose();
                }
            }
            finally
            {
                if (conn != null)
                {
                    try { conn.Close(); }
                    catch { }
                    conn.Dispose();
                }
            }
        }
        /// <summary>
        /// 创建ADO.Net数据库连接对象，用于后续使用
        /// </summary>
        /// <returns></returns>
        protected abstract IDbConnection GetConnection();
        public Action<IDbCommand> ExecutedSqlCommand { get; set; }
        public virtual void SetTransaction(ODATransaction Tran)
        {
            if (Tran == null || !Tran.IsBegined)
                throw new ODAException(50001, "Transaction had already setted");
            if (this.Transaction != null)
                throw new ODAException(50002, "DBAccess is already enlisted in a transaction");

            IDbConnection conn = this.GetConnection();
            IDbTransaction tx = conn.BeginTransaction(IsolationLevel.ReadCommitted);//避免脏读
            this.Transaction = tx;
            Tran.DoCommit += () => CompleteTransaction(tx, true);
            Tran.DoRollBack += () => CompleteTransaction(tx, false);
            if (!Tran.IsBegined)
            {
                this.Transaction = null;
                try { tx.Rollback(); }
                finally { tx.Dispose(); }
                throw new ODAException(50003, "Transaction has already completed before the connection was enlisted");
            }
        }

        private void CompleteTransaction(IDbTransaction tx, bool commit)
        {
            try
            {
                if (commit)
                    tx.Commit();
                else
                    tx.Rollback();
            }
            finally
            {
                if (ReferenceEquals(this.Transaction, tx))
                    this.Transaction = null;
                tx.Dispose();
            }
        }

        #region 读取当前连接下的数据库对象（如：表，视图，储备过程，字段，约束等）信息

        /// <summary>
        /// 获取当前数据库连接的业务系统的库的名称(Schema)
        /// </summary>
        public string Database
        {
            get
            {
                if (this.Transaction != null && this.Transaction.Connection != null)
                    return this.Transaction.Connection.Database;
                IDbConnection conn = this.GetConnection();
                try { return conn.Database; }
                finally { conn.Close(); }
            }
        }
        public string Schema => Database;
        /// <summary>
        /// 获取数据库用户数据表对象的清单
        /// </summary>
        /// <returns>返回数据库用户数据表</returns>
        public abstract string[] GetUserTables();
        /// <summary>
        /// 获取数据库用户数据视图对象的清单 
        /// </summary>
        /// <returns>返回数据库用户数据视图清单</returns>
        public abstract string[] GetUserViews();
        /// <summary>
        /// 获取存储过程对清单
        /// </summary>
        /// <returns></returns>
        /// <exception cref="NotSupportedException"></exception>
        public abstract string[] GetUserProcedure();
        /// <summary>
        /// 获取存储过程的参数
        /// </summary>
        /// <param name="ProcedureName"></param>
        /// <returns></returns>
        /// <exception cref="NotSupportedException"></exception>
        public abstract DataTable GetUserProcedureArguments(string ProcedureName);
        /// <summary>
        /// 获取数据库表的字段列表
        /// </summary>
        /// <returns></returns>
        public virtual DataTable GetTableColumns()
        {
            string[] user_tables = this.GetUserTables();
            DataTable dtUserTable = GetColumns(user_tables);
            dtUserTable.TableName = "TABLE_COLUMN";
            return dtUserTable;
        }
        /// <summary>
        /// 获取数据库表的主键名称
        /// </summary>
        /// <param name="TableName"></param>
        /// <returns></returns>
        public abstract string[] GetPrimarykey(string TableName);
        /// <summary>
        /// 获取数据库表的主键名称
        /// </summary>
        /// <returns></returns>
        public abstract Dictionary<string, string[]> GetPrimarykey();
        /// <summary>
        /// 获取数据库表的索引
        /// </summary>
        /// <param name="TableName"></param>
        /// <returns></returns>
        public virtual DataTable GetUniqueIndex(string TableName)
        {
            return null;
        }
        /// <summary>
        /// 获取数据库里视图的字段列表
        /// </summary>
        /// <returns></returns>
        public virtual DataTable GetViewColumns()
        {
            string[] UserView = this.GetUserViews();
            DataTable dtViewColumn = GetColumns(UserView);
            dtViewColumn.TableName = "VIEW_COLUMN";
            return dtViewColumn;
        }
        private DataTable GetColumns(string[] TableViewNames)
        {
            string[] UserView = TableViewNames;
            DataTable Dt = new DataTable();
            DataColumn dcTableName = new DataColumn("TABLE_NAME");
            Dt.Columns.Add(dcTableName);
            DataColumn dcColumnName = new DataColumn("COLUMN_NAME");
            Dt.Columns.Add(dcColumnName);
            DataColumn dcColSeq = new DataColumn("COL_SEQ");
            Dt.Columns.Add(dcColSeq);
            DataColumn dcOdaDatatype = new DataColumn("DATATYPE");
            Dt.Columns.Add(dcOdaDatatype);
            DataColumn dcLength = new DataColumn("LENGTH");
            Dt.Columns.Add(dcLength);
            DataColumn dcScale = new DataColumn("SCALE");
            Dt.Columns.Add(dcScale);
            DataColumn dcDirection = new DataColumn("DIRECTION");
            Dt.Columns.Add(dcDirection);
            DataColumn NotNull = new DataColumn("NOT_NULL");
            Dt.Columns.Add(NotNull);
            
            for (int i = 0; i < UserView.Length; i++)
            {
                IDbCommand Cmd = OpenCommand();
                IDataReader idr = null;
                try
                {
                    Cmd.CommandText = "select * from " + QuoteIdentifier(UserView[i]) + " where 1=0 ";
                    Cmd.CommandType = CommandType.Text;
                    idr = Cmd.ExecuteReader();
                    DataTable sch = idr.GetSchemaTable();
                    if (sch != null && sch.Rows.Count > 0)
                    {
                        for (int j = 0; j < sch.Rows.Count; j++)
                        {
                            DataRow dr_tmp = Dt.NewRow();
                            dr_tmp["TABLE_NAME"] = UserView[i];
                            dr_tmp["COLUMN_NAME"] = (string)sch.Rows[j]["ColumnName"];
                            int ln = (int)sch.Rows[j]["ColumnSize"];
                            ln = ln <= 0 ? 2000 : ln;
                            dr_tmp["LENGTH"] = ln;
                            dr_tmp["SCALE"] = 0;
                            dr_tmp["DIRECTION"] = "";
                            dr_tmp["NOT_NULL"] = ((bool)sch.Rows[j]["AllowDBNull"]) ? "N" : "Y";
                            dr_tmp["COL_SEQ"] = j;

                            string ColumnDataType = "DATATYPE";
                            Type Columntype = (Type)sch.Rows[j]["DataType"];
                            dr_tmp[ColumnDataType] = Columntype.Name;

                            if (Columntype == typeof(string))
                            {
                                // dr_tmp[ColumnDataType] = "string";// "OVarchar";
                                dr_tmp["SCALE"] = 0;
                            }
                            else if (Columntype == typeof(int))
                            {
                                // dr_tmp[ColumnDataType] = "int";// ODAdbType.OInt;
                                dr_tmp["LENGTH"] = 31;
                                dr_tmp["SCALE"] = 0;
                            }
                            else if (Columntype == typeof(long))
                            {
                                // dr_tmp[ColumnDataType] = "long";// ODAdbType.ODecimal;
                                dr_tmp["LENGTH"] = 31;
                                dr_tmp["SCALE"] = 0;
                            }
                            else if (Columntype == typeof(double))
                            {
                                //dr_tmp[ColumnDataType] = "double";// ODAdbType.ODecimal;
                                dr_tmp["LENGTH"] = 31;
                                dr_tmp["SCALE"] = 12;
                            }
                            else if (Columntype == typeof(float))
                            {
                                //dr_tmp[ColumnDataType] = "float";//ODAdbType.ODecimal;
                                dr_tmp["LENGTH"] = 31;
                                dr_tmp["SCALE"] = 12;
                            }
                            else if (Columntype == typeof(decimal))
                            {
                                //dr_tmp[ColumnDataType] = "decimal";// ODAdbType.ODecimal;
                                dr_tmp["LENGTH"] = 31;
                                dr_tmp["SCALE"] = 12;
                            }
                            else if (Columntype == typeof(System.DateTime))
                            {
                                dr_tmp[ColumnDataType] = "DateTime";//ODAdbType.ODatetime;
                            }
                            else if (Columntype == typeof(byte[]))
                            {
                                //dr_tmp[ColumnDataType] = "DateTime";// ODAdbType.OBinary;
                            }
                            else
                            {
                                // dr_tmp[ColumnDataType] = "OVarchar";
                                dr_tmp["SCALE"] = 0;
                            }
                            Dt.Rows.Add(dr_tmp);
                        }
                    }

                }
                finally
                {
                    if (idr != null)
                        idr.Dispose();
                    CloseCommand(Cmd);
                }
            }
            return Dt;

        }

        #endregion

        #region 数据库常用标识或变量
        /// <summary>
        /// 数据库的变量标识，如"@","?",":"等。
        /// </summary>
        public virtual char ParamsMark
        {
            get { return ODAParameter.ODAParamsMark; }
        }
        /// <summary>
        /// 数据库对象的标识如：如sqlserver的[], mysql的``,oracle的 "" 。
        /// </summary>
        public virtual string[] ObjectFlag
        {
            get { return new string[] { "", "" }; }
        }
        /// <summary>
        /// Quote a database identifier with the delimiter used by this adapter.
        /// Closing delimiters inside the name are escaped by doubling them.
        /// Adapters without a safe delimiter must override ObjectFlag.
        /// </summary>
        public virtual string QuoteIdentifier(string Identifier)
        {
            if (string.IsNullOrWhiteSpace(Identifier))
                throw new ArgumentException("Identifier cannot be empty.", nameof(Identifier));
            string[] flag = ObjectFlag;
            if (flag == null || flag.Length < 2 || string.IsNullOrEmpty(flag[0]) || string.IsNullOrEmpty(flag[1]))
            {
                // Some older providers do not expose a safe quoting style. Keep
                // supporting ordinary names, but reject expression/comment syntax.
                if (!Regex.IsMatch(Identifier, @"^[A-Za-z_][A-Za-z0-9_$#]*(\.[A-Za-z_][A-Za-z0-9_$#]*)?$", RegexOptions.CultureInvariant))
                    throw new ODAException(30051, "Unsupported identifier for " + DBMS + ": " + Identifier);
                return Identifier;
            }
            return flag[0] + Identifier.Replace(flag[1], flag[1] + flag[1]) + flag[1];
        }
        /// <summary>
        /// 指示衍生类的专门用于什么数据库；
        /// </summary>
        public abstract string DBMS { get; }
        /// <summary>
        /// 生产序数据库数据，如oracle的Sequence或雪花算法产生ID
        /// </summary>
        /// <param name="SequenceName">序列的名称，默认在数据库中建表 SEQUENCE_TABLE </param>
        /// <returns></returns>
        public virtual long GetSequenceNextVal(string SequenceName)
        {
            if (string.IsNullOrWhiteSpace(SequenceName))
                throw new ArgumentException("Sequence name cannot be empty.", nameof(SequenceName));

            ODAParameter p = new ODAParameter()
            {
                ColumnName = "SEQUENCE_NAME",
                ParamsName = "@SequenceName",
                ParamsValue = SequenceName,
                DBDataType = ODAdbType.OVarchar,
                Direction = ParameterDirection.Input,
                Size = 200
            };
            IDbConnection conn = this.Transaction != null ? this.Transaction.Connection : this.GetConnection();
            bool ownTransaction = this.Transaction == null;
            IDbTransaction tx = ownTransaction ? conn.BeginTransaction() : this.Transaction;
            try
            {
                IDbCommand cmdU = conn.CreateCommand();
                cmdU.Transaction = tx;
                try
                {
                    cmdU.CommandType = CommandType.Text;
                    SetCmdParameters(ref cmdU, "UPDATE SEQUENCE_TABLE SET CURRENCE_VALUE = CURRENCE_VALUE + SETVAL WHERE SEQUENCE_NAME = @SequenceName", p);
                    if (cmdU.ExecuteNonQuery() != 1)
                        throw new ODAException(50004, "Sequence not found: " + SequenceName);
                }
                finally
                {
                    CloseCommand(cmdU);
                }

                IDbCommand cmdS = conn.CreateCommand();
                cmdS.Transaction = tx;
                try
                {
                    cmdS.CommandType = CommandType.Text;
                    SetCmdParameters(ref cmdS, "SELECT CURRENCE_VALUE FROM SEQUENCE_TABLE WHERE SEQUENCE_NAME = @SequenceName", p);
                    object obj = cmdS.ExecuteScalar();
                    if (obj == null || obj is DBNull)
                        throw new ODAException(50004, "Sequence not found: " + SequenceName);
                    long value = Convert.ToInt64(obj, CultureInfo.InvariantCulture);
                    if (ownTransaction)
                        tx.Commit();
                    return value;
                }
                finally
                {
                    CloseCommand(cmdS);
                }
            }
            catch
            {
                if (ownTransaction)
                {
                    try { tx.Rollback(); }
                    catch { }
                }
                throw;
            }
            finally
            {
                if (ownTransaction)
                {
                    tx.Dispose();
                    conn.Close();
                }
            }
        }
        /// <summary>
        /// 读取数据库的当前时间
        /// </summary>
        /// <returns></returns>
        public virtual DateTime GetDBDateTime() { return DateTime.Now; }

        /// <summary>
        /// 在数据库中运行一段表达式，并返回结果
        /// </summary>
        /// <param name="ExpressionString">用户的SQL语句，运算表达式等</param>
        /// <returns></returns>
        public abstract object GetExpressResult(string ExpressionString);

        #endregion

        #region DML语句执行

        protected abstract DbDataAdapter GetDataAdapter(IDbCommand SelectCmd);
        /// <summary>
        /// 打开SQL命令执行
        /// </summary>
        /// <returns></returns>
        protected IDbCommand OpenCommand()
        {
            IDbCommand Cmd = null;
            if (this.Transaction != null)
            {
                Cmd = this.Transaction.Connection.CreateCommand();
                Cmd.Transaction = this.Transaction;
            }
            else
            {
                Cmd = this.GetConnection().CreateCommand();
            }
            if (this.CommandTimeOut > 0)
                Cmd.CommandTimeout = this.CommandTimeOut;
            return Cmd;
        }

        /// <summary>
        /// 关闭数据库命令
        /// </summary>
        /// <param name="Cmd"></param>
        protected void CloseCommand(IDbCommand Cmd)
        {
            try
            {
                if (Cmd != null)
                    ExecutedSqlCommand?.Invoke(Cmd);
            }
            finally
            {
                if (Cmd != null)
                {
                    try
                    {
                        if (Cmd.Transaction == null)
                        {
                            try { Cmd.Cancel(); }
                            catch { }
                            IDbConnection conn = Cmd.Connection;
                            if (conn != null)
                                conn.Close();
                        }
                    }
                    finally
                    {
                        Cmd.Dispose();
                    }
                }
            }
        }
        /// <summary>
        /// 设置命令的执行参数
        /// </summary>
        /// <param name="Cmd">命令对象</param>
        /// <param name="SQL">命令SQL脚本</param>
        /// <param name="ParamList">参数列表</param>
        protected abstract void SetCmdParameters(ref IDbCommand Cmd, string SQL, params ODAParameter[] ParamList);

        /// <summary>
        /// 取读指定范围数据并返回实体对象
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="reader"></param>
        /// <param name="StartIndex"></param>
        /// <param name="MaxRecord"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        protected List<T> GetList<T>(IDataReader reader, int StartIndex, int MaxRecord)
        {
            if (reader == null)
                throw new ArgumentNullException(nameof(reader));
            List<T> list = new List<T>();

            if (reader.FieldCount > 0)
            {
                while (StartIndex > 0)
                {
                    if (!reader.Read())
                        return list;
                    StartIndex--;
                }
                var create = ODAReflection.GetCreator<T>(reader);
                while (reader.Read() && MaxRecord >0)
                {
                    list.Add(create(reader));
                    MaxRecord--;
                }
            }
            return list;
        }
        /// <summary>
        /// 执行SQL脚本返回表数据
        /// </summary>
        /// <param name="SQL">SELECT 脚本</param>
        /// <param name="ParamList">查询参数</param>
        /// <returns></returns>
        public virtual DataTable Select(string SQL, params ODAParameter[] ParamList)
        {
            IDbCommand Cmd = OpenCommand();
            IDataReader Dr = null;
            try
            {
                Cmd.CommandType = CommandType.Text;
                SetCmdParameters(ref Cmd, SQL, ParamList);
                Dr = Cmd.ExecuteReader();
                DataTable dt = new DataTable("RECORDSET");
                if (Dr.FieldCount > 0)
                {
                    for (int num = 0; num < Dr.FieldCount; num++)
                    {
                        DataColumn column = new DataColumn();
                        if (dt.Columns.Contains(Dr.GetName(num)))
                            column.ColumnName = String.Format("{0}{1}", Dr.GetName(num), num);
                        else
                            column.ColumnName = Dr.GetName(num);
                        column.DataType = Dr.GetFieldType(num);
                        dt.Columns.Add(column);
                    }
                    while (Dr.Read())
                    {
                        object[] val = new object[dt.Columns.Count];
                        Dr.GetValues(val);
                        dt.Rows.Add(val);
                    }
                }
                return dt;
            }
            finally
            {
                if (Dr != null)
                {
                    try
                    {
                        Cmd.Cancel();
                    }
                    catch { }
                    Dr.Close();
                    Dr.Dispose();
                }
                CloseCommand(Cmd);
            }
        }
        /// <summary>
        /// 执行查询脚本
        /// </summary>
        /// <param name="SQL"></param>
        /// <param name="ParamList"></param>
        /// <param name="StartIndex"></param>
        /// <param name="MaxRecord"></param>
        /// <param name="Orderby"></param>
        /// <returns></returns>
        public virtual DataTable Select(string SQL, ODAParameter[] ParamList, int StartIndex, int MaxRecord, string Orderby)
        {
            IDbCommand Cmd = OpenCommand();
            IDataReader Dr = null;
            try
            {
                Cmd.CommandType = CommandType.Text;
                SetCmdParameters(ref Cmd, SQL, ParamList);
                Dr = Cmd.ExecuteReader();
                DataTable dt = new DataTable("RECORDSET");
                if (Dr.FieldCount > 0)
                {
                    for (int num = 0; num < Dr.FieldCount; num++)
                    {
                        DataColumn column = new DataColumn();
                        if (dt.Columns.Contains(Dr.GetName(num)))
                            column.ColumnName = Dr.GetName(num) + num.ToString();
                        else
                            column.ColumnName = Dr.GetName(num);
                        column.DataType = Dr.GetFieldType(num);
                        dt.Columns.Add(column);
                    }
                    while (StartIndex > 0)
                    {
                        if (!Dr.Read())
                            return dt;
                        StartIndex--;
                    }
                    while (Dr.Read() && MaxRecord > 0)
                    {
                        object[] rVal = new object[Dr.FieldCount];
                        Dr.GetValues(rVal);
                        dt.Rows.Add(rVal);
                        MaxRecord--;
                    }
                }
                return dt;
            }
            finally
            {
                if (Dr != null)
                {
                    try
                    {
                        Cmd.Cancel();
                    }
                    catch { }
                    Dr.Close();
                    Dr.Dispose();
                }
                CloseCommand(Cmd);
            }
        }

        /// <summary>
        /// 查询返回第一行
        /// </summary>
        /// <param name="SQL"></param>
        /// <param name="ParamList"></param>
        /// <returns></returns>
        public object[] SelectFirst(string SQL,params ODAParameter[] ParamList)
        {
            IDbCommand Cmd = OpenCommand();
            IDataReader Dr = null;
            try
            {
                Cmd.CommandType = CommandType.Text;
                SetCmdParameters(ref Cmd, SQL, ParamList);
                Dr = Cmd.ExecuteReader();
                object[] rtl = new object[Dr.FieldCount];
                if (Dr.Read())
                {
                    Dr.GetValues(rtl);
                    return rtl;
                }
                else
                {
                    return null;
                }
            }
            finally
            {
                if (Dr != null)
                {
                    try
                    {
                        Cmd.Cancel();
                    }
                    catch { }
                    Dr.Close();
                    Dr.Dispose();
                }
                CloseCommand(Cmd);
            }
        }
        /// <summary>
        /// 递归取值，返回树状结构表，先把所有符合条件的数据读进内存然后递归筛选
        /// </summary>
        /// <param name="SQL">查询语句</param>
        /// <param name="ParamList">查询语句中的变量</param>
        /// <param name="StartWithExpress">递时入口条件</param>
        /// <param name="ConnectBy">连接的父字段</param>
        /// <param name="Prior">连接的子字段</param>
        /// <param name="ConnectColumn">连接的返回值字段（可选参数）</param>
        /// <param name="ConnectChar">父子之间的连接符</param>
        /// <param name="MaxLevel">递归深度</param>
        /// <returns></returns>       
        public DataTable Select(string SQL, ODAParameter[] ParamList, string StartWithExpress, string ConnectBy, string Prior, string ConnectColumn = "RECURSION_PATH", string ConnectChar="->", int MaxLevel = 10)
        {
            DataTable Model = Select(SQL, ParamList);
            if (!String.IsNullOrEmpty(ConnectColumn))
            {
                if (Model.Columns.Contains(ConnectColumn))
                    Model.Columns[ConnectColumn].DataType = typeof(string);
                else
                    throw new ODAException(50002, "DataModel not contain Column:" + ConnectColumn);
            }
            if (!Model.Columns.Contains(ConnectBy) || !Model.Columns.Contains(Prior))
                throw new ODAException(50003, "DataModel not contain ConnectBy or Prior Column");
            DataTable dtRtl = ODADataReader.Recursion(Model, StartWithExpress, ConnectBy, Prior, ConnectColumn, ConnectChar, "", 0, MaxLevel);
            return dtRtl;
        }

        /// <summary>
        /// 查询数据返回对象列表
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="SQL"></param>
        /// <param name="ParamList"></param>
        /// <returns></returns>
        public List<T> Select<T>(string SQL, params ODAParameter[] ParamList) where T : class
        {
            IDbCommand Cmd = OpenCommand();
            IDataReader Dr = null;
            try
            {
                Cmd.CommandType = CommandType.Text;
                SetCmdParameters(ref Cmd, SQL, ParamList);
                Dr = Cmd.ExecuteReader();
                var rlt = ODADataReader.ReadData<T>(Dr);
                return rlt;
            }
            finally
            {
                if (Dr != null)
                {
                    try
                    {
                        Cmd.Cancel();
                    }
                    catch { }
                    Dr.Close();
                    Dr.Dispose();
                }
                CloseCommand(Cmd);
            }
        }
        public virtual List<T> Select<T>(string SQL, ODAParameter[] ParamList, int StartIndex, int MaxRecord, string Orderby) where T : class
        {
            IDbCommand Cmd = OpenCommand();
            IDataReader Dr = null;
            try
            {
                Cmd.CommandType = CommandType.Text;
                SetCmdParameters(ref Cmd, SQL, ParamList);
                Dr = Cmd.ExecuteReader();
                var rlt = GetList<T>(Dr, StartIndex, MaxRecord);
                return rlt;
            }
            finally
            {
                if (Dr != null)
                {
                    try
                    {
                        Cmd.Cancel();
                    }
                    catch { }
                    Dr.Close();
                    Dr.Dispose();
                }
                CloseCommand(Cmd);
            }
        }
        public List<T> Select<T>(string SQL, ODAParameter[] ParamList, string StartWithExpress, string ConnectBy, string Prior, string ConnectColumn, string ConnectChar, int MaxLevel) where T : class
        {
            var list = ODADataReader.ConvertToList<T>(Select(SQL, ParamList, StartWithExpress, ConnectBy, Prior, ConnectColumn, ConnectChar, MaxLevel));
            return list;
        } 

        /// <summary>
        /// 执行SQL,返回影响行数
        /// </summary>
        /// <param name="SQL">SQL语句</param>
        /// <param name="ParamList">SQL语句中的变量值</param>
        /// <returns></returns>
        public virtual int ExecuteSQL(string SQL, params ODAParameter[] ParamList)
        {
            IDbCommand Cmd = OpenCommand();
            try
            {
                Cmd.CommandType = CommandType.Text;
                SetCmdParameters(ref Cmd, SQL, ParamList);
                return Cmd.ExecuteNonQuery();
            }
            finally
            {
                CloseCommand(Cmd);
            }
        }

        public virtual List<T> ExecuteProcedureGetList<T>(string SQL, ODAParameter[] ParamList, int RecordIndex) where T : class
        {
            IDbCommand Cmd = OpenCommand();
            IDataReader Dr = null;
            try
            {
                Cmd.CommandType = CommandType.StoredProcedure;
                SetCmdParameters(ref Cmd, SQL, ParamList);
                Dr = Cmd.ExecuteReader();

                int rtlcount = 0;
                while (rtlcount < RecordIndex)
                {
                    Dr.NextResult();
                    rtlcount++;
                }
                var rlt = ODADataReader.ReadData<T>(Dr);
                return rlt;
            }
            finally
            {
                if (Dr != null)
                {
                    try
                    {
                        Cmd.Cancel();
                    }
                    catch { }
                    Dr.Close();
                    Dr.Dispose();
                }
                CloseCommand(Cmd);
            }
        }

        public virtual List<ValuesCollection> ExecuteProcedureGetValues(string SQL, ODAParameter[] ParamList)
        {
            IDbCommand Cmd = OpenCommand();
            try
            {
                List<ValuesCollection> list = new List<ValuesCollection>();
                Cmd.CommandType = CommandType.StoredProcedure;
                SetCmdParameters(ref Cmd, SQL, ParamList);
                Cmd.ExecuteNonQuery();
                foreach (DbParameter param in Cmd.Parameters)
                {
                    if (param.Direction == System.Data.ParameterDirection.InputOutput || param.Direction == System.Data.ParameterDirection.Output)
                    {
                        var pv = new ValuesCollection();
                        pv.ParamName = param.ParameterName;
                        pv.ReturnValue = param.Value;
                        list.Add(pv);
                    }
                }
                return list;
            }
            finally
            {
                CloseCommand(Cmd);
            }
        }

        public virtual DataSet ExecuteProcedure(string SQL, params ODAParameter[] ParamList)
        {
            IDbCommand Cmd = OpenCommand();
            DataSet ds_rtl = new DataSet("ReturnValues");
            DataTable dt_values = new DataTable("ValuesCollection");
            dt_values.Columns.Add("ParamName");
            dt_values.Columns.Add("ReturnValue");
            IDataReader datareader = null;
            try
            {
                Cmd.CommandType = CommandType.StoredProcedure;
                SetCmdParameters(ref Cmd, SQL, ParamList);
                datareader = Cmd.ExecuteReader();

                int rtlcount = 0;
                do
                {
                    if (datareader.FieldCount > 0)
                    {
                        DataTable dt = new DataTable("RECORDSET" + rtlcount.ToString());
                        rtlcount++;
                        for (int num = 0; num < datareader.FieldCount; num++)
                        {
                            DataColumn column = new DataColumn();
                            if (dt.Columns.Contains(datareader.GetName(num)))
                                column.ColumnName = datareader.GetName(num) + num.ToString();
                            else
                                column.ColumnName = datareader.GetName(num);
                            column.DataType = datareader.GetFieldType(num);
                            dt.Columns.Add(column);
                        }
                        while (datareader.Read())
                        {
                            DataRow row = dt.NewRow();
                            for (int num = 0; num < datareader.FieldCount; num++)
                            {
                                row[num] = datareader[num];
                            }
                            dt.Rows.Add(row);
                        }
                        ds_rtl.Tables.Add(dt);
                    }
                }
                while (datareader.NextResult());
                datareader.Close();
                datareader.Dispose();

                foreach (DbParameter param in Cmd.Parameters)
                {
                    if (param.Direction == System.Data.ParameterDirection.InputOutput || param.Direction == System.Data.ParameterDirection.Output)
                    {
                        DataRow dr = dt_values.NewRow();
                        dr["ParamName"] = param.ParameterName;
                        dr["ReturnValue"] = param.Value;
                        dt_values.Rows.Add(dr);
                    }
                }
                ds_rtl.Tables.Add(dt_values);
                return ds_rtl;
            }
            finally
            {
                dt_values.Dispose();
                ds_rtl.Dispose();
                if (datareader != null)
                {
                    try
                    {
                        Cmd.Cancel();
                    }
                    catch { }
                    datareader.Close();
                    datareader.Dispose();
                }
                CloseCommand(Cmd);
            }
        }

        /// <summary>
        /// ODA默认打开事务逐行Insert
        /// </summary>
        /// <param name="Data"></param>
        /// <param name="Prms"></param>
        /// <returns></returns>
        public virtual bool Import(DataTable Data, ODAParameter[] Prms)
        {
            if (Data == null)
                throw new ArgumentNullException(nameof(Data));
            if (Prms == null || Prms.Length == 0)
                throw new ArgumentException("At least one import column is required.", nameof(Prms));
            if (string.IsNullOrWhiteSpace(Data.TableName))
                throw new ODAException(50005, "Import source DataTable must have a table name");
            int ImportCount = 0;
            string Sqlcols = "";
            string Sqlprms = "";
            DataTable ImportData = Data.Copy();
            for (int i = 0; i < Prms.Length; i++)
            {
                if (Prms[i] == null || string.IsNullOrWhiteSpace(Prms[i].ColumnName))
                    throw new ODAException(50006, "Import column name cannot be empty");
                if (ImportData.Columns.Contains(Prms[i].ColumnName))
                {
                    Sqlcols += "," + QuoteIdentifier(Prms[i].ColumnName);
                    Sqlprms += "," + this.ParamsMark + Prms[i].ParamsName;
                }
                else
                {
                    ImportData.Columns.Add(new DataColumn(Prms[i].ColumnName));
                    Sqlcols += "," + QuoteIdentifier(Prms[i].ColumnName);
                    Sqlprms += "," + this.ParamsMark + Prms[i].ParamsName;
                }
                ImportData.Columns[Prms[i].ColumnName].SetOrdinal(i);
            }
            string sql = new StringBuilder()
                .Append("INSERT INTO ")
                .Append(QuoteIdentifier(Data.TableName))
                .Append(" ( ")
                .Append(Sqlcols.TrimStart(','))
                .Append(") VALUES (")
                .Append(Sqlprms.TrimStart(','))
                .Append(")").ToString();

            IDbCommand Cmd = OpenCommand();
            IDbConnection conn = Cmd.Connection; 

            IDbTransaction tmpTran = null; 
            if (this.Transaction == null)
            {
                tmpTran = conn.BeginTransaction();
            }

            try
            {
                for (int i = 0; i < ImportData.Rows.Count; i++)
                {
                    for (int j = 0; j < Prms.Length; j++)
                    {
                        Prms[j].ParamsValue = ImportData.Rows[i][j];
                        Prms[j].Direction = ParameterDirection.Input;
                    }

                    IDbCommand tmpCmd = conn.CreateCommand();
                    try
                    {
                        tmpCmd.CommandTimeout = 60000;
                        tmpCmd.CommandType = CommandType.Text;
                        tmpCmd.Transaction = this.Transaction == null ? tmpTran : this.Transaction;
                        SetCmdParameters(ref tmpCmd, sql, Prms);
                        ImportCount += tmpCmd.ExecuteNonQuery();
                    }
                    finally
                    {
                        tmpCmd.Dispose();
                    }
                }
                if (tmpTran != null)
                {
                    tmpTran.Commit();
                    tmpTran.Dispose();
                }
                return ImportCount > 0;
            }
            catch
            {
                if (tmpTran != null)
                {
                    tmpTran.Rollback();
                    tmpTran.Dispose();
                }
                throw;
            }
            finally
            {
                CloseCommand(Cmd);
            }
        }
        #endregion
    }
}
