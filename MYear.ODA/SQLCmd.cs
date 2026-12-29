using System;
using System.Collections.Generic;
using System.Data;
using System.Reflection;
using System.Text;

namespace MYear.ODA
{
    /// <summary>
    /// 执行用户自定义SQL语
    /// 由于数据库管理系统的不同（如：MsSQL,MySQL,Oracle,DB2,PostgreSQL等)，ORM为实再数据库通用，只能生产数据库通用的DML语句。
    /// 差异部分可以由程序员，自定义。
    /// </summary>
    public class SQLCmd : IODACmd
    {
        GetDBAccessHandler IODACmd.GetDBAccess { get; set; }
        Func<string> IODACmd.GetAlias { get; set; }
        string IODACmd.DBObjectMap { get; set; }
        // Encoding IODACmd.DBCharSet { get; set; }
        GenerateSqlEventHandler IODACmd.GenerateSql { get; set; } 
        bool IODACmd.CanFullTable { get ; set; }

        public string Schema { get; set; }
        public string Alias { get; set; }
        ODAScript IODACmd.GetSelectSql(params IODAColumns[] Cols)
        {
            return new ODAScript() {
                SqlScript = new StringBuilder("NULL"),
                ScriptType = DMLType.Other,
            };
        }

        string IODACmd.CmdName { get { return "User SQL"; } }

        private GetDBAccessHandler GetDBAccess
        {
            get
            {
                return ((IODACmd)this).GetDBAccess;
            }
        }
        public DataTable Select(string Sql, params ODAParameter[] Parameters)
        {
            ODAScript oSql = new ODAScript()
            {
                ScriptType = DMLType.Select
            };
            oSql.SqlScript.Append(Sql);
            if (Parameters != null)
                oSql.ParamList.AddRange(Parameters);
            var db = GetDBAccess(oSql); 
            return db.Select(oSql.SqlScript.ToString(), oSql.ParamList.ToArray());
        }

        public DataTable Select(int StartIndex, int MaxRecord, string Sql, string OrderBy, params ODAParameter[] Parameters)
        {
            ODAScript oSql = new ODAScript()
            {
                ScriptType = DMLType.Select
            };
            oSql.SqlScript.Append(Sql);
            if (Parameters != null)
                oSql.ParamList.AddRange(Parameters);
            var db = GetDBAccess(oSql);
            return db.Select(oSql.SqlScript.ToString(), oSql.ParamList.ToArray(), StartIndex, MaxRecord, OrderBy);
        }

        public List<T> Select<T>(string Sql, params ODAParameter[] Parameters) where T : class
        {
            ODAScript oSql = new ODAScript()
            {
                ScriptType = DMLType.Select
            };
            oSql.SqlScript.Append(Sql);
            if (Parameters != null)
                oSql.ParamList.AddRange(Parameters);
            var db = GetDBAccess(oSql);
            return db.Select<T>(oSql.SqlScript.ToString(), oSql.ParamList.ToArray());
        }
        public virtual List<T> Select<T>(int StartIndex, int MaxRecord, string Sql, string OrderBy, params ODAParameter[] Parameters) where T : class
        {
            ODAScript oSql = new ODAScript()
            {
                ScriptType = DMLType.Select
            };
            oSql.SqlScript.Append(Sql);
            if (Parameters != null)
                oSql.ParamList.AddRange(Parameters);
            var db = GetDBAccess(oSql);
            return db.Select<T>(oSql.SqlScript.ToString(), oSql.ParamList.ToArray(), StartIndex, MaxRecord, OrderBy);
        }

        public dynamic SelectDynamicFirst(string Sql, params ODAParameter[] Parameters)
        {
            ODAScript oSql = new ODAScript()
            {
                ScriptType = DMLType.Select
            };
            oSql.SqlScript.Append(Sql);
            if (Parameters != null)
                oSql.ParamList.AddRange(Parameters);

            var db = GetDBAccess(oSql);
            var dt = db.Select(oSql.SqlScript.ToString(), oSql.ParamList.ToArray(), 0, 1, "");
            ODynamicModel M = new ODynamicModel();
            if (dt != null && dt.Rows.Count > 0)
            {
                foreach (DataColumn c in dt.Columns)
                {
                    M.Add(c.ColumnName, dt.Rows[0][c.ColumnName]);
                }
            }
            return M;
        }

        public bool Update(string Sql, params ODAParameter[] Parameters)
        {
            return Execute(Sql, DMLType.Update, Parameters);
        }

        public bool Insert(string Sql, params ODAParameter[] Parameters)
        {
            return Execute(Sql, DMLType.Insert, Parameters);
        }

        public bool Delete(string Sql, params ODAParameter[] Parameters)
        {
            return Execute(Sql, DMLType.Delete, Parameters);
        }

        public DataSet Procedure(string Sql, params ODAParameter[] Parameters)
        {
            ODAScript oSql = new ODAScript()
            {
                ScriptType =  DMLType.Procedure
            };
            oSql.SqlScript.Append(Sql);
            if (Parameters != null)
                oSql.ParamList.AddRange(Parameters);
            var db = GetDBAccess(oSql);
            return db.ExecuteProcedure(oSql.SqlScript.ToString(), oSql.ParamList.ToArray());
        }

        private bool Execute(string Sql, DMLType sqlType,  params ODAParameter[] Parameters)
        {
            ODAScript oSql = new ODAScript()
            {
                ScriptType = sqlType
            };
            oSql.SqlScript.Append(Sql);
            if (Parameters != null)
                oSql.ParamList.AddRange(Parameters);
            var db = GetDBAccess(oSql);
            return db.ExecuteSQL(oSql.SqlScript.ToString(), oSql.ParamList.ToArray()) > 0;
        }
    }
}
