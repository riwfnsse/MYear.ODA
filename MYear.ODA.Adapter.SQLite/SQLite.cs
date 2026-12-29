using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Globalization;
using System.Text;

namespace MYear.ODA.Adapter
{
    [DBAccessDescript(Comment = "ODA 利用 Microsoft.Data.Sqlite访问SQLite数据库的适配器（System.Data.SQLite功能更强但部署不方便）。"
        + " Data Source=./sqlite.db;Version=3;UseUTF16Encoding=True;Password=myPassword;Legacy Format=True;"
        + " Pooling=False;Max Pool Size=100;Read Only=True;DateTimeFormat=Ticks;BinaryGUID=False;Cache Size=2000;Page Size=1024;",
   ConnectionStringSample = "Data Source=./sqlite.db")]
    public class SQLite : DBAccess
    {
        public override string[] ObjectFlag
        {
            get { return new string[] { "\"", "\"" }; }
        }
        public SQLite(string ConnectionString)
            : base(ConnectionString)
        {
        }
        protected override IDbConnection GetConnection()
        {
            if (this.DbConn == null)
            {
                this.DbConn = new SqliteConnection(ConnString);
                ((SqliteConnection)this.DbConn).Disposed += _DBConn_Disposed;
            }
            if (this.DbConn.State == ConnectionState.Closed)
                this.DbConn.Open();
            return this.DbConn;
        }

        private void _DBConn_Disposed(object sender, EventArgs e)
        {
            this.DbConn = null;
        }

        //public static void CreateDataBase(string FileName)
        //{
        //    SqliteConnection.CreateFile(FileName);
        //}
        protected override DbDataAdapter GetDataAdapter(IDbCommand SelectCmd)
        {
            return null;
            //return new SqliteDataAdapter((SQLiteCommand)SelectCmd);
        }

        public override string[] GetUserTables()
        {
            DataTable dt_table = Select("SELECT Name AS TABLE_NAME  FROM SQLITE_MASTER WHERE TYPE='table' ", null);
            string[] str = new string[dt_table.Rows.Count];
            for (int i = 0; i < str.Length; i++)
            {
                str[i] = dt_table.Rows[i]["TABLE_NAME"].ToString().Trim();
            }
            return str;
        }
        public override string[] GetUserViews()
        {
            DataTable dt_table = Select("SELECT Name AS VIEW_NAME  FROM SQLITE_MASTER WHERE TYPE='view' ", null);
            string[] str = new string[dt_table.Rows.Count];
            for (int i = 0; i < str.Length; i++)
            {
                str[i] = dt_table.Rows[i]["VIEW_NAME"].ToString().Trim();
            }
            return str;
        }
        public override string[] GetPrimarykey(string TableName)
        {
            SqliteConnection conn = (SqliteConnection)this.GetConnection();
            List<KeyValuePair<int, string>> list = new List<KeyValuePair<int, string>>();
            using (SqliteCommand sQLiteCommand2 = new SqliteCommand(string.Format(CultureInfo.InvariantCulture, "PRAGMA [main].table_info({0})", QuoteIdentifier(TableName)), conn))
            {
                using (SqliteDataReader sQLiteDataReader2 = sQLiteCommand2.ExecuteReader())
                {
                    while (sQLiteDataReader2.Read())
                    {
                        if (sQLiteDataReader2.GetInt32(5) > 0)
                        {
                            list.Add(new KeyValuePair<int, string>(sQLiteDataReader2.GetInt32(5), sQLiteDataReader2.GetString(1)));
                        }
                    }
                }
            }
            list.Sort((a, b) => a.Key.CompareTo(b.Key));
            return list.ConvertAll(x => x.Value).ToArray();
        }

        public override Dictionary<string, string[]> GetPrimarykey()
        {
            string[] tables = GetUserTables();
            Dictionary<string, string[]> pkeys = new Dictionary<string, string[]>();
            foreach (var t in tables)
            {
                string[] pKeys = GetPrimarykey(t);
                pkeys.Add(t, pKeys);
            }
            return pkeys;
        }

        public override string DBMS { get { return "SQLite"; } }

        public override DataTable Select(string SQL, ODAParameter[] ParamList, int StartIndex, int MaxRecord, string Orderby)
        {
            string BlockStr = new StringBuilder().Append(SQL)
                .Append(" limit ")
                .Append(MaxRecord.ToString())
                .Append(" offset ")
                .Append(StartIndex.ToString()).ToString();
            return Select(BlockStr, ParamList);
        }

        public override List<T> Select<T>(string SQL, ODAParameter[] ParamList, int StartIndex, int MaxRecord, string Orderby)
        {
            IDbCommand Cmd = OpenCommand();
            IDataReader Dr = null;
            try
            {
                string BlockStr = new StringBuilder().Append(SQL)
                    .Append(" limit ")
                    .Append(MaxRecord.ToString())
                    .Append(" offset ")
                    .Append(StartIndex.ToString()).ToString();
                Cmd.CommandType = CommandType.Text;
                SetCmdParameters(ref Cmd, BlockStr, ParamList);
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

        public override object GetExpressResult(string ExpressionString)
        {
            IDbCommand Cmd = OpenCommand();
            try
            {
                string sql = " SELECT " + ExpressionString + " AS VALUE ";
                Cmd.CommandText = sql;
                Cmd.CommandType = CommandType.Text;
                return Cmd.ExecuteScalar();
            }
            finally
            {
                CloseCommand(Cmd);
            }
        }
        protected override void SetCmdParameters(ref IDbCommand Cmd, string SQL, params ODAParameter[] ParamList)
        {
            if (ParamList != null)
            {
                foreach (ODAParameter pr in ParamList)
                {
                    SqliteParameter param = new SqliteParameter();
                    param.ParameterName = pr.ParamsName;
                    if (pr.Size < 0)
                        param.Size = 1;
                    else
                        param.Size = pr.Size;
                    param.Direction = pr.Direction;
                    switch (pr.DBDataType)
                    {
                        case ODAdbType.ODatetime:
                            param.DbType = DbType.DateTime;
                            if (pr.ParamsValue == null || pr.ParamsValue is DBNull)
                            {
                                param.Value = System.DBNull.Value;
                            }
                            else
                            {
                                if (pr.ParamsValue is DateTime || pr.ParamsValue is DateTime?)
                                {
                                    param.Value = pr.ParamsValue;
                                }
                                else if (string.IsNullOrWhiteSpace(pr.ParamsValue.ToString()))
                                {
                                    param.Value = System.DBNull.Value;
                                }
                                else
                                {
                                    param.Value = Convert.ToDateTime(pr.ParamsValue);
                                }
                            }
                            break;
                        case ODAdbType.ODecimal:
                            param.DbType = DbType.Decimal;
                            if (pr.ParamsValue == null || pr.ParamsValue is DBNull)
                            {
                                param.Value = System.DBNull.Value;
                            }
                            else
                            {
                                if (pr.ParamsValue is decimal || pr.ParamsValue is decimal?)
                                {
                                    param.Value = pr.ParamsValue;
                                }
                                else if (string.IsNullOrWhiteSpace(pr.ParamsValue.ToString()))
                                {
                                    param.Value = System.DBNull.Value;
                                }
                                else
                                {
                                    param.Value = Convert.ToDecimal(pr.ParamsValue);
                                }
                            }
                            break;
                        case ODAdbType.OBinary:
                            param.DbType = DbType.Binary;
                            if (pr.ParamsValue == null || pr.ParamsValue is DBNull)
                            {
                                param.Value = System.DBNull.Value;
                            }
                            else
                            {
                                param.Value = pr.ParamsValue;
                                if (pr.ParamsValue is byte[])
                                {
                                    param.Size = ((byte[])pr.ParamsValue).Length;
                                }
                                else
                                {
                                    throw new ODAException(60011, "Params :" + pr.ParamsName + " Type must be byte[]");
                                }
                            }
                            break;
                        case ODAdbType.OInt:
                            param.DbType = DbType.Int32;
                            if (pr.ParamsValue == null || pr.ParamsValue is DBNull)
                            {
                                param.Value = System.DBNull.Value;
                            }
                            else
                            {
                                if (pr.ParamsValue is int || pr.ParamsValue is int?)
                                {
                                    param.Value = pr.ParamsValue;
                                }
                                else if (string.IsNullOrWhiteSpace(pr.ParamsValue.ToString()))
                                {
                                    param.Value = System.DBNull.Value;
                                }
                                else
                                {
                                    param.Value = Convert.ToInt32(pr.ParamsValue);
                                }
                            }
                            break;
                        case ODAdbType.OChar:
                            param.DbType = DbType.StringFixedLength;
                            if (pr.ParamsValue == null || pr.ParamsValue is DBNull)
                            {
                                param.Value = System.DBNull.Value;
                            }
                            else
                            {
                                param.Value = pr.ParamsValue.ToString();
                            }
                            break;
                        case ODAdbType.OVarchar:
                            param.DbType = DbType.String;
                            if (pr.ParamsValue == null || pr.ParamsValue is DBNull)
                            {
                                param.Value = System.DBNull.Value;
                            }
                            else
                            {
                                param.Value = pr.ParamsValue.ToString();
                            }
                            break;
                        default:
                            param.DbType = DbType.String;
                            param.Value = pr.ParamsValue;
                            break;
                    }
                    ((SqliteParameterCollection)Cmd.Parameters).Add(param);
                }
            }
            Cmd.CommandText = SQL;
        }

        public override string[] GetUserProcedure()
        {
            throw new NotImplementedException("不支持读取SQLite存储过程清单");
        }

        public override DataTable GetUserProcedureArguments(string ProcedureName)
        {
            throw new NotImplementedException("不支持读取SQLite存储过程参数列表");
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="SequenceName"></param>
        /// <returns></returns>
        public override long GetSequenceNextVal(string SequenceName)
        {
            return base.GetSequenceNextVal(SequenceName);
        }
    }
}
