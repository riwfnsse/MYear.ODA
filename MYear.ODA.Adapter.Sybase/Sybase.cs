
using AdoNetCore.AseClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Text;

namespace MYear.ODA.Adapter
{
    [DBAccessDescript(Comment = "ODA访问 Sybase 数据库的适配器，AdoNetCore.AseClient 0.19.2",
ConnectionStringSample = "Data Source='myASEserver'; Port=5000; Database='myDBname'; UID='username'; PWD='password';")]
    public class Sybase : DBAccess
    {
        private const char DBParamsMark = ':';
        public Sybase(string ConnectionString)
            : base(ConnectionString)
        {
        }
        public override char ParamsMark
        {
            get { return Sybase.DBParamsMark; }
        } 
        protected override IDbConnection GetConnection()
        {
            if (this.DbConn == null)
            {
                this.DbConn = new AseConnection(ConnString);
                ((AseConnection)this.DbConn).Disposed += (s, e) =>{this.DbConn = null;};
            }
            if (this.DbConn.State == ConnectionState.Closed)
                this.DbConn.Open();
            return this.DbConn;
        }
        protected override DbDataAdapter GetDataAdapter(IDbCommand SelectCmd)
        {
            return new AseDataAdapter((AseCommand)SelectCmd);
        }
        public override DateTime GetDBDateTime()
        {
            IDbCommand Cmd = OpenCommand();
            try
            {
                string sql = "SELECT getdate() as  DB_DATETIME ";
                Cmd.CommandText = sql;
                Cmd.CommandType = CommandType.Text;
                return Convert.ToDateTime(Cmd.ExecuteScalar());
            }
            finally
            {
                CloseCommand(Cmd);
            }
        }
        public override string[] GetUserTables()
        {
            DataTable dt_table = this.Select("SELECT T.name TABLE_NAME FROM sysobjects T WHERE  T.type='U' ORDER BY TABLE_NAME", null);
            string[] str = new string[dt_table.Rows.Count];
            for (int i = 0; i < str.Length; i++)
            {
                str[i] = dt_table.Rows[i]["TABLE_NAME"].ToString();
            }
            return str;
        }
        public override string[] GetUserViews()
        {
            DataTable dt_table = this.Select("SELECT V.name VIEW_NAME FROM sysobjects  V WHERE V.type ='V' AND V.name <>'sysquerymetrics' ORDER BY  VIEW_NAME", null);
            string[] str = new string[dt_table.Rows.Count];
            for (int i = 0; i < str.Length; i++)
            {
                str[i] = dt_table.Rows[i]["VIEW_NAME"].ToString();
            }
            return str;
        }
        public override string DBMS { get { return "Sybase"; } }

        public override DataTable GetTableColumns()
        {
            string sql_tabcol = new StringBuilder().Append(" SELECT SOBJ.name AS TABLE_NAME, SCOL.name AS COLUMN_NAME ,")
            //.Append(" CASE STYPE.name  WHEN 'sysname'  THEN 'OVarchar' WHEN 'sql_varint'  THEN 'OVarchar'    WHEN 'varchar' THEN 'OVarchar' WHEN 'char'  THEN 'OChar' ")
            //.Append(" WHEN 'nchar'  THEN 'OChar' WHEN 'ntext'  THEN 'OVarchar'  WHEN 'nvarchar'  THEN 'OVarchar'  WHEN 'text'  THEN 'OVarchar' WHEN 'varchar'  THEN 'OVarchar' ")
            //.Append(" WHEN 'bigint'  THEN 'ODecimal'  WHEN 'decimal'  THEN 'ODecimal'   WHEN 'float'  THEN 'ODecimal'   WHEN 'money'  THEN 'ODecimal' ")
            //.Append(" WHEN 'numeric'  THEN 'ODecimal'    WHEN 'real'  THEN 'ODecimal'   WHEN 'smallmoney'  THEN 'ODecimal' ")
            //.Append(" WHEN 'int'  THEN 'OInt'  WHEN 'smallint'  THEN 'OInt'    WHEN 'bit'  THEN 'OInt'  ")
            //.Append(" WHEN 'datetime'  THEN 'ODatetime'  WHEN 'smalldatetime'  THEN 'ODatetime'  WHEN 'smalldatetime'  THEN 'ODatetime'  ")
            //.Append(" WHEN 'binary'  THEN 'OBinary'  WHEN 'image'  THEN 'OBinary'  WHEN 'timestamp'  THEN 'OBinary'    WHEN 'varbinary'  THEN 'OBinary' ")
            //.Append(" ELSE  STYPE.name  END AS DATATYPE ,")
            .Append("  CASE STYPE.name AS DATATYPE ,")
            .Append(" SCOL.length AS LENGTH,SCOL.scale AS SCALE, 'INPUT' AS DIRECTION ")
            .Append(" FROM sysobjects SOBJ,syscolumns SCOL,systypes STYPE ")
            .Append(" WHERE  SOBJ.type  = 'U' ")
            .Append(" AND SOBJ.id = SCOL.id")
            .Append(" AND STYPE.usertype = SCOL.usertype")
            .Append(" ORDER BY  TABLE_NAME , COLUMN_NAME ").ToString();
            DataTable Dt = Select(sql_tabcol, null);
            Dt.TableName = "TABLE_COLUMN";
            return Dt;
        }
        public override DataTable GetViewColumns()
        {
            string sql_view = new StringBuilder().Append("SELECT SOBJ.name AS TABLE_NAME, SCOL.name AS COLUMN_NAME ,")
            //.Append(" CASE STYPE.name  WHEN 'sysname'  THEN 'OVarchar' WHEN 'sql_varint'  THEN 'OVarchar'    WHEN 'varchar' THEN 'OVarchar' WHEN 'char'  THEN 'OChar' ")
            //.Append(" WHEN 'nchar'  THEN 'OChar' WHEN 'ntext'  THEN 'OVarchar'  WHEN 'nvarchar'  THEN 'OVarchar'  WHEN 'text'  THEN 'OVarchar' WHEN 'varchar'  THEN 'OVarchar' ")
            //.Append(" WHEN 'bigint'  THEN 'ODecimal'  WHEN 'decimal'  THEN 'ODecimal'   WHEN 'float'  THEN 'ODecimal'   WHEN 'money'  THEN 'ODecimal' ")
            //.Append(" WHEN 'numeric'  THEN 'ODecimal'    WHEN 'real'  THEN 'ODecimal'   WHEN 'smallmoney'  THEN 'ODecimal' ")
            //.Append(" WHEN 'int'  THEN 'OInt'  WHEN 'smallint'  THEN 'OInt'    WHEN 'bit'  THEN 'OInt'  ")
            //.Append(" WHEN 'datetime'  THEN 'ODatetime'  WHEN 'smalldatetime'  THEN 'ODatetime'  WHEN 'smalldatetime'  THEN 'ODatetime'  ")
            //.Append(" WHEN 'binary'  THEN 'OBinary'  WHEN 'image'  THEN 'OBinary'  WHEN 'timestamp'  THEN 'OBinary'    WHEN 'varbinary'  THEN 'OBinary' ")
            //.Append(" ELSE  STYPE.name  END AS DATATYPE ,")

            .Append(" STYPE.name AS DATATYPE ,")
            .Append(" SCOL.length AS LENGTH,SCOL.scale AS SCALE,  'INPUT' AS DIRECTION ")
            .Append(" FROM sysobjects SOBJ,syscolumns SCOL,systypes STYPE ")
            .Append(" WHERE  SOBJ.type  = 'V' ")
            .Append(" AND SOBJ.name <>'sysquerymetrics'")
            .Append(" AND SOBJ.id = SCOL.id")
            .Append(" AND STYPE.usertype = SCOL.usertype")
            .Append(" ORDER BY  TABLE_NAME , COLUMN_NAME ").ToString();
            DataTable Dt = Select(sql_view, null);
            Dt.TableName = "VIEW_COLUMN";
            return Dt;
        }

        public override string[] GetPrimarykey(string TableName)
        {
            return null;
        }

        public override Dictionary<string, string[]> GetPrimarykey()
        {
            return new Dictionary<string, string[]>();
        }

        //public override bool Import(DataTable Data,ODAParameter[] Prms)
        //{
        //    AseBulkCopy sqlbulkcopy = null;
        //    IDbConnection conn = null;
        //    DataTable ImportData = Data.Copy();
        //    try
        //    {
        //        if (this.Transaction == null)
        //        {
        //            conn = this.GetConnection();
        //            sqlbulkcopy = new AseBulkCopy((AseConnection)conn, AseBulkCopyOptions.KeepIdentity | AseBulkCopyOptions.KeepNulls | AseBulkCopyOptions.TableLock | AseBulkCopyOptions.UseInternalTransaction, null);
        //        }
        //        else
        //        {
        //            sqlbulkcopy = new AseBulkCopy((AseConnection)this.Transaction.Connection, AseBulkCopyOptions.KeepIdentity | AseBulkCopyOptions.KeepNulls | AseBulkCopyOptions.TableLock, (AseTransaction)this.Transaction);
        //        }

        //        for (int i = 0; i < Prms.Length; i++)
        //        {
        //            if (ImportData.Columns.Contains(Prms[i].ColumnName))
        //            {
        //                AseBulkCopyColumnMapping colMap = new AseBulkCopyColumnMapping(Prms[i].ColumnName, Prms[i].ParamsName);
        //                sqlbulkcopy.ColumnMappings.Add(colMap);
        //            }
        //        }
        //        sqlbulkcopy.BulkCopyTimeout = 600000;
        //        //需要操作的数据库表名  
        //        sqlbulkcopy.DestinationTableName = ImportData.TableName;
        //        //将内存表表写入  
        //        sqlbulkcopy.WriteToServer(ImportData);
        //        sqlbulkcopy.Close();
        //        return true;
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new ODAException(60012, string.Format("Import data into table [{0}] error:{1}", ImportData.TableName, ex.Message));
        //    }
        //    finally
        //    {
        //        if (conn != null)
        //        {
        //            conn.Close();
        //            conn.Dispose();
        //        }
        //        if (sqlbulkcopy != null)
        //        {
        //            sqlbulkcopy.Close();
        //            sqlbulkcopy = null;
        //        }
        //    }
        //}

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
            string dbSql = SQL;
            if (ParamList != null)
            {
                foreach (ODAParameter pr in ParamList)
                {
                    dbSql = dbSql.Replace(pr.ParamsName, pr.ParamsName.Replace(ODAParameter.ODAParamsMark, Sybase.DBParamsMark));
                    AseParameter param = new AseParameter();
                    param.ParameterName = pr.ParamsName.Replace(ODAParameter.ODAParamsMark, Sybase.DBParamsMark);
                    if (pr.Size < 0)
                        param.Size = 1;
                    else
                        param.Size = pr.Size;
                    param.Direction = pr.Direction;
                    switch (pr.DBDataType)
                    {
                        case ODAdbType.ODatetime:
                            param.AseDbType = AseDbType.DateTime;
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
                            param.AseDbType = AseDbType.Decimal;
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
                            param.AseDbType = AseDbType.Image;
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
                                    throw new ODAException(60013, "Params :" + pr.ParamsName + " Type must be byte[]");
                                }
                            }
                            break;
                        case ODAdbType.OInt:
                            param.AseDbType = AseDbType.Integer;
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
                            param.AseDbType = AseDbType.UniChar;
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
                            param.AseDbType = AseDbType.UniVarChar;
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
                            param.AseDbType = AseDbType.VarChar;
                            param.Value = pr.ParamsValue;
                            break;
                    }
                    ((AseParameterCollection)Cmd.Parameters).Add(param);
                }
            }
            Cmd.CommandText = dbSql; 
        }
        public override string[] GetUserProcedure()
        {
            throw new NotImplementedException();
        }
        public override DataTable GetUserProcedureArguments(string ProcedureName)
        {
            throw new NotImplementedException();
        } 
    }
}
