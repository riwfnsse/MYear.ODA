using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace MYear.ODA
{
    /// <summary>
    /// 数据操作类型
    /// </summary>
    public enum DMLType
    {
        Other = 1,
        Insert = 2,
        Delete = 3,
        Select = 4,
        Update = 5,
        BeginTransation = 6,
        Commit = 7,
        Rollback = 8,
        Import = 9,
        Procedure = 10,
        InsertSelect = 11,
    }
    [Serializable()]
    [DataContract]

    public class SqlJoinScript
    {
        public ODACmd JoinCmd { get; set; }
        public string JoinScript { get; set; }
    }
    public class SqlUnionScript
    {
        public ODAView UnionCmd { get; set; }
        public string JoinScript { get; set; }
    }

    public class SqlOrderbyScript
    {
        public IODAColumns OrderbyCol { get; set; }
        public string OrderbyScript { get; set; }
    }

}
