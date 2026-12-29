using System;
using System.Runtime.Serialization;

namespace MYear.ODA
{
    public class ODAException : Exception
    {
        public int ExceptionCode { get; set; }
        public ODAException(string Msg)
            : base(Msg)
        {
            ExceptionCode = 1000001;
        }

        public ODAException(int Excode, string Msg)
            : base(string.Format("ODA-{0} {1}" , Excode , Msg))
        {
            ExceptionCode = Excode;
        }
    }
    //public enum DBATranport
    //{
    //    Http,
    //    Tcp,
    //    Ipc,
    //    Msmq,
    //} 
    //[Serializable()]
    //public enum DataBaseType
    //{
    //    DbAMsSQL,
    //    DbAMySql,
    //    DbAOdbcInformix,
    //    DbAOledbAccess,
    //    DbAOracle,
    //    DbASybase,
    //    DbADB2,
    //    DbASQLite,
    //    DbAReflection,
    //}
    //[Serializable()]
    //public enum DBMSType
    //{
    //    UserDefined,
    //    MsSQL,
    //    MySql,
    //    Oracle,
    //    Sybase,
    //    DB2,
    //    SQLite,
    //    PostgreSQL
    //}
    [Serializable()]
    public enum ODAdbType
    {
        //Other = 0,
        OBinary = 1,
        OCursor = 2,
        ODatetime = 3,
        ODecimal = 4,
        OInt = 5,
        OChar = 6,
        OVarchar = 7,
        /// <summary>
        /// 主要针对存储过程数组参数
        /// </summary>
        OArrary = 8,
    }
    public class ValuesCollection
    {
        [DataMember]
        public string ParamName { get; set; }
        [DataMember]
        public object ReturnValue { get; set; }
    }

    public delegate IDBAccess GetDBAccessHandler(ODAScript ODASql );

    public class GenerateSqlEventArg : EventArgs
    {
        public GenerateSqlEventArg(DMLType type) {
            Type = type;
        }
        public DMLType Type { get; private set; }
        public IGenCmd Cmd{ get; set; }
        public IODAColumns[] Columns { get; set; }
    }
   
    /// <summary>
    /// 生成SQL事件
    /// </summary>
    /// <param name="src"></param>
    /// <param name="args"></param>
    public delegate void GenerateSqlEventHandler(object src, GenerateSqlEventArg args);

    public class IssueSqlEventArg : EventArgs
    {
        public IDBAccess DBAccess { get; set; }
        public ODATransaction Transaction { get; set; }
        public ODAScript SqlParams { get; set; }
    }
    /// <summary>
    /// SQL语句下发给DB事件
    /// </summary>
    /// <param name="src"></param>
    /// <param name="args"></param>
    public delegate void IssueSqlEventHandler(object src, IssueSqlEventArg args);
    public class ExecutedEventArgs : EventArgs
    {
        public IDBAccess DBA { get; set; }
        public string SQL { get; set; }
        public object[] SqlParams { get; set; }
    }
    /// <summary>
    /// SQL语句执行完成事件
    /// </summary>
    /// <param name="source"></param>
    /// <param name="args"></param>
    public delegate void ODAExecutedEventHandler(object source, ExecutedEventArgs args);


    [AttributeUsage(AttributeTargets.Class)]
    public class DBAccessDescriptAttribute : Attribute
    {
        public string ConnectionStringSample { get; set; }
        public string Comment { get; set; }
    }

}
