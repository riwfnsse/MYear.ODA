using MYear.ODA;
using MYear.ODA.Cmd;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MYear.Demo
{
    public partial class Demo : Form
    {
        List<DemoMethodInfo> _DemoMethods = null;

        StringBuilder _ExeSql = new StringBuilder();

        public Demo()
        {
            InitializeComponent();
            InitFuncType();
            _DemoMethods = GetDemoMethods();
            InitMYearODA();

            ODAContext.OnSQLExecuted += (src, args) => {

                string Sql = args.SQL; 
                if (args.SqlParams != null)
                {
                    foreach (object op in args.SqlParams)
                    {
                        IDataParameter p = op as IDataParameter;
                        if (p != null && p.Value != null)
                        {
                            string ParamsValue = p.Value.ToString();
                            string ParamsName = p.ParameterName;
                            switch (p.DbType)
                            {
                                case DbType.Byte:
                                case DbType.Currency:
                                case DbType.Decimal:
                                case DbType.Double:
                                case DbType.Int16:
                                case DbType.Int32:
                                case DbType.Int64:
                                case DbType.UInt16:
                                case DbType.UInt32:
                                case DbType.UInt64:
                                case DbType.VarNumeric:
                                case DbType.SByte:
                                case DbType.Single:
                                    break;
                                case DbType.Time:
                                case DbType.DateTime2:
                                case DbType.DateTimeOffset:
                                case DbType.Date:
                                case DbType.DateTime:
                                case DbType.String:
                                case DbType.AnsiStringFixedLength:
                                case DbType.StringFixedLength:
                                case DbType.AnsiString:
                                case DbType.Xml:
                                case DbType.Guid:
                                case DbType.Binary:
                                case DbType.Boolean:
                                case DbType.Object:
                                    ParamsValue = "'" + ParamsValue + "'";
                                    break;
                            }
                            System.Text.RegularExpressions.Regex rgx = new System.Text.RegularExpressions.Regex("(" + ParamsName + "\\b|\\t)");
                            Sql = rgx.Replace(Sql, ParamsValue);
                        }
                    }
                }
                _ExeSql.AppendLine(Sql);
                _ExeSql.AppendLine("");
            }; 
        }

        private void InitMYearODA()
        {
            SessionStart ss = new SessionStart();
            ss.ShowDialog(); 
        }
        private void InitFuncType()
        {
            string[] fts = Enum.GetNames(typeof(FuncType));
            foreach (var ft in fts)
            {
                CheckBox cbx = new CheckBox();
                cbx.Text = ft;
                cbx.CheckedChanged += Cbx_CheckedChanged;
                plFuncType.Controls.Add(cbx);
            }
        }
        private void Cbx_CheckedChanged(object sender, EventArgs e)
        {
            List<string> funcTypes = new List<string>();
            foreach (Control ctl in plFuncType.Controls)
            {
                if (ctl is CheckBox)
                {
                    if (((CheckBox)ctl).Checked)
                        funcTypes.Add(((CheckBox)ctl).Text);
                }
            }

            ShowDemoFunc(funcTypes);
        }

        private List<DemoMethodInfo> GetDemoMethods()
        {
            Type[] types = this.GetType().Assembly.GetTypes();
            List<DemoMethodInfo> DemoMethods = new List<DemoMethodInfo>();
            foreach (var tp in types)
            {
                MethodInfo[] mds = tp.GetMethods();
                foreach (var md in mds)
                {
                    if (md.IsDefined(typeof(DemoAttribute),false))
                    {
                         var att = md.GetCustomAttributes(typeof(DemoAttribute), false);
                        if (att != null && att.Count() > 0)
                        {
                            DemoAttribute dmAttr = (DemoAttribute)att[0];
                            DemoMethodInfo mi = new DemoMethodInfo()
                            {
                                MethodName = dmAttr.MethodName,
                                DemoFunc = dmAttr.Demo,
                                MethodDescript = dmAttr.MethodDescript,
                                DemoMethod = md
                            };
                            DemoMethods.Add(mi);
                        }
                    }
                }
            }
            return DemoMethods;
        }

        private void ShowDemoFunc(List<string> funcTypes)
        {
            var mthds = (from mthd in _DemoMethods
                         where funcTypes.Contains(mthd.DemoFunc.ToString())
                         select mthd).ToArray();

            fplDemoFunc.Controls.Clear();
            foreach (var md in mthds)
            {
                Button btn = new Button();
                btn.Text = md.MethodName;
                btn.Click += Btn_Click;
                btn.Tag = md;
                btn.Size = new Size(120, 23);
                ToolTip ti = new ToolTip();
                ti.AutoPopDelay = 5000;
                ti.InitialDelay = 1000;
                ti.ReshowDelay = 500;
                ti.ShowAlways = true;
                
                ti.SetToolTip(btn, md.MethodDescript);
                fplDemoFunc.Controls.Add(btn);
            }
        }

        private void Btn_Click(object sender, EventArgs e)
        {
            try
            {
                _ExeSql.Clear();
                rtbxSql.Clear();
                var md = (DemoMethodInfo)((Button)sender).Tag;
                object rlt = md?.DemoMethod?.Invoke(null, null);

                dgvData.DataSource = null;
                if (rlt != null)
                {
                    if (rlt is DataTable || rlt is Array || rlt.GetType().IsGenericType)
                    {
                        dgvData.DataSource = rlt;
                    }
                    else
                    {
                        rtbxSql.AppendText(rlt.ToString());
                        rtbxSql.AppendText(new StringBuilder().AppendLine("").ToString());
                    }
                }

                rtbxSql.AppendText(_ExeSql.ToString());

            }
            catch (Exception ex)
            {
                rtbxSql.AppendText(_ExeSql.ToString());
                rtbxSql.AppendText("\n\r");
                rtbxSql.AppendText(GetInnerException(ex).Message);
            }
        }

        private Exception GetInnerException(Exception ex)
        {
            if (ex.InnerException == null)
                return ex;
            return GetInnerException(ex.InnerException);
        } 
    }
}
