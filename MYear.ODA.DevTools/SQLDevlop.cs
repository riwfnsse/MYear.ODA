using ICSharpCode.TextEditor.Document;
using MYear.ODA.DevTools.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace MYear.ODA.DevTools
{
    public partial class SQLDevlop : Form
    {
        public SQLDevlop()
        {
            InitializeComponent();
        }

        private void SQLDevlop_Load(object sender, EventArgs e)
        {
            string dirPath = Application.StartupPath + "\\Resources";
            FileSyntaxModeProvider filePvd = new FileSyntaxModeProvider(dirPath);
            HighlightingManager.Manager.AddSyntaxModeFileProvider(filePvd);
            this.rtbxSql.Encoding = Encoding.GetEncoding("UTF-8");
            this.rtbxSql.EnableFolding = true;
            this.rtbxSql.SetHighlighting("SQL"); 
            tvResource.Nodes.Clear();

            try
            {
                string[] tbNames = CurrentDatabase.DBSchema.GetUserTables();
                DataTable dt = CurrentDatabase.DBSchema.GetTableColumns();
                foreach (string t in tbNames)
                {
                    TreeNode tn = new TreeNode(t);
                    var drs = FindTableRows(dt, t);
                    foreach (DataRow dr in drs)
                    {
                        TreeNode tnChild = new TreeNode(dr["COLUMN_NAME"].ToString());
                        tn.Nodes.Add(tnChild);
                    }
                    tvResource.Nodes.Add(tn);
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show("Get Table Info Error : " + ex.Message);
            }

            if (this.MdiParent is MdiParentForm)
            {
                this.MdiParent.MdiChildActivate += MdiParent_MdiChildActivate;
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            this.MdiParent.MdiChildActivate -= MdiParent_MdiChildActivate;
            ((MdiParentForm)this.MdiParent).ExecuteSQL -= ExecuteSQL;
            ((MdiParentForm)this.MdiParent).DbRefresh -= DbRefresh;
            ((MdiParentForm)this.MdiParent).SqlFormat -= SqlFormat;
            base.OnFormClosed(e);
        } 

        private void MdiParent_MdiChildActivate(object sender, EventArgs e)
        {
            if (this.MdiParent.ActiveMdiChild == null || this.MdiParent.ActiveMdiChild != this)
            {
                ((MdiParentForm)this.MdiParent).ExecuteSQL -= ExecuteSQL;
                ((MdiParentForm)this.MdiParent).DbRefresh -= DbRefresh;
                ((MdiParentForm)this.MdiParent).SqlFormat -= SqlFormat;
            }
            else
            {
                ((MdiParentForm)this.MdiParent).ExecuteSQL += ExecuteSQL;
                ((MdiParentForm)this.MdiParent).DbRefresh += DbRefresh;
                ((MdiParentForm)this.MdiParent).SqlFormat += SqlFormat;
            }
        }

        private void ExecuteSQL(object sender, EventArgs e)
        {
            if (this.rtbxSql.ActiveTextAreaControl.SelectionManager.SelectedText.Trim() == "")
                this.ExcuteSql(this.rtbxSql.Text);
            else
                this.ExcuteSql(this.rtbxSql.ActiveTextAreaControl.SelectionManager.SelectedText);
        }
        private void SqlFormat(object sender, EventArgs e)
        {
            if (this.rtbxSql.Text != "")
            {
                Regex rgxBnk = new Regex(@"\s+");
                string Sql = rgxBnk.Replace(this.rtbxSql.Text, " ");

                string keyWork = @"\b(insert)\b|\b(update)\b|\b(delete)\b|\b(select)\b|\b(where)\b|\b(and)\b|\b(or)\b|\b(having)\b|\b(group)\b|\b(from)\b|\b((inner)|(right)|(left))?[\s]+(join)\b|\b(on)\b|\b(exists)\b|\b(values)\b";

                Regex rgx = new Regex(keyWork, RegexOptions.IgnoreCase);
                var mtch = rgx.Matches(Sql);

                string bs = @"\(";
                string be = @"\)";

                Regex rgxbs = new Regex(bs, RegexOptions.IgnoreCase);
                Regex rgxbe = new Regex(be, RegexOptions.IgnoreCase);
                Dictionary<int, int[,]> blenght = new Dictionary<int, int[,]>();
                var mtchbe = rgxbe.Matches(Sql);
                var mtchbs = rgxbs.Matches(Sql);
                int beMtched = 0;
                int beMtchedCount = 0;
                for (int bel = 0; bel < mtchbe.Count; bel++)
                {
                    for (int bsl = mtchbs.Count; bsl > 0; bsl--)
                    {
                        if (mtchbe[bel].Index > mtchbs[bsl - 1].Index)
                        {
                            if (beMtchedCount <= 0)
                            {
                                blenght.Add(bsl, new int[mtchbs[bsl - 1].Index, mtchbe[bel].Index]);
                                beMtched++;
                                beMtchedCount = beMtched;
                                break;
                            }
                            else
                            {
                                beMtchedCount--;
                            }
                        }
                    }
                }


                int ic = 0;
                for (int c = 0; c < mtch.Count; c++)
                {
                    Sql = Sql.Insert(mtch[c].Index + ic, "\r\n");
                    ic = ic + 2;
                    int lvl = 0;
                    foreach (var mb in blenght)
                    {
                        if (mtch[c].Index > mb.Value.GetUpperBound(0) && mtch[c].Index < mb.Value.GetUpperBound(1))
                        {
                            lvl = mb.Key;
                            break;
                        }
                    }
                    for (int bank = 0; bank < lvl; bank++)
                    {
                        Sql = Sql.Insert(mtch[c].Index + ic, "\t");
                        ic = ic + 1;
                    }

                }
                this.rtbxSql.Text = Sql.Trim();
            }
        }

        private void DbRefresh(object sender, EventArgs e)
        {
            tvResource.Nodes.Clear();
            string[] tbNames = CurrentDatabase.DBSchema.GetUserTables();
            DataTable dt = CurrentDatabase.DBSchema.GetTableColumns();
            foreach (string t in tbNames)
            {
                TreeNode tn = new TreeNode(t);
                var drs = FindTableRows(dt, t);
                foreach (DataRow dr in drs)
                {
                    TreeNode tnChild = new TreeNode(dr["COLUMN_NAME"].ToString());
                    tn.Nodes.Add(tnChild);
                }
                tvResource.Nodes.Add(tn);
            }
        }
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (msg.HWnd == this.rtbxSql.Handle)
            {
                if (keyData == (Keys.Control | Keys.Enter))
                {
                    ExecuteSQL(null, null);
                    return true;
                }
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }
        private static DataRow[] FindTableRows(DataTable table, string tableName)
        {
            List<DataRow> rows = new List<DataRow>();
            foreach (DataRow row in table.Rows)
            {
                if (string.Equals(Convert.ToString(row["TABLE_NAME"]), tableName, StringComparison.Ordinal))
                    rows.Add(row);
            }
            return rows.ToArray();
        }
        private void ExcuteSql(string Sql)
        {
            string ExSql = "";
            try
            {
                if (Sql.Trim().ToUpper().StartsWith("SELECT "))
                {
                    var dt = CurrentDatabase.DB.Select(Sql);
                    this.dgvExecuteSql.DataSource = dt;
                    this.dgvExecuteSql.Update();
                    this.dgvExecuteSql.Refresh();
                    ExSql = Sql;
                    this.tbc_ExecuteSqlResult.SelectedTab = this.tpgGrid;
                }
                else
                {
                    int i = CurrentDatabase.DB.ExecuteSQL(Sql, null);
                    ExSql = "執行SQL " + Sql + "\r\t 返回影響行數:  " + i.ToString();
                    this.tbc_ExecuteSqlResult.SelectedTab = this.tpgMsg;
                }
            }
            catch (Exception ex)
            {
                ExSql = ex.Message;
                this.tbc_ExecuteSqlResult.SelectedTab = this.tpgMsg;
            }
            this.lblExecuteRlt.Text = ExSql;
        }
        private void dgvExecuteSql_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            e.Cancel = true;
        }

        private void tvResource_NodeMouseDoubleClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            this.rtbxSql.ActiveTextAreaControl.TextArea.InsertString(e.Node.Text);
        }

        private void tvResource_QueryContinueDrag(object sender, QueryContinueDragEventArgs e)
        {
            e.Action = DragAction.Continue; 
        }
    }
}
