using System;
using System.Collections.Generic;
using System.Data;
using System.Runtime.Serialization;
using System.Text;

namespace MYear.ODA
{
    [Serializable()]
    [DataContract]
    public class ODAParameter
    {
        /// <summary>
        /// 数据库变量标识
        /// </summary>
        public const char ODAParamsMark = '@';
        /// <summary>
        /// 快速创建ODA变量
        /// </summary>
        /// <param name="ParamName"></param>
        /// <param name="ParamVal"></param>
        /// <param name="ColumnName"></param>
        /// <returns></returns>
        public static ODAParameter CreateParam(string ParamName, object ParamVal, string ColumnName = null)
        {
            if (string.IsNullOrWhiteSpace(ParamName))
                throw new ArgumentException("Parameter name cannot be empty.", nameof(ParamName));
            ODAdbType Dt = ODAdbType.OVarchar;
            string cn = ColumnName;
            if (ParamVal is int || ParamVal is int?
                || ParamVal is long || ParamVal is long?
                || ParamVal is decimal || ParamVal is decimal?
                || ParamVal is double || ParamVal is double?
                || ParamVal is float || ParamVal is float?
                || ParamVal is short || ParamVal is short?
                || ParamVal is uint || ParamVal is uint?
                || ParamVal is ushort || ParamVal is ushort?
                || ParamVal is ulong || ParamVal is ulong?
                )
                Dt = ODAdbType.ODecimal;
            else if (ParamVal is DateTime || ParamVal is DateTime?
                || ParamVal is TimeSpan || ParamVal is TimeSpan?)
                Dt = ODAdbType.ODatetime;
            else if (ParamVal is byte[])
                Dt = ODAdbType.OBinary;
            if (ColumnName == null)
                cn = ParamName.TrimStart(ODAParameter.ODAParamsMark);
            return new ODAParameter() { ColumnName = cn, DBDataType = Dt, Direction = ParameterDirection.Input, ParamsName = ParamName, ParamsValue = ParamVal, Size = 2000 };
        }
        /// <summary>
        /// 对应用字段名称--纵向分库时，作为分库条件
        /// </summary>
        [DataMember]
        public string ColumnName { get; set; }
        /// <summary>
        /// SQL查询参数
        /// </summary>
        [DataMember(IsRequired = true)]
        public string ParamsName { get; set; }
        /// <summary>
        /// SQL查询参数对应的数据库值类型
        /// </summary>
        [DataMember(IsRequired = true)]
        public ODAdbType DBDataType { get; set; }
        /// <summary>
        /// 参数的方向
        /// </summary>
        [DataMember]
        public ParameterDirection Direction { get; set; }
        /// <summary>
        /// 参数的最大长度
        /// </summary>
        [DataMember]
        public int Size { get; set; }
        /// <summary>
        /// 参数值
        /// </summary>
        [DataMember]
        public object ParamsValue { get; set; }
    }
}
