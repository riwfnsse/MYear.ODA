using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.SQLite;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;

namespace MYear.ODA.Adapter
{
    [DBAccessDescript(Comment = "使用System.Data.SQLite 并把SQLite.Interop.dll编译到资源中"
        + " Data Source=./sqlite.db;Version=3;UseUTF16Encoding=True;Password=myPassword;Legacy Format=True;"
        + " Pooling=False;Max Pool Size=100;Read Only=True;DateTimeFormat=Ticks;BinaryGUID=False;Cache Size=2000;Page Size=1024;",
        ConnectionStringSample = "Data Source=./sqlite.db")]
    public class SQLite2 : DBAccess
    {
        public override string[] ObjectFlag
        {
            get { return new string[] { "\"", "\"" }; }
        }
        static SQLite2()
        {
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                if (RuntimeInformation.ProcessArchitecture == Architecture.X64)
                {
                    ReleaseDependence("MYear.ODA.Adapter.SQLite2.runtimes.win_x64.native.SQLite.Interop.dll"); 
                }
                else if (RuntimeInformation.ProcessArchitecture == Architecture.Arm64)
                {
                    ReleaseDependence("MYear.ODA.Adapter.SQLite2.runtimes.win_arm64.native.e_sqlite3.dll"); 
                }
                else
                {
                    ReleaseDependence("MYear.ODA.Adapter.SQLite2.runtimes.win_x86.native.SQLite.Interop.dll");
                }
            }
            else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
            {
                if (RuntimeInformation.ProcessArchitecture == Architecture.X64)
                {
                    ReleaseDependence("MYear.ODA.Adapter.SQLite2.runtimes.linux_x64.native.SQLite.Interop.dll"); 
                }
                else if (RuntimeInformation.ProcessArchitecture == Architecture.Arm64)
                {
                    ReleaseDependence("MYear.ODA.Adapter.SQLite2.runtimes.linux_arm64.native.libe_sqlite3.so");
                }
                else if (RuntimeInformation.ProcessArchitecture == Architecture.X86)
                {
                    ReleaseDependence("MYear.ODA.Adapter.SQLite2.runtimes.linux_x86.native.libe_sqlite3.so"); 
                }
            }
            else if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
            {
                if (RuntimeInformation.ProcessArchitecture == Architecture.X64)
                {
                    ReleaseDependence("MYear.ODA.Adapter.SQLite2.runtimes.osx_x64.native.libe_sqlite3.dylib"); 
                }
                else if (RuntimeInformation.ProcessArchitecture == Architecture.Arm64)
                {
                    ReleaseDependence("MYear.ODA.Adapter.SQLite2.runtimes.osx_arm64.native.libe_sqlite3.dylib"); 
                }
            }
        }
        static void ReleaseDependence(string EmbeddedAssets)
        {
            //MYear.ODA.Adapter.SQLite2.runtimes.linux_arm64.native.libe_sqlite3.so
            //MYear.ODA.Adapter.SQLite2.runtimes.linux_x64.native.libe_sqlite3.so
            //MYear.ODA.Adapter.SQLite2.runtimes.linux_x86.native.libe_sqlite3.so
            //MYear.ODA.Adapter.SQLite2.runtimes.linux_x64.native.SQLite.Interop.dll
            //MYear.ODA.Adapter.SQLite2.runtimes.osx_x64.native.SQLite.Interop.dll
            //MYear.ODA.Adapter.SQLite2.runtimes.win_arm64.native.e_sqlite3.dll
            //MYear.ODA.Adapter.SQLite2.runtimes.win_x64.native.SQLite.Interop.dll
            //MYear.ODA.Adapter.SQLite2.runtimes.win_x86.native.SQLite.Interop.dll
            //MYear.ODA.Adapter.SQLite2.runtimes.osx_arm64.native.libe_sqlite3.dylib
            //MYear.ODA.Adapter.SQLite2.runtimes.osx_x64.native.libe_sqlite3.dylib 
            string[] fileNames =EmbeddedAssets.Split(new string[] { ".native." }, StringSplitOptions.RemoveEmptyEntries);
            FileInfo fi = new FileInfo(string.Format("{0}{1}", AppDomain.CurrentDomain.BaseDirectory, fileNames[1]));
            if (!fi.Exists)
            {
                if (!fi.Directory.Exists)
                    fi.Directory.Create();
                var sqliteType = typeof(SQLite2);
                var stream = sqliteType.Assembly.GetManifestResourceStream("MYear.ODA.Adapter.SQLite2.runtimes.osx_arm64.native.libe_sqlite3.dylib");
                var fileStream = fi.OpenWrite();
                try
                {
                    if (stream is null)
                        return;
                    stream.CopyTo(fileStream);
                    fileStream.Flush();
                    fileStream.Close();
                }
                finally
                {
                    fileStream.Close();
                    stream.Close();
                }
            }
        }
        public SQLite2(string ConnectionString)
            : base(ConnectionString)
        { 
        }
        protected override IDbConnection GetConnection()
        {
            if (this.DbConn == null)
            {
                this.DbConn = new SQLiteConnection(ConnString);
                ((SQLiteConnection)this.DbConn).Disposed += _DBConn_Disposed;
            }
            if (this.DbConn.State == ConnectionState.Closed)
                this.DbConn.Open();
            return this.DbConn;
        }
        private void _DBConn_Disposed(object sender, EventArgs e)
        {
            this.DbConn = null;
        }

        public static void CreateDataBase(string FileName)
        {
            SQLiteConnection.CreateFile(FileName);
        }
        protected override DbDataAdapter GetDataAdapter(IDbCommand SelectCmd)
        { 
            return new SQLiteDataAdapter((SQLiteCommand)SelectCmd);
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
            SQLiteConnection conn = (SQLiteConnection)this.GetConnection();
            List<KeyValuePair<int, string>> list = new List<KeyValuePair<int, string>>();
            using (SQLiteCommand sQLiteCommand2 = new SQLiteCommand(string.Format(CultureInfo.InvariantCulture, "PRAGMA [main].table_info({0})", QuoteIdentifier(TableName)), conn))
            {
                using (SQLiteDataReader sQLiteDataReader2 = sQLiteCommand2.ExecuteReader())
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
                    SQLiteParameter param = new SQLiteParameter();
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
                    ((SQLiteParameterCollection)Cmd.Parameters).Add(param);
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
