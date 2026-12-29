using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace MYear.ODA
{
    [Serializable()]
    [DataContract]
    public class ODAScript
    {

        [DataMember]
        public DMLType ScriptType { get; set; } = DMLType.Other;
        [DataMember]
        public StringBuilder SqlScript { get; set; } = new StringBuilder();
        [DataMember]
        public List<ODAParameter> ParamList { get; set; } = new List<ODAParameter>();
        [DataMember]
        public List<string> TableList { get; set; } = new List<string>();
        public StringBuilder OrderBy { get; set; } = new StringBuilder();
        public ODAScript Merge(ODAScript Child)
        {
            if (Child.SqlScript.Length > 0)
                SqlScript.Append(Child.SqlScript.ToString());
            if (Child.TableList.Count > 0)
                TableList.AddRange(Child.TableList.ToArray());
            if (Child.ParamList.Count > 0)
                ParamList.AddRange(Child.ParamList.ToArray());
            return this;
        }
    }
}
