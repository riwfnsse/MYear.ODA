using System;
using System.Collections.Generic;
using System.Data;

namespace MYear.ODA
{
    public interface IDBAccess
    { 
        int CommandTimeOut { get; set; }
        char ParamsMark { get; }
        string ConnString { get; set; }
        string Database { get; }
        string[] ObjectFlag { get; }
        Action<IDbCommand> ExecutedSqlCommand{get;set;}
        void SetTransaction(ODATransaction Tran);
        DataSet ExecuteProcedure(string SQL, params ODAParameter[] ParamList);
        int ExecuteSQL(string SQL, params ODAParameter[] ParamList);
        DateTime GetDBDateTime();
        object GetExpressResult(string ExpressionString);
        long GetSequenceNextVal(string SequenceName);
        List<T> Select<T>(string SQL,params ODAParameter[] ParamList) where T : class;
        List<T> Select<T>(string SQL, ODAParameter[] ParamList, int StartIndex, int MaxRecord,string Orderby) where T : class;
        List<T> Select<T>(string SQL, ODAParameter[] ParamList, string StartWithExpress, string ConnectBy, string Prior, string ConnectColumn, string ConnectChar, int MaxLevel) where T : class;
        DataTable Select(string SQL, params ODAParameter[] ParamList);
        DataTable Select(string SQL, ODAParameter[] ParamList, int StartIndex, int MaxRecord,string Orderby);
        object[] SelectFirst(string SQL, params ODAParameter[] ParamList); 
        DataTable Select(string SQL, ODAParameter[] ParamList, string StartWithExpress, string ConnectBy, string Prior, string ConnectColumn, string ConnectChar, int MaxLevel);
        bool Import(DataTable Data,  ODAParameter[] Prms); 
    }
}
