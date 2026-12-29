using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace MYear.ODA
{
    /// <summary>
    /// 应用数据库函数字段
    /// </summary>
    public class ODAFunction : ODAColumns, IODAFunction
    {
        private enum Func
        {
            Normal = 1, 
            Case = 2,
            CaseWhen= 3,
            Exists = 4,
            Express = 5,
        }
        private string _FuncName = "";
        private List<ODAColumns> _FunColumnList = new List<ODAColumns>();
        private List<object> _FunArgs = new List<object>();
        private ODACmd _FuncCmd = null;

        /// <summary>
        /// 0 非case语句;1 case column when 语句; 2 case when 语句
        /// </summary>
        private Func _FuncType = Func.Normal;
        private ODAColumns _CaseCol;
        private Dictionary<object, object> _CaseThen;
        private Dictionary<ODAColumns, object> _WhenThen;
        private object _CaseElseVal;
        private ODAParameter[] _ExpressPrms = new ODAParameter[0];

        /// <summary>
        /// 数据库函数
        /// </summary>
        /// <param name="Cmd"></param>
        internal ODAFunction(IODACmd Cmd)
            : base(Cmd, "User_Function", ODAdbType.OVarchar, 4000)
        {
        }

        #region Oda Function
        /// <summary>
        /// 自定义表达式
        /// </summary>
        /// <param name="Express">函数的名字</param>
        /// <param name="Expression">函数的参数</param>
        /// <returns></returns>
        public ODAColumns Express(string Expression,params ODAParameter[] ODAParameters)
        {
            _FuncType = Func.Express;
            _FuncName = Expression;
            _ExpressPrms = ODAParameters;
            return this;
        }
        /// <summary>
        /// 使用常量创建一个虚拟字段
        /// </summary>
        /// <param name="Val"></param>
        /// <returns></returns>
        public ODAColumns VisualColumn(string Val)
        {
            var prm = _Cmd.GetAlias();
            ODAParameter funcPrm = new ODAParameter()
            {
                ColumnName = prm,
                DBDataType = ODAdbType.OVarchar,
                Direction = System.Data.ParameterDirection.Input,
                ParamsName = ODAParameter.ODAParamsMark + prm,
                ParamsValue = Val == null ? (object)System.DBNull.Value : Val,
                Size = 4000
            };
            return Express(funcPrm.ParamsName, funcPrm);
        }
        public ODAColumns VisualColumn(decimal Val)
        {
            var prm = _Cmd.GetAlias();
            ODAParameter funcPrm = new ODAParameter()
            {
                ColumnName = prm,
                DBDataType = ODAdbType.ODecimal,
                Direction = System.Data.ParameterDirection.Input,
                ParamsName = ODAParameter.ODAParamsMark + prm,
                ParamsValue = Val,
                Size = 38
            };
            return Express(funcPrm.ParamsName, funcPrm);
        }
        public ODAColumns VisualColumn(DateTime Val)
        {
            var prm = _Cmd.GetAlias();
            ODAParameter FuncPrm = new ODAParameter()
            {
                ColumnName = prm,
                DBDataType = ODAdbType.ODatetime,
                Direction = System.Data.ParameterDirection.Input,
                ParamsName = ODAParameter.ODAParamsMark + prm,
                ParamsValue = Val,
                Size = 22
            };
            return Express(FuncPrm.ParamsName, FuncPrm);
        }
        /// <summary>
        /// 自定义函数
        /// </summary>
        /// <param name="Function">函数的名字</param>
        /// <param name="ParamsList">函数的参数</param>
        /// <returns></returns>
        public ODAColumns CreateFunc(string Function, params object[] ParamsList)
        {
            _FuncType = Func.Normal;
            _FunArgs.AddRange(ParamsList);
            _FuncName =  Function; 
            return this;
        }
        /// <summary>
        /// COUNT(*)函数
        /// </summary>
        public override ODAColumns Count
        {
            get
            {
                _FuncType = Func.Express;
                _FuncName = "COUNT(*)"; 
                return this;
            }
        }
        /// <summary>
        /// “存在”子查询函数
        /// </summary>
        /// <param name="Cmd"></param>
        /// <param name="Cols"></param>
        /// <returns></returns>
        public ODAColumns Exists(ODACmd Cmd, params ODAColumns[] Cols)
        { 
            _FuncCmd = Cmd;
            _FuncName = " EXISTS ";
            _FunColumnList.AddRange(Cols);
            _FuncType = Func.Exists;
            return this;
        }
        /// <summary>
        /// “不存在”子查询函数
        /// </summary>
        /// <param name="Cmd"></param>
        /// <param name="Cols"></param>
        /// <returns></returns>
        public ODAColumns NotExists(ODACmd Cmd, params ODAColumns[] Cols)
        { 
            _FuncCmd = Cmd;
            _FunColumnList.AddRange(Cols);
            _FuncName = " NOT EXISTS ";
            _FuncType = Func.Exists;
            return this;
        }
        /// <summary>
        /// 查询语句 case 函数, case col  when '1' then 'Profit' when -1 then 'loss' else '' end 
        /// </summary>
        /// <param name="CaseColumn">用作比对的字段</param>
        /// <param name="WhenThen">当case字段为key值时，则使用value值</param>
        /// <param name="ElseVal">所有WhenThen的key值都不满足时，使用ElseVal值</param>
        /// <returns></returns>
        public ODAColumns Case(ODAColumns CaseColumn, Dictionary<object, object> WhenThen, object ElseVal)
        {
            if (WhenThen == null)
                throw new ODAException(40001, "Param WhenThen can not be NULL");
            _CaseCol = CaseColumn;
            _CaseThen = WhenThen;
            _CaseElseVal = ElseVal;
            _FuncType = Func.Case;
            _FuncName = ""; 
            return this;
        }
        /// <summary>
        /// 查询语句 case 函数, case col  when '1' then 'Profit' when -1 then 'loss' else '' end 
        /// </summary>
        /// <param name="CaseColumn"></param>
        /// <param name="DefVal">Else的值</param>
        /// <param name="WhenThen">when条件和then值</param>
        /// <returns></returns>
        public ODAColumns Case(ODAColumns CaseColumn, object DefVal, params object[] WhenThen)
        {
            if (WhenThen == null || WhenThen.Length % 2 != 0)
                throw new ODAException(40008, "Case Method ,params [KeyValue] duable case ");
            Dictionary<object, object> TrueVale = new Dictionary<object, object>();
            for (int i = 0; i < WhenThen.Length; i += 2)
                TrueVale.Add(WhenThen[i], WhenThen[i + 1]);
            return this.Case(CaseColumn, TrueVale, DefVal);
        }

        /// <summary>
        /// 查询语句 CaseWhen 函数， case when col > 0 then 'Profit' when col < 0 then 'loss' else '' end 
        /// </summary>
        /// <param name="WhenThen">当key 条件成立时，则使用 value 值</param>
        /// <param name="ElseVal">当所有 WhenThen 的 key 条件不成立时，则使用ElseVal值</param>
        /// <returns></returns>
        public ODAColumns CaseWhen(Dictionary<ODAColumns, object> WhenThen, object ElseVal)
        {
            if (WhenThen == null)
                throw new ODAException(40002, "Param WhenThen can not be NULL");
            _WhenThen = WhenThen;
            _CaseElseVal = ElseVal;
            _FuncType = Func.CaseWhen;
            _FuncName = "";
            return this;
        }
        /// <summary>
        ///  对应SQL语句: case when col > 0 then 'Profit' when col < 0 then 'loss' else '' end 
        /// </summary>
        /// <param name="DefVal">Else的值</param>
        /// <param name="WhenThen">when条件和then值，第0和偶数位置的参数值应为条件，例：col > 0,奇数位置的值</param>
        /// <returns></returns>
        public ODAColumns CaseWhen(object DefVal, params object[] WhenThen )
        {
            if (WhenThen == null || WhenThen.Length % 2 != 0)
                throw new ODAException(40010, "CaseWhen Method ,params [WhenThen] duable case ");
            Dictionary<ODAColumns, object> TrueVale = new Dictionary<ODAColumns, object>();
            for (int i = 0; i < WhenThen.Length; i += 2)
            {
                if (WhenThen[i] is ODAColumns)
                {
                    TrueVale.Add((ODAColumns)WhenThen[i], WhenThen[i + 1]);
                }
                else
                {
                    throw new ODAException(40009, "CaseWhen Method ,params WhenThen " + i + "should be ODAColumns type");
                }
            }
            return this.CaseWhen(TrueVale, DefVal);
        }

        /// <summary>
        /// 空值的翻译，内部全使用case when COLUMN IS NULL THEN DefVal ELSE COLUMN END  实现。
        /// </summary>
        /// <param name="Col">字段</param>
        /// <param name="DefVal">Col</param>
        /// <returns></returns>
        public ODAColumns NullDefault(ODAColumns Col, object DefVal)
        {
            Dictionary<ODAColumns, object> WhenThen = new Dictionary<ODAColumns, object>();
            WhenThen.Add(Col.IsNull, DefVal);
            return this.CaseWhen(WhenThen, Col);
        }
        /// <summary>
        /// 类似Oracle Decode函数,内部使用case column when 实现
        /// </summary>
        /// <param name="Col">字段</param>
        /// <param name="DefVal">没有匹配到的默认值</param>
        /// <param name="KeyValue">匹配与值</param>
        /// <returns></returns>
        public ODAColumns Decode(ODAColumns Col, object DefVal, params object[] KeyValue)
        {
            if (KeyValue == null || KeyValue.Length % 2 != 0)
                throw new ODAException(40003, "Decode Method ,params [KeyValue] duable case ");
            Dictionary<object, object> TrueVale = new Dictionary<object, object>();
            for (int i = 0; i < KeyValue.Length; i += 2)
                TrueVale.Add(KeyValue[i], KeyValue[i + 1]);
            return this.Case(Col, TrueVale, DefVal);
        } 
        #endregion

        #region Function 语句生成
        private static ODAdbType GetParameterType(object value)
        {
            if (value == null || value is DBNull)
                return ODAdbType.OVarchar;
            if (value is DateTime || value is DateTimeOffset)
                return ODAdbType.ODatetime;
            if (value is byte[])
                return ODAdbType.OBinary;
            if (value is bool)
                return ODAdbType.OInt;
            if (value is byte || value is sbyte || value is short || value is ushort
                || value is int || value is uint || value is long || value is ulong
                || value is float || value is double || value is decimal)
                return ODAdbType.ODecimal;
            return ODAdbType.OVarchar;
        }
        /// <summary>
        /// 数据库函数
        /// </summary> 
        public override string ODAColumnName
        {
            get { return _FuncName; }
        }
 
        private ODAScript GetNormalFunctionSql()
        {
            ODAScript sql = new ODAScript();
            sql.SqlScript.Append(_FuncName);
            sql.SqlScript.Append("(");
            for (int k = 0; k < _FunArgs.Count; k++)
            {
                if (_FunArgs[k] is ODAColumns)
                {
                    string colSql;
                    ODAParameter[] prmSub = ((IODAColumns)_FunArgs[k]).GetSelectColumn(out colSql);
                    sql.SqlScript.Append(colSql).Append(",");
                    if (prmSub != null && prmSub.Length > 0)
                        sql.ParamList.AddRange(prmSub);
                }
                else
                {
                    ODAParameter paramSub = new ODAParameter();
                    paramSub.ColumnName = "@FunctionParameter";
                    paramSub.ParamsName = ODAParameter.ODAParamsMark + _Cmd.GetAlias();
                    paramSub.ParamsValue = _FunArgs[k];
                    paramSub.Direction = System.Data.ParameterDirection.Input;
                    paramSub.Size = 2000;
                    paramSub.DBDataType = GetParameterType(_FunArgs[k]);
                    sql.SqlScript.Append(paramSub.ParamsName).Append(",");
                    sql.ParamList.Add(paramSub);
                }
            }
            if (_FunArgs.Count > 0)
                sql.SqlScript.Remove(sql.SqlScript.Length - 1, 1);
            sql.SqlScript.Append(")");
            return sql; 
        }

        private ODAScript GetCaseSql()
        {
            ODAScript sql = new ODAScript(); 
            sql.SqlScript.Append("( CASE ").Append(((IODAColumns)_CaseCol).ODAColumnName);
            foreach (KeyValuePair<object, object> wt in _CaseThen)
            {
                if (wt.Key is ODAColumns)
                {
                    sql.SqlScript.Append(" WHEN ").Append(((IODAColumns)wt.Key).GetColumnName());
                }
                else if (wt.Key is System.DBNull)
                {
                    sql.SqlScript.Append(" WHEN NULL ");
                }
                else
                {
                    ODAParameter paramSub = new ODAParameter();
                    paramSub.ColumnName = ((IODAColumns)_CaseCol).ODAColumnName;
                    paramSub.ParamsName = ODAParameter.ODAParamsMark + _Cmd.GetAlias();
                    paramSub.ParamsValue = wt.Key;
                    paramSub.Direction = System.Data.ParameterDirection.Input;
                    paramSub.Size = 2000;
                    paramSub.DBDataType = GetParameterType(wt.Key);

                    sql.SqlScript.Append(" WHEN ").Append(paramSub.ParamsName);
                    sql.ParamList.Add(paramSub);
                }

                if (wt.Value is ODAColumns)
                {
                    sql.SqlScript.Append(" THEN ").Append(((IODAColumns)wt.Value).ODAColumnName);
                }
                else if (wt.Value is System.DBNull)
                {
                    sql.SqlScript.Append(" THEN NULL ");
                }
                else
                {
                    ODAParameter paramSub = new ODAParameter();
                    paramSub.ColumnName = ((IODAColumns)_CaseCol).ODAColumnName;
                    paramSub.ParamsName = ODAParameter.ODAParamsMark + _Cmd.GetAlias(); ;
                    paramSub.ParamsValue = wt.Value;
                    paramSub.Direction = System.Data.ParameterDirection.Input;
                    paramSub.Size = 2000;
                    paramSub.DBDataType = GetParameterType(wt.Value);
                    sql.SqlScript.Append(" THEN ").Append(paramSub.ParamsName);
                    sql.ParamList.Add(paramSub);
                }
            }

            if (_CaseElseVal is ODAColumns)
            {
                sql.SqlScript.Append(" ELSE ").Append(((IODAColumns)_CaseElseVal).GetColumnName()).Append(" END )");
            }
            else if (_CaseElseVal is System.DBNull || _CaseElseVal == null)
            {
                sql.SqlScript.Append(" ELSE NULL END ) ");
            }
            else
            {
                ODAParameter paramSub = new ODAParameter();
                paramSub.ColumnName = ((IODAColumns)_CaseCol).ODAColumnName;
                paramSub.ParamsName = ODAParameter.ODAParamsMark + _Cmd.GetAlias();
                paramSub.ParamsValue = _CaseElseVal;
                paramSub.Direction = System.Data.ParameterDirection.Input;
                paramSub.Size = 2000;
                paramSub.DBDataType = GetParameterType(_CaseElseVal);
                sql.SqlScript.Append(" ELSE ").Append(paramSub.ParamsName).Append(" END ) ");
                sql.ParamList.Add(paramSub);
            }
            this._FuncName = "";
            return sql; 
        }

        private ODAScript GetCaseWhenSql()
        {
            ODAScript sql = new ODAScript(); 
            sql.SqlScript.Append("( CASE ");
            foreach (KeyValuePair<ODAColumns, object> wt in _WhenThen)
            {
                sql.SqlScript.Append(" WHEN ");
                var wSql = ((IODAColumns)wt.Key).GetWhereSubstring();
                sql.Merge(wSql);
                if (wt.Value is ODAColumns)
                {
                    sql.SqlScript.Append(" THEN ").Append(((IODAColumns)wt.Value).ODAColumnName);
                }
                else if (wt.Value is System.DBNull)
                {
                    sql.SqlScript.Append(" THEN NULL ");
                }
                else
                {
                    ODAParameter paramSub = new ODAParameter();
                    paramSub.ColumnName = ((IODAColumns)wt.Key).ODAColumnName;
                    paramSub.ParamsName = ODAParameter.ODAParamsMark + _Cmd.GetAlias();
                    paramSub.ParamsValue = wt.Value;
                    paramSub.Direction = System.Data.ParameterDirection.Input;
                    paramSub.Size = 2000;
                    paramSub.DBDataType = GetParameterType(wt.Value);
                    sql.SqlScript.Append(" THEN ").Append(paramSub.ParamsName);
                    sql.ParamList.Add(paramSub);
                }
            }

            if (_CaseElseVal is ODAColumns)
            {
                string slt;
                ODAParameter[] sltPrm = ((IODAColumns)_CaseElseVal).GetSelectColumn(out slt);
                if (sltPrm != null && sltPrm.Length > 0)
                    sql.ParamList.AddRange(sltPrm);
                sql.SqlScript.Append(" ELSE ").Append(slt).Append(" END )");
            }
            else if (_CaseElseVal is System.DBNull || _CaseElseVal == null)
            {
                sql.SqlScript.Append(" ELSE NULL END ) ");
            }
            else
            {
                ODAParameter paramSub = new ODAParameter();
                paramSub.ColumnName = "";
                paramSub.ParamsName = ODAParameter.ODAParamsMark + _Cmd.GetAlias();
                paramSub.ParamsValue = _CaseElseVal;
                paramSub.Direction = System.Data.ParameterDirection.Input;
                paramSub.Size = 2000;
                paramSub.DBDataType = GetParameterType(_CaseElseVal);
                sql.SqlScript.Append(" ELSE ").Append(paramSub.ParamsName).Append(" END ) ");
                sql.ParamList.Add(paramSub);
            }
            _FuncName = "";
            return sql; 
        }

        /// <summary>
        /// 获取在 select 语句中使用的函表达式及其参数
        /// </summary>
        /// <param name="SubSql">函数表达式</param>
        /// <returns>函表达式的参数</returns>
        protected override  ODAParameter[] GetSelectColumn(out string SubSql)
        {
            if (_FuncType == Func.Normal)
            {
                var func = this.GetNormalFunctionSql();
                SubSql = func.SqlScript.ToString();
                if (!string.IsNullOrEmpty(this.AliasName))
                    SubSql = SubSql + " AS " + this.AliasName;
                return func.ParamList.ToArray();
            }
            else if (_FuncType == Func.Express)
            {
                base.GetSelectColumn(out SubSql);
                return _ExpressPrms;
            }
            else if (_FuncType == Func.Case)
            {
                var func = this.GetCaseSql();
                SubSql = func.SqlScript.ToString();
                if (!string.IsNullOrEmpty(this.AliasName))
                    SubSql = SubSql + " AS " + this.AliasName;
                return func.ParamList.ToArray();
            }
            else if (_FuncType == Func.CaseWhen)
            {
                var func = this.GetCaseWhenSql();
                SubSql = func.SqlScript.ToString();
                if (!string.IsNullOrEmpty(this.AliasName))
                    SubSql = SubSql + " AS " + this.AliasName;
                return func.ParamList.ToArray();
            }
            else
            {
                throw new ODAException(40004, string.Format("{0} Function not for Select", _FuncName));
            }
        }
        /// <summary>
        /// 获取在 insert 语句中使用的函表达式及其参数
        /// </summary>
        /// <param name="SubSql">insert 的字段名字</param>
        /// <param name="SubSqlParams">函数表达式</param>
        /// <returns>函数表达式的参数</returns>
        protected override ODAParameter[] GetInsertSubstring(out string SubSql, out string SubSqlParams)
        {
            throw new ODAException(40005, string.Format("{0} Function not for Insert", _FuncName));
        }
        /// <summary>
        /// 获取在 update 语句中使用的函表达式及其参数
        /// </summary>
        /// <param name="SubSql">函数表达式</param>
        /// <returns>函数表达式的参数</returns>
        protected override ODAParameter[] GetUpdateSubstring(out string SubSql)
        {
            throw new ODAException(40006, string.Format("{0} Function not for Update", _FuncName));
        }
        /// <summary>
        ///  获取在 where 语句中使用的函表达式及其参数
        /// </summary>
        /// <param name="ConIndex">此参数无效</param>
        /// <param name="SubSql">函数表达式</param>
        /// <returns>函数表达式的参数</returns>
        protected override ODAScript GetWhereSubstring()
        {
            ODAScript sql = new ODAScript(); 
            if (_FuncType == Func.Exists)
            {
                var sSql = ((IODACmd)_FuncCmd).GetSelectSql(_FunColumnList.ToArray());
                sql.Merge(sSql);
                sql.SqlScript.Clear();
                sql.SqlScript.Append(_FuncName).Append(" ( ").Append(sSql.SqlScript.ToString()).Append(")");
                return sql;
            }
            else if (_FuncType == Func.Normal) ///形如：having UserFunc(@params1,@params2) > 0 
            {
                var wSql = base.GetWhereSubstring();
                var fSql = this.GetNormalFunctionSql();
                wSql.SqlScript.Replace(_FuncName, fSql.SqlScript.ToString()); 
                sql.Merge(fSql);
                sql.SqlScript.Clear(); 
                sql.SqlScript.Append(wSql.SqlScript.ToString());
                sql.ParamList.AddRange(wSql.ParamList);
                return sql;
            }
            else if (_FuncType == Func.Express)
            {
                var wSql = base.GetWhereSubstring(); ///形如：having count(*) > 0 
                wSql.ParamList.InsertRange(0, _ExpressPrms);
                return wSql;
            }
            else
            {
                throw new ODAException(40007, string.Format("{0} Function not for Select", _FuncName));
            }
        } 
        #endregion
    }
}
