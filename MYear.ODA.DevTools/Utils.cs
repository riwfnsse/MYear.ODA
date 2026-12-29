using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace MYear.ODA.DevTools
{
    public class DBColumnInfo
    {
        public string ColumnName { get; set; }
        public int Length { get; set; }
        public int Scale { get; set; }
        public string ColumnType { get; set; }
        public bool NoLength { get; set; }
        public bool NotNull { get; set; }
        public bool IsBigData { get; set; }
    }

    public class TransferParams
    {

        public DBAccess Sourcedb { get; set; }
        public DBAccess Targetdb { get; set; }
        public bool NeedTransData { get; set; }
        public bool NeedTransTable { get; set; }
        public bool TableScript { get; set; }
        public DataTable SrcTables { get; set; }
        public List<string> TranTable { get; set; }
        public DataTable SrcData { get; set; }
    }

    public class ReportStatus
    {
        public string TransObject { get; set; }
        public string TransType { get; set; }
        public int Percent { get; set; }
    }
}
