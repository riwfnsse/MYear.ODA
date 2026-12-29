using System;
using System.Collections.Generic;
using System.Text;

namespace MYear.ODA
{
    public interface IGenCmd
    {
        string StartWithExpress { get; }
        string ConnectByParent { get; }
        string PriorChild { get; }
        string ConnectStr { get; }
        string ConnectColumn { get; }
        int MaxLevel { get; }
        bool Distinct { get; }
        string DBObjectMap { get; set; }
        string CmdName { get; }
        List<IODAColumns> WhereList { get; }
        List<IODAColumns> OrList { get; }
        List<SqlOrderbyScript> Orderby { get; }
        List<IODAColumns> Groupby { get; }
        List<IODAColumns> Having { get; }
        List<ODACmd> ListCmd { get; }
        List<SqlJoinScript> JoinCmd { get; }
        List<SqlUnionScript> UnionCmd { get; }
        ODAScript GetCountSql(IODAColumns Col);
        ODAScript GetSelectSql(params IODAColumns[] Cols);
        ODAScript GetDeleteSql();
        ODAScript GetInsertSql(params IODAColumns[] Cols);
        ODAScript GetUpdateSql(params IODAColumns[] Cols);
        ODAScript GetProcedureSql(params IODAColumns[] Params);
        void ValidColumn(params IODAColumns[] Cols);
    }
}
