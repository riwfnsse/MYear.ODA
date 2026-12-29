using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;

namespace MYear.ODA.DevTools
{
    internal static class CurrentDatabase
    {
        private static ODA.DBAccess _DataSource = null;

        public static ODA.IDBAccess DB 
        {
            get { return _DataSource; }
        }
        public static ODA.IDBSchemaInfo DBSchema
        {
            get { return _DataSource; } 
        }
        public static void SetDBAccess(DBAccess dbAccess)
        {
            _DataSource = dbAccess;
            DBConnected(_DataSource, EventArgs.Empty);
        }
        public static event EventHandler DBConnected;
        private static Dictionary<string, Dictionary<string, Dictionary<string, object>>> _ODATypeMap = null;
        public static Dictionary<string, Dictionary<string, Dictionary<string, object>>> ODATypeMap
        {
            get
            {
                if (_ODATypeMap == null)
                {

                    string mapPath = System.IO.Path.Combine(AppContext.BaseDirectory, "DbType.json");
                    if (!System.IO.File.Exists(mapPath))
                        throw new System.IO.FileNotFoundException("Database type mapping file is missing.", mapPath);
                    string dbType = System.IO.File.ReadAllText(mapPath, Encoding.UTF8);
                    _ODATypeMap = JsonSerializer.Deserialize<Dictionary<string, Dictionary<string, Dictionary<string, object>>>>(dbType)
                        ?? throw new System.IO.InvalidDataException("Database type mapping file is empty or invalid: " + mapPath);
                }
                return _ODATypeMap;
            }
        }
        public static void GetTargetsType(string From, string Target, ref DBColumnInfo Column)
        {
            if (From == "MySql2")
                From = "MySql";
            else if (From == "Informix")
                From = "OdbcInformix";
            if (ODATypeMap != null && ODATypeMap.ContainsKey(From))
            {
                var FromDict = ODATypeMap[From]; 
                if (FromDict != null)
                {
                    string trg = "Default";
                    if (FromDict.ContainsKey(Target))
                    {
                        trg = Target;
                    }

                    Dictionary<string, object> TargetDict;
                    if (!FromDict.TryGetValue(trg, out TargetDict))
                        return;
                    if (TargetDict != null && TargetDict.ContainsKey(Column.ColumnType))
                    {
                        string colType = TargetDict[Column.ColumnType].ToString();
                        Column.IsBigData = false;
                        string[] typeInfo = colType.Split(',');
                        if (typeInfo.Length > 0)
                        {
                            Column.ColumnType = typeInfo[0];
                        }
                        if (typeInfo.Length > 1)
                        {
                            if (typeInfo[1] == "0")
                            {
                                Column.NoLength = true;
                                Column.Length = 0;
                            }
                            else
                            {
                                try
                                {
                                    int setLength = 0;
                                    int.TryParse(typeInfo[1],out setLength);
                                    if (Column.Length == 0 && setLength != 0)
                                    {
                                        Column.Length = setLength;
                                    }
                                    else if(setLength != 0)
                                    {
                                        Column.Length = Column.Length * setLength;
                                    }
                                }
                                catch { }
                            }
                        }
                        if (typeInfo.Length > 2 && typeInfo[2].Trim().Equals("y", StringComparison.OrdinalIgnoreCase))
                        {
                            Column.IsBigData = true;
                        } 
                    }
                }
            }

        }
    }
}
