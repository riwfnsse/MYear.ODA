using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Data.OleDb;

namespace MYear.ODA.Adapter
{
    [DBAccessDescript(Comment = "通过OLEDB连接Access, 需要系统注册OLEDB驱动。 Access文件建立时自动添加了系统表。"
        +" 但Access默认是不显示的，要想看到这些表，得手动设置一下：选择菜单“工具”－“选项”－“视图”，在“系统对象”前面打勾，就能看到如下七个表了： "
        + "MSysAccessObjects、MSysAccessXML、MSysAces、MSysImexColumns、MSysObjects、MSysQueries、MSysRelationShips。"
        + "设置权限：选择菜单“工具”－“安全”－“用户与组的权限”，把这些表的读写权限都勾上。Microsoft.Jet.OLEDB.4.0",
ConnectionStringSample = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=\\directory\\demo.mdb;User Id=admin;Password=; ")]
    public class OledbAccess : DBAccess
    {
        private const char DBParamsMark = ':';
        public OledbAccess(string ConnectionString) : base(ConnectionString){ }
        public override char ParamsMark
        {
            get { return OledbAccess.DBParamsMark; }
        }
        protected override IDbConnection GetConnection()
        {
            if (this.DbConn == null)
            {
                this.DbConn = new OleDbConnection(ConnString);
                ((OleDbConnection)this.DbConn).Disposed += _DBConn_Disposed;
            }
            if (this.DbConn.State == ConnectionState.Closed)
                this.DbConn.Open();
            return this.DbConn;
        }
        private void _DBConn_Disposed(object sender, EventArgs e)
        {
            this.DbConn = null;
        }
        protected override DbDataAdapter GetDataAdapter(IDbCommand SelectCmd)
        {
            return new OleDbDataAdapter((OleDbCommand)SelectCmd);
        }

        public override string[] GetUserTables()
        {
            DataTable dt_table = Select("SELECT [Name] AS TABLE_NAME  FROM [MSysObjects] WHERE (Left([Name],1)<>'~') AND ([Type]=1)  AND [Name] NOT IN ( 'MSysAccessObjects','MSysAccessXML','MSysAces','MSysImexColumns','MSysObjects','MSysQueries','MSysRelationShips')  ORDER BY [Name]", null);
            string[] str = new string[dt_table.Rows.Count];
            for (int i = 0; i < str.Length; i++)
            {
                str[i] = dt_table.Rows[i]["TABLE_NAME"].ToString().Trim();
            }
            return str;
        }
        public override string[] GetPrimarykey(string TableName)
        {
            return null;
        }
        public override Dictionary<string, string[]> GetPrimarykey()
        {
            return new Dictionary<string, string[]>();
        }
        public override string DBMS { get { return "Access"; } }

        public override string[] GetUserViews()
        {
            DataTable dt_table = Select("SELECT [Name] AS VIEW_NAME  FROM [MSysObjects] WHERE (Left([Name],1)<>'~') AND ([Type]=5)  AND [Name] NOT IN ( 'MSysAccessObjects','MSysAccessXML','MSysAces','MSysImexColumns','MSysObjects','MSysQueries','MSysRelationShips')  ORDER BY [Name]", null);
            string[] str = new string[dt_table.Rows.Count];
            for (int i = 0; i < str.Length; i++)
            {
                str[i] = dt_table.Rows[i]["VIEW_NAME"].ToString().Trim();
            }
            return str;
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
            string dbSql = SQL;
            if (ParamList != null)
            {
                foreach (ODAParameter pr in ParamList)
                {
                    dbSql = dbSql.Replace(pr.ParamsName, pr.ParamsName.Replace(ODAParameter.ODAParamsMark, OledbAccess.DBParamsMark));
                    OleDbParameter param = new OleDbParameter();
                    param.ParameterName = pr.ParamsName;
                    if (pr.Size < 0)
                        param.Size = 1;
                    else
                        param.Size = pr.Size;
                    param.Direction = pr.Direction;
                    switch (pr.DBDataType)
                    {
                        case ODAdbType.ODatetime:
                            param.OleDbType = OleDbType.Date;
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
                            param.OleDbType = OleDbType.Decimal;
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
                            param.OleDbType = OleDbType.Binary;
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
                                    throw new ODAException(60001, "Params :" + pr.ParamsName + " Type must be byte[]");
                                }
                            }
                            break;
                        case ODAdbType.OInt:
                            param.OleDbType = OleDbType.Integer;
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
                            param.OleDbType = OleDbType.Char;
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
                            param.OleDbType = OleDbType.VarChar;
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
                            param.OleDbType = OleDbType.VarChar;
                            param.Value = pr.ParamsValue;
                            break;
                    }
                    ((OleDbParameterCollection)Cmd.Parameters).Add(param);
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