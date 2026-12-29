using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace MYear.ODA
{
    public interface IDBSchemaInfo
    {
        string ConnString{get;}
        string DBMS { get; }
        string Schema { get; }
        DataTable GetTableColumns();
        string[] GetUserTables();
        string[] GetUserViews();
        string[] GetUserProcedure();
        string[] GetPrimarykey(string TableName);
        Dictionary<string, string[]> GetPrimarykey();
        DataTable GetUniqueIndex(string TableName);
        DataTable GetViewColumns();
        DataTable GetUserProcedureArguments(string ProcedureName);
    }
}
