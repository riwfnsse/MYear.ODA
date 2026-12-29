using System.Reflection;

namespace MYear.ODA.DevTools
{
    internal static class Adapters
    {
        public static Dictionary<string, Type> DBAccessDict = new Dictionary<string, Type>();
        static Adapters()
        {
            AddDBAccessType<MYear.ODA.Adapter.DB2>();
            AddDBAccessType<MYear.ODA.Adapter.MsSQL>();
            AddDBAccessType<MYear.ODA.Adapter.MySql>();
            AddDBAccessType<MYear.ODA.Adapter.OdbcInformix>();
            AddDBAccessType<MYear.ODA.Adapter.OledbAccess>();
            AddDBAccessType<MYear.ODA.Adapter.Oracle>();
            AddDBAccessType<MYear.ODA.Adapter.PostgreSQL>();
            AddDBAccessType<MYear.ODA.Adapter.SQLite>();
            // Both SQLite adapters share DBMS="SQLite" for type mapping, but must
            // remain individually selectable in the developer tool.
            AddDBAccessType<MYear.ODA.Adapter.SQLite2>("SQLite2");
            AddDBAccessType<MYear.ODA.Adapter.Sybase>();
            AddDBAccessType<MYear.ODA.Adapter.MySql2>();
            // Init();
        }

        //静态加载
        public static void AddDBAccessType<T>(string RegistrationName = null) where T : DBAccess
        {
            DBAccess db = Activator.CreateInstance(typeof(T), "") as DBAccess;
            if (db != null)
            {
                DBAccessDict.TryAdd(string.IsNullOrWhiteSpace(RegistrationName) ? db.DBMS : RegistrationName, typeof(T));
            }
        }
        // 动态加载Adapter
        //private static void Init()
        //{
        //    Assembly[] Abys = AppDomain.CurrentDomain.GetAssemblies();
        //    List<Type> DBAccessTypes = new List<Type>();
        //    foreach (Assembly a in Abys)
        //    {
        //        Type[] types = a.GetTypes();
        //        foreach (Type t in types)
        //        {
        //            if (t.IsSubclassOf(typeof(DBAccess)))
        //            {
        //                DBAccessTypes.Add(t);
        //            }
        //        }
        //    } 
        //    foreach (Type dbType in DBAccessTypes)
        //    {
        //        DBAccess? db = Activator.CreateInstance(dbType, "") as DBAccess;
        //        if (db != null)
        //        {
        //            DBAccessDict.TryAdd(db.DBMS, dbType);
        //        }
        //    }
        //}

        public static DBAccess InstanceDBAccess(string DBMS, string ConncetionString)
        {
            if (DBAccessDict.ContainsKey(DBMS))
            {
                Type dbType;
                if (DBAccessDict.TryGetValue(DBMS, out dbType))
                {
                    DBAccess db = Activator.CreateInstance(dbType, ConncetionString) as DBAccess;
                    if (db != null)
                        return db;
                }
            }
            return null;
        }
        public static (string comment, string conn) GetDbDescript(string DBMS)
        {
            if (DBAccessDict.ContainsKey(DBMS))
            {
                Type dbType;
                if (DBAccessDict.TryGetValue(DBMS, out dbType))
                {
                    DBAccessDescriptAttribute desc = dbType.GetCustomAttribute<DBAccessDescriptAttribute>();
                    if (desc != null)
                    {
                        return (desc.Comment, desc.ConnectionStringSample);
                    }
                }
            }
            return (string.Empty, string.Empty);
        }
    }
}
