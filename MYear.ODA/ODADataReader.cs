using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;

namespace MYear.ODA
{
    public static class ODADataReader
    {
        #region 数据类型转换
        /// <summary>
        /// 表数据转实体对象
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="dt"></param>
        /// <returns></returns>
        public static List<T> ConvertToList<T>(DataTable dt)
        {
            DataTableReader Dr = new DataTableReader(dt);
            List<T> list = ReadData<T>(Dr);
            Dr.Close();
            return list;
        }
        /// <summary>
        /// 读取数据库表数据并转实体对象
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="Dr"></param>
        /// <returns></returns>
        public static List<T> ReadData<T>(IDataReader Dr)
        {
            List<T> list = new List<T>();
            if (Dr.FieldCount > 0)
            {
                var create = ODAReflection.GetCreator<T>(Dr);
                while (Dr.Read())
                {
                    list.Add(create(Dr));
                }
            }
            return list;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="Model">全量数据</param>
        /// <param name="StartWithExpress">递归起始条件表达式："[字段] ='根菜单'"</param>
        /// <param name="ConnectBy">父级字段名称</param>
        /// <param name="Prior">子级字段名称</param>
        /// <param name="ConnectColumn">指定新建父子连接字段，指示数据连接过程，即路径（可选参数）</param>
        /// <param name="ConnectChar">连接字段数据，指定父子数据之间的连接符（可选参数）</param>
        /// <param name="PerentColumnString">连接字段数据，归递连接起始符号（可选参数）</param>
        /// <param name="Deep">递归深度初始深度，默认0</param>
        /// <param name="MaxLevel">最大递归深度</param>
        /// <returns></returns>
        public static DataTable Recursion(DataTable Model, string StartWithExpress, string ConnectBy, string Prior, string ConnectColumn, string ConnectChar, string PerentColumnString, int Deep, int MaxLevel)
        {
            if (Model == null)
                throw new ArgumentNullException(nameof(Model));
            if (!Model.Columns.Contains(ConnectBy) || !Model.Columns.Contains(Prior))
                throw new ODAException(50003, "DataModel not contain ConnectBy or Prior Column");
            if (!string.IsNullOrEmpty(ConnectColumn) && !Model.Columns.Contains(ConnectColumn))
                throw new ODAException(50002, "DataModel not contain Column:" + ConnectColumn);
            // Zero used to mean unlimited and allowed a cyclic graph to overflow the
            // stack. Treat non-positive values as the documented hard upper bound.
            int effectiveMaxLevel = MaxLevel <= 0 ? 32 : Math.Min(MaxLevel, 32);
            DataTable result = Model.Clone();
            if (Deep > effectiveMaxLevel)
                return result;
            // Only the caller-supplied startup expression is evaluated by DataTable.
            // Every parent/child match below compares row values directly, so a row
            // value is never interpreted as expression syntax.
            DataRow[] roots = Model.Select(StartWithExpress, ConnectBy);
            HashSet<string> ancestors = new HashSet<string>();
            foreach (DataRow root in roots)
            {
                string key = Convert.ToString(root[Prior], CultureInfo.InvariantCulture) ?? string.Empty;
                if (!ancestors.Add(key))
                    continue;
                result.Rows.Add(root.ItemArray);
                string pathPrefix = PerentColumnString ?? string.Empty;
                if (!String.IsNullOrWhiteSpace(ConnectColumn))
                {
                    pathPrefix += root[ConnectColumn].ToString();
                    result.Rows[result.Rows.Count - 1][ConnectColumn] = pathPrefix;
                    pathPrefix += ConnectChar;
                }
                DataTable children = RecursionChildren(Model, key, ConnectBy, Prior, ConnectColumn, ConnectChar, pathPrefix, Deep + 1, effectiveMaxLevel, ancestors);
                result.Merge(children);
                ancestors.Remove(key);
            }
            return result;
        }

        private static DataTable RecursionChildren(DataTable Model, string parentKey, string ConnectBy, string Prior, string ConnectColumn, string ConnectChar, string PerentColumnString, int Deep, int MaxLevel, HashSet<string> ancestors)
        {
            DataTable Rtldt = Model.Clone();
            if (Deep <= MaxLevel)
            {
                foreach (DataRow candidate in Model.Rows)
                {
                    string candidateParent = Convert.ToString(candidate[ConnectBy], CultureInfo.InvariantCulture) ?? string.Empty;
                    if (!string.Equals(candidateParent, parentKey, StringComparison.Ordinal))
                        continue;

                    string key = Convert.ToString(candidate[Prior], CultureInfo.InvariantCulture) ?? string.Empty;
                    if (!ancestors.Add(key))
                        continue;
                    Rtldt.Rows.Add(candidate.ItemArray);
                    string childPrefix = PerentColumnString ?? string.Empty;
                    if (!String.IsNullOrWhiteSpace(ConnectColumn))
                    {
                        childPrefix += candidate[ConnectColumn].ToString();
                        Rtldt.Rows[Rtldt.Rows.Count - 1][ConnectColumn] = childPrefix;
                        childPrefix += ConnectChar;
                    }
                    DataTable dtChild = RecursionChildren(Model, key, ConnectBy, Prior, ConnectColumn, ConnectChar, childPrefix, Deep + 1, MaxLevel, ancestors);
                    Rtldt.Merge(dtChild);
                    ancestors.Remove(key);
                }
            }
            return Rtldt;
        }
        #endregion
        public static DateTime GetODADateTime(this IDataRecord dr, int i)
        {
            //return dr.GetDateTime(i);

            if (dr.IsDBNull(i))
                return new DateTime(1900, 1, 1);
            // dr.GetDataTypeName(i);
            return dr.GetDateTime(i); 
            //object dt = dr.GetValue(i);
            //if (dt is DateTime)
            //{
            //    return (DateTime)dt;
            //}
            //else if (dt is MySql.Data.Types.MySqlDateTime)
            //{
            //    if (((MySql.Data.Types.MySqlDateTime)dt).IsValidDateTime)
            //    {
            //        return ((MySql.Data.Types.MySqlDateTime)dt).GetDateTime();
            //    }
            //    return new DateTime(1900, 1, 1);
            //}
            //return (DateTime)Convert.ChangeType(dr.GetValue(i), typeof(DateTime), CultureInfo.CurrentCulture);
        }
        public static object GetEnumDigit(this IDataRecord dr, int i,Type EnumType )
        { 
            return Enum.ToObject(EnumType, dr.GetValue(i));
        } 
        public static object GetEnumString(this IDataRecord dr, int i, Type EnumType)
        {
            return Enum.Parse(EnumType, dr.GetString(i));
        }
        public static byte[] GetBytes(this IDataRecord dr, int i)
        {
           return dr.GetValue(i) as byte[];
        }
        public static char[] GetChars(this IDataRecord dr, int i)
        {
            return dr.GetValue(i) as char[];
        } 
        public static sbyte GetSbyte(this IDataRecord dr, int i)
        {
            return Convert.ToSByte(dr.GetValue(i), CultureInfo.InvariantCulture);
        }   
        public static uint GetUInt32(this IDataRecord dr, int i)
        {
            return Convert.ToUInt32(dr.GetValue(i), CultureInfo.InvariantCulture);
        } 
        public static ulong GetUInt64(this IDataRecord dr,  int i)
        {
            return Convert.ToUInt64(dr.GetValue(i), CultureInfo.InvariantCulture);
        } 
        public static ushort GetUInt16(this IDataRecord dr, int i)
        {
            return Convert.ToUInt16(dr.GetValue(i), CultureInfo.InvariantCulture);
        } 
         
        public static DateTimeOffset GetDateTimeOffset(this IDataRecord dr, int i)
        {
            object value = dr.GetValue(i);
            if (value is DateTimeOffset)
                return (DateTimeOffset)value;
            if (value is DateTime)
                return new DateTimeOffset((DateTime)value);
            return new DateTimeOffset(Convert.ToDateTime(value, CultureInfo.InvariantCulture));
        }
        public static DateTimeOffset GetDateTimeOffsetDateTime(this IDataRecord dr, int i)
        {
            return new DateTimeOffset(dr.GetDateTime(i));
        }

        public static Single GetSingleInt(this IDataRecord dr, int i)
        {
            return dr.GetInt32(i);
        }
        public static Single GetSingleFloat(this IDataRecord dr, int i)
        {
            return dr.GetFloat(i);
        }
        public static Single GetSingleLong(this IDataRecord dr, int i)
        {
            return dr.GetInt64(i);
        } 
        public static TimeSpan GetTimeSpanInt(this IDataRecord dr, int i)
        {
            return new TimeSpan(dr.GetInt32(i));
        }
        public static TimeSpan GetTimeSpanLong(this IDataRecord dr, int i)
        {
            return new TimeSpan(dr.GetInt64(i));
        } 
        public static string GetStringValue(this IDataRecord dr, int i)
        {
            object value = dr.GetValue(i);
            return value == null || value is DBNull ? null : value.ToString();
        }
        public static object GetValueConvert(this IDataRecord dr, int i, Type TargetType)
        {
            return Convert.ChangeType(dr.GetValue(i), TargetType, CultureInfo.InvariantCulture);
        }
        public static short GetCheckedInt16(this IDataRecord dr, int i)
        {
            return checked((short)GetTruncatedDouble(dr.GetValue(i), short.MinValue, short.MaxValue));
        }
        public static int GetCheckedInt32(this IDataRecord dr, int i)
        {
            return checked((int)GetTruncatedDouble(dr.GetValue(i), int.MinValue, int.MaxValue));
        }
        public static long GetCheckedInt64(this IDataRecord dr, int i)
        {
            object value = dr.GetValue(i);
            if (value is long)
                return (long)value;
            if (value is int)
                return (int)value;
            if (value is short)
                return (short)value;
            if (value is decimal)
                return decimal.ToInt64((decimal)value);
            if (value is double || value is float)
            {
                double number = Convert.ToDouble(value, CultureInfo.InvariantCulture);
                if (double.IsNaN(number) || double.IsInfinity(number) || number < long.MinValue || number > long.MaxValue)
                    throw new OverflowException("Value cannot be converted to Int64.");
                return checked((long)number);
            }
            return Convert.ToInt64(value, CultureInfo.InvariantCulture);
        }
        private static double GetTruncatedDouble(object value, double min, double max)
        {
            double number;
            if (value is double)
                number = (double)value;
            else if (value is float)
                number = (float)value;
            else if (value is decimal)
                number = (double)(decimal)value;
            else
                number = Convert.ToDouble(value, CultureInfo.InvariantCulture);
            if (double.IsNaN(number) || double.IsInfinity(number) || number < min || number > max)
                throw new OverflowException("Value cannot be converted to an integral type.");
            return Math.Truncate(number);
        }
    }
}
