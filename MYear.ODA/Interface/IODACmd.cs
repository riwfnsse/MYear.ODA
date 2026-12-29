using System;

namespace MYear.ODA
{
    public interface IODACmd
    {
        //ODAContext Ctx { get; set; }
        string CmdName { get; }
        string Alias { get; set; }
        string Schema { get; set; }
        GetDBAccessHandler GetDBAccess { get; set; }
        GenerateSqlEventHandler GenerateSql { get; set; }
        Func<string> GetAlias { get; set; }
        string DBObjectMap { get; set; }
        ODAScript GetSelectSql(params IODAColumns[] Cols);
        bool CanFullTable { get; set; }
    }
}