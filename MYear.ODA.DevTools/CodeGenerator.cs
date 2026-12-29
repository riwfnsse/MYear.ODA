using MYear.ODA;
using MySqlX.XDevAPI;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Text.RegularExpressions;

namespace MYear.ODA.DevTools
{
    public class CodeGenerator
    {
        private static readonly Regex CSharpIdentifierPattern = new Regex(@"^[\p{L}_][\p{L}\p{Nd}_]*$", RegexOptions.CultureInvariant);
        private static readonly Regex CSharpTypePattern = new Regex(@"^(?:System\.)?(?:DateTime|String|Decimal|Object|Single|Guid|Boolean|Byte|SByte|Int16|Int32|Int64|UInt16|UInt32|UInt64|Double|Char|int|long|short|byte|sbyte|uint|ulong|ushort|float|double|decimal|bool|string|object|char|DateTimeOffset|TimeSpan|byte\[\]|char\[\])(\?)?$", RegexOptions.CultureInvariant);
        private static readonly HashSet<string> CSharpKeywords = new HashSet<string>(StringComparer.Ordinal)
        {
            "abstract","as","base","bool","break","byte","case","catch","char","checked","class","const","continue","decimal","default","delegate","do","double","else","enum","event","explicit","extern","false","finally","fixed","float","for","foreach","goto","if","implicit","in","int","interface","internal","is","lock","long","namespace","new","null","object","operator","out","override","params","private","protected","public","readonly","ref","return","sbyte","sealed","short","sizeof","stackalloc","static","string","struct","switch","this","throw","true","try","typeof","uint","ulong","unchecked","unsafe","ushort","using","virtual","void","volatile","while"
        };

        private static string CSharpString(string value)
        {
            StringBuilder result = new StringBuilder("\"");
            foreach (char c in value ?? string.Empty)
            {
                switch (c)
                {
                    case '\\': result.Append("\\\\"); break;
                    case '"': result.Append("\\\""); break;
                    case '\r': result.Append("\\r"); break;
                    case '\n': result.Append("\\n"); break;
                    case '\t': result.Append("\\t"); break;
                    case '\0': result.Append("\\0"); break;
                    default:
                        if (char.IsControl(c))
                            result.Append("\\u").Append(((int)c).ToString("x4"));
                        else
                            result.Append(c);
                        break;
                }
            }
            return result.Append('"').ToString();
        }

        private static string CSharpIdentifier(string value)
        {
            if (string.IsNullOrEmpty(value) || !CSharpIdentifierPattern.IsMatch(value))
                throw new ODAException(70001, "Database name cannot be emitted as a C# identifier: " + value);
            return CSharpKeywords.Contains(value) ? "@" + value : value;
        }

        private static DataRow[] FindRows(DataTable table, string tableName)
        {
            List<DataRow> rows = new List<DataRow>();
            foreach (DataRow row in table.Rows)
            {
                if (string.Equals(Convert.ToString(row["TABLE_NAME"]), tableName, StringComparison.Ordinal))
                    rows.Add(row);
            }
            return rows.ToArray();
        }

        private IDBSchemaInfo _IDBSchema;
        public CodeGenerator(IDBSchemaInfo Schema)
        {
            _IDBSchema = Schema;
        }

        public string Pascal(string InputString)
        {
            string result = InputString;
            if (result.IndexOf('_') > 0)
            {
                char[] arr = result.ToCharArray();
                if (char.IsLower(arr[0]))
                    arr[0] = char.ToUpper(arr[0]);
                for (int i = 1; i < arr.Length; i++)
                {
                    if (arr[i] == '_' && i + 1 < arr.Length)
                    {
                        i++;
                        if (char.IsLower(arr[i]))
                            arr[i] = char.ToUpper(arr[i]);

                    }
                    else
                    {
                        if (char.IsUpper(arr[i]))
                            arr[i] = char.ToLower(arr[i]);
                    }
                }
                result = new string(arr).Replace("_", "");
            }
            else
            {
                char[] arr = result.ToCharArray();
                bool hasLower = false;
                bool hasUpper = false;
                for (int i = 0; i < arr.Length; i++)
                {
                    if (char.IsLower(arr[i]))
                    {
                        hasLower = true;
                        break;
                    }
                }
                for (int i = 0; i < arr.Length; i++)
                {
                    if (char.IsUpper(arr[i]))
                    {
                        hasUpper = true;
                        break;
                    }
                }
                if (!hasLower)
                {
                    for (int i = 1; i < arr.Length; i++)
                    {
                        arr[i] = char.ToLower(arr[i]);
                    }
                    result = new string(arr);
                }
                if (!hasUpper)
                {
                    arr[0] = char.ToUpper(arr[0]);
                    result = new string(arr);
                }
            }
            return result;
        }

        public string CsharpTypeDefaultValue(string CsharpType)
        {
            string rtl = "";
            switch (CsharpType)
            {
                case "byte[]":
                    rtl = "new byte[]{}";
                    break;
                case "int":
                case "decimal":
                    rtl = "-1";
                    break;
                case "System.DateTime":
                case "DateTime":
                    rtl = "Convert.ToDateTime(\"1900-01-01\")";
                    break;
                case "string":
                    rtl = "\"\"";
                    break;
            }
            return rtl;
        }

        public string[] Generate_Code(bool IsPascal, params string[] TablesAndViews)
        {
            
            System.Text.StringBuilder strbldr = new System.Text.StringBuilder();
            System.Text.StringBuilder ModelCode = new System.Text.StringBuilder();

            strbldr.AppendLine("using System;");
            strbldr.AppendLine("using System.Data;");
            strbldr.AppendLine("using System.Collections.Generic;");
            strbldr.AppendLine("using System.Reflection;");
            strbldr.AppendLine("using MYear.ODA;");
            strbldr.AppendLine("using MYear.ODA.Model;");
            strbldr.AppendLine();
            strbldr.AppendLine("namespace MYear.ODA.Cmd");
            strbldr.AppendLine("{");

            ModelCode.AppendLine("using System;");
            ModelCode.AppendLine();
            ModelCode.AppendLine("namespace MYear.ODA.Model");
            ModelCode.AppendLine("{");

            DataTable pdt_tables = _IDBSchema.GetTableColumns();
            DataTable pdt_views = _IDBSchema.GetViewColumns();

            for (int i = 0; i < TablesAndViews.Length; i++)
            {
                string TablePascalName = TablesAndViews[i];
                string ModelClassName = CSharpIdentifier(TablePascalName);
                System.Text.StringBuilder strCmd = new System.Text.StringBuilder();
                System.Text.StringBuilder strModel = new System.Text.StringBuilder();
                System.Text.StringBuilder GetColumnList = new StringBuilder();
                GetColumnList.AppendLine("\t\t public override List<ODAColumns> GetColumnList() ");
                GetColumnList.AppendLine("\t\t { ");
                GetColumnList.Append("\t\t\t return new List<ODAColumns>() { ");

                DataRow[] drs = FindRows(pdt_tables, TablesAndViews[i]);
                if (drs.Length < 1)
                {
                    drs = FindRows(pdt_views, TablesAndViews[i]);
                    strCmd.AppendLine("\t\t public override bool Insert(params IODAColumns[] Cols) { throw new ODAException(\"Not suport Insert CmdName \" + CmdName);}");
                    strCmd.AppendLine("\t\t public override bool Update(params IODAColumns[] Cols) {  throw new ODAException(\"Not Suport Update CmdName \" + CmdName);}");
                    strCmd.AppendLine("\t\t public override bool Delete() {  throw new ODAException(\"Not Suport Delete CmdName \" + CmdName);}");
                }

                for (int j = 0; j < drs.Length; j++)
                {
                    int Scale = 0;
                    int.TryParse(drs[j]["SCALE"].ToString().Trim(), out Scale);
                    int length = 2000;
                    int.TryParse(drs[j]["LENGTH"].ToString().Trim(), out length);
                    string ColumnName = drs[j]["COLUMN_NAME"].ToString().Trim();
                    string ColumnPropertyName = CSharpIdentifier(ColumnName);

                    string ColumnPascalName = CSharpIdentifier(IsPascal ? this.Pascal(ColumnName) : ColumnName);

                    DBColumnInfo CsharpColumnInfo = new DBColumnInfo()
                    {
                        ColumnName = ColumnName,
                        ColumnType = drs[j]["DATATYPE"].ToString().Trim(),
                        Length = length,
                        Scale = Scale,
                        NotNull = drs[j]["NOT_NULL"].ToString().Trim().ToUpper() == "Y",
                    };
                    DBColumnInfo ODAColInfo = new DBColumnInfo()
                    {
                        ColumnName = ColumnName,
                        ColumnType = drs[j]["DATATYPE"].ToString().Trim(),
                        Length = length,
                        Scale = Scale,
                        NotNull = drs[j]["NOT_NULL"].ToString().Trim().ToUpper() == "Y",
                    };


                    CurrentDatabase.GetTargetsType(_IDBSchema.DBMS, "CSHARP", ref CsharpColumnInfo);
                    CurrentDatabase.GetTargetsType(_IDBSchema.DBMS, "ODA", ref ODAColInfo);
                    if (!CSharpTypePattern.IsMatch(CsharpColumnInfo.ColumnType))
                        throw new ODAException(70002, "Unsupported C# type mapping for " + TablesAndViews[i] + "." + ColumnName + ": " + CsharpColumnInfo.ColumnType);
                    ODAdbType parsedType;
                    if (!Enum.TryParse<ODAdbType>(ODAColInfo.ColumnType, true, out parsedType))
                        throw new ODAException(70003, "Unsupported ODA type mapping for " + TablesAndViews[i] + "." + ColumnName + ": " + ODAColInfo.ColumnType);
                    strModel.AppendLine("\t\t public " + CsharpColumnInfo.ColumnType + " " + ColumnPropertyName + " {get; set;}");
                    strCmd.AppendLine("\t\t public ODAColumns " + ColumnPascalName + "{ get { return new ODAColumns(this, " + CSharpString(ColumnName) + ", ODAdbType." + parsedType + ", " + ODAColInfo.Length + "," + (drs[j]["NOT_NULL"].ToString().Trim() == "Y" ? "true" : "false") + " ); } }");
                    GetColumnList.Append(ColumnPascalName + ",");
                }

                strCmd.AppendLine("\t\t protected override string CmdName { get { return " + CSharpString(TablesAndViews[i]) + "; }}");
                strCmd.AppendLine(GetColumnList.Remove(GetColumnList.Length - 1, 1).ToString() + "};");
                strCmd.AppendLine("\t\t }");

                ModelCode.AppendLine("\tpublic partial class " + ModelClassName);
                ModelCode.AppendLine("\t{");
                ModelCode.Append(strModel);
                ModelCode.AppendLine("\t}");

                ////Cmd的代碼
                strbldr.Append("\tinternal partial class ");


                strbldr.Append(CSharpIdentifier(Pascal(TablePascalName)));

                strbldr.AppendLine(":ORMCmd<" + ModelClassName + ">");
                strbldr.AppendLine("\t{");
                strbldr.Append(strCmd);
                strbldr.AppendLine("\t}");
            }

            strbldr.AppendLine("}");
            ModelCode.AppendLine("}");
            return new string[] { strbldr.ToString(), ModelCode.ToString() };
        }

        public string GenerateContext(bool IsPascal, params string[] TablesAndViews)
        {
            System.Text.StringBuilder ctxStr = new System.Text.StringBuilder();

            ctxStr.AppendLine("using MYear.ODA;");
            ctxStr.AppendLine("using MYear.ODA.Cmd;");
            ctxStr.AppendLine();
            ctxStr.AppendLine("namespace MYear.ODA");
            ctxStr.AppendLine("{");


            ctxStr.AppendLine("\tinternal class Context : ODAContext");
            ctxStr.AppendLine("\t{");
            ctxStr.AppendLine("\t\tstatic Context()");
            ctxStr.AppendLine("\t\t{");
            ctxStr.AppendLine("\t\t\t // ODAContext执行每一条SQL语句后触发，可以做审计日志。");
            ctxStr.AppendLine("\t\t\t // ODAContext.OnSQLExecuted += (s, r) => {};");
            ctxStr.AppendLine("\t\t}");
            ctxStr.AppendLine("\t\tpublic Context()");
            ctxStr.AppendLine("\t\t{");
            ctxStr.AppendLine("\t\t\t // 给ODAContext访问数据库安装主适配器。");
            ctxStr.AppendLine("\t\t\t // The secret is supplied at runtime and is never embedded in generated source.");
            ctxStr.AppendLine("\t\t\t string connectionString = System.Environment.GetEnvironmentVariable(\"MYEAR_ODA_CONNECTION\");");
            ctxStr.AppendLine("\t\t\t if (string.IsNullOrWhiteSpace(connectionString))");
            ctxStr.AppendLine("\t\t\t     throw new System.InvalidOperationException(\"Set MYEAR_ODA_CONNECTION to the database connection string.\");");
            ctxStr.AppendLine("\t\t\t this.DBAccess = new " + _IDBSchema.GetType().FullName + "(connectionString);");

            ctxStr.AppendLine("\t\t\t // ODACmd 生成DML事件，在事件中可以修改生产DML的参数,如：补充字段值，纵向分表，修改语句等。（SQLCmd的DML有用户编写，不会触事件）");
            ctxStr.AppendLine("\t\t\t //this.OnGenerateSql += (s, r) => { };");

            ctxStr.AppendLine("\t\t\t //ODAContext 下发DML事件，在事件中可以修改DML的执行等方式，如：读写分离");
            ctxStr.AppendLine("\t\t\t //this.OnIssueSql += (s, r) => { };");
            ctxStr.AppendLine("\t\t}");
            ctxStr.AppendLine("\t}");


            ctxStr.AppendLine("\tinternal static class BizContext");
            ctxStr.AppendLine("\t{");
            ctxStr.AppendLine("\t\tinternal static ODAContext GetContext()");
            ctxStr.AppendLine("\t\t{");
            ctxStr.AppendLine("\t\t\t return  new Context();");
            ctxStr.AppendLine("\t\t}");


            for (int i = 0; i < TablesAndViews.Length; i++)
            {
                string cmd = CSharpIdentifier(Pascal(TablesAndViews[i]));
                ctxStr.AppendLine("\t\tinternal static " + cmd + " " + CSharpIdentifier(TablesAndViews[i]) + "(this ODAContext Ctx)");
                ctxStr.AppendLine("\t\t{");
                ctxStr.AppendLine("\t\t\treturn Ctx.GetCmd<" + cmd + ">();");
                ctxStr.AppendLine("\t\t}");



                //ctxStr.AppendLine("\t\tinternal static JoinCmd<" + cmd + "> " + TablesAndViews[i].Trim() + "_(this ODAContext Ctx)");
                //ctxStr.AppendLine("\t\t{");
                //ctxStr.AppendLine("\t\t\treturn Ctx.GetJoinCmd<" + cmd + ">();");
                //ctxStr.AppendLine("\t\t}");


            }
            ctxStr.AppendLine("\t}");
            ctxStr.AppendLine("}");
            return ctxStr.ToString();
        } 
    }
}
