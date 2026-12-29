using System.ComponentModel;
using System.Data;
using System.Text;

namespace MYear.ODA.DevTools
{
    public partial class DBCopy : Form
    {
        private ODA.IDBSchemaInfo TDBSchema => TarDB;
        private ODA.IDBAccess TDBAccess => TarDB;

        private DBAccess TarDB = null;
        private DBAccess _activeTarget = null;
        private bool _copyRunning = false;

        public DBCopy()
        { 
            InitializeComponent();
        }
        private void cbx_selectall_CheckStateChanged(object sender, System.EventArgs e)
        {
            for (int i = 0; i < this.ckbxDatabaseobject.Items.Count; i++)
            {
                this.ckbxDatabaseobject.SetItemCheckState(i, this.cbx_selectall.CheckState);
            }
            this.ckbxDatabaseobject.Update();
            this.ckbxDatabaseobject.Refresh();
        }

        private void DBCopy_Load(object sender, EventArgs e)
        {
            this.ckbxDatabaseobject.Items.Clear();
            this.ckbxDatabaseobject.Items.AddRange(CurrentDatabase.DBSchema.GetUserTables());
            this.cbbx_database.DataSource = new BindingSource(Adapters.DBAccessDict, null); 

            if (this.MdiParent is MdiParentForm)
            {
                this.MdiParent.MdiChildActivate += MdiParent_MdiChildActivate;
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            this.MdiParent.MdiChildActivate -= MdiParent_MdiChildActivate;
            ((MdiParentForm)this.MdiParent).DBConnectTest -= btn_connect_Click;
            ((MdiParentForm)this.MdiParent).DBCopy -= btnDBcopy_Click;
            base.OnFormClosed(e);
        } 
        private void MdiParent_MdiChildActivate(object sender, EventArgs e)
        {
            if (this.MdiParent?.ActiveMdiChild == null || this.MdiParent.ActiveMdiChild != this)
            {
                ((MdiParentForm)this.MdiParent).DBConnectTest -= btn_connect_Click;
                ((MdiParentForm)this.MdiParent).DBCopy -= btnDBcopy_Click;
            }
            else
            {
                ((MdiParentForm)this.MdiParent).DBConnectTest += btn_connect_Click;
                ((MdiParentForm)this.MdiParent).DBCopy += btnDBcopy_Click;
            }
        }
        private void btn_connect_Click(object sender, EventArgs e)
        {
            if (_copyRunning)
            {
                MessageBox.Show("数据复制正在运行，请等待完成。", "提示");
                return;
            }
            DBAccess candidate = null;
            try
            {
                candidate = Adapters.InstanceDBAccess(this.cbbx_database.Text, this.tbx_connectstring.Text);
                if (candidate == null)
                    throw new InvalidOperationException("请选择受支持的数据库类型。");
                // Force an actual connection and metadata query before publishing the target.
                string[] targetTables = candidate.GetUserTables();
                if (TarDB != null && !ReferenceEquals(TarDB, candidate))
                    TarDB.Dispose();
                TarDB = candidate;
                candidate = null;
                this.pnlTranStatus.Visible = false;
                this.ckbxTarDB.Visible = true;
                this.ckbxTarDB.Items.Clear();
                this.ckbxTarDB.Items.AddRange(targetTables);
                MessageBox.Show("连接测试成功", "成功");
            }
            catch (Exception ex)
            {
                if (candidate != null)
                    candidate.Dispose();
                MessageBox.Show(ex.Message);
            }
        }

        private void cbbx_database_SelectedIndexChanged(object sender, System.EventArgs e)
        {
            if (_copyRunning)
                return;
            var rtl = Adapters.GetDbDescript(this.cbbx_database.Text);
            this.tbx_connectstring.Text = rtl.conn;
            if (this.TarDB != null)
            {
                this.TarDB.Dispose();
                this.TarDB = null;
            }
            MessageBox.Show(rtl.comment, "提示", MessageBoxButtons.OK);
        }
        private void btnDBcopy_Click(object sender, EventArgs e)
        {
            if (!cbxTransData.Checked && !cbxCreateTable.Checked && !cbxTableScript.Checked)
            {
                MessageBox.Show("请选择复制类型", "提示", MessageBoxButtons.OK);
                return;
            }
            if (_copyRunning)
            {
                MessageBox.Show("数据复制正在运行，请等待完成。", "提示");
                return;
            }
            if (TarDB != null)
            {
                TarDB.Dispose();
                TarDB = null;
            }
            // Always rebuild from the current form values. A previously tested target
            // must not survive edits to the host, database or connection string.
            TarDB = Adapters.InstanceDBAccess(this.cbbx_database.Text, this.tbx_connectstring.Text);
            if (TarDB == null)
            {
                MessageBox.Show("请选择受支持的数据库类型。", "提示");
                return;
            }

            if (cbxTransData.Checked || cbxCreateTable.Checked)
            {
                try
                {
                    this.TDBSchema.GetUserTables();
                }
                catch (Exception ex)
                {

                    MessageBox.Show(ex.Message, "提示", MessageBoxButtons.OK);
                    return;
                }
            }
            TransferParams prm = new TransferParams();
            prm.Sourcedb = (DBAccess)CurrentDatabase.DB;
            prm.Targetdb = TarDB;
            prm.NeedTransData = cbxTransData.Checked;
            prm.NeedTransTable = cbxCreateTable.Checked;
            prm.TableScript = cbxTableScript.Checked;
            prm.SrcTables = CurrentDatabase.DBSchema.GetTableColumns();
            prm.TranTable = new List<string>();

            for (int i = 0; i < this.ckbxDatabaseobject.CheckedItems.Count; i++)
            {
                string TableName = this.ckbxDatabaseobject.CheckedItems[i].ToString();
                prm.TranTable.Add(TableName);
            }

            BackgroundWorker bgw = new BackgroundWorker();
            bgw.WorkerReportsProgress = true;
            bgw.WorkerSupportsCancellation = true;
            bgw.ProgressChanged += bgw_ProgressChanged;
            bgw.RunWorkerCompleted += bgw_RunWorkerCompleted;
            bgw.DoWork += bgw_DoWork;
            _activeTarget = TarDB;
            _copyRunning = true;
            bgw.RunWorkerAsync(prm);
        }

        void bgw_DoWork(object sender, DoWorkEventArgs e)
        {
            string[] rtlMsg = new string[2];
            try
            {
                StringBuilder sbrlt = new StringBuilder();
                TransferParams prm = e.Argument as TransferParams;
                BackgroundWorker bgw = sender as BackgroundWorker;

                StringBuilder tblScript = new StringBuilder();
                string targetDBMS = prm.Targetdb.DBMS;
                var TblPkeys = prm.Sourcedb.GetPrimarykey();

                for (int i = 0; i < prm.TranTable.Count; i++)
                {
                    ReportStatus RS = new ReportStatus()
                    {
                        Percent = i * 100 / prm.TranTable.Count,
                        TransObject = prm.TranTable[i],
                        TransType = "Table"
                    };
                    bgw.ReportProgress(RS.Percent, RS);
                    DataRow[] drs = SelectTableRows(prm.SrcTables, prm.TranTable[i]);
                    if (drs == null || drs.Length == 0)
                        continue;
                    DBColumnInfo[] ColumnInfo = new DBColumnInfo[drs.Length];
                   
                    bool isBigData = false; 
                    try
                    {
                        for (int j = 0; j < drs.Length; j++)
                        {
                            int Scale = 0;
                            int.TryParse(drs[j]["SCALE"].ToString().Trim(), out Scale);
                            int length = 2000;
                            int.TryParse(drs[j]["LENGTH"].ToString().Trim(), out length);
                            string ColumnName = drs[j]["COLUMN_NAME"].ToString().Trim();

                            DBColumnInfo DBColInfo = new DBColumnInfo()
                            {
                                ColumnName = ColumnName,
                                ColumnType = drs[j]["DATATYPE"].ToString().Trim(),
                                Length = length,
                                Scale = Scale,
                                NotNull = drs[j]["NOT_NULL"].ToString().Trim().ToUpper() == "Y",
                            };
                            CurrentDatabase.GetTargetsType(prm.Sourcedb.DBMS, targetDBMS, ref DBColInfo);
                            ColumnInfo[j] = DBColInfo;
                            isBigData = isBigData || DBColInfo.IsBigData;
                        }
                    }
                    catch (Exception ex)
                    {
                        sbrlt.AppendLine(string.Format("表【{0}】字段异常,异常信息：{1} ", prm.TranTable[i], ex.Message));
                    }
                    string sql = "";
                    try
                    {
                        string[] Pkeys = null;
                        if (TblPkeys != null && TblPkeys.ContainsKey(prm.TranTable[i]))
                        {
                            Pkeys = TblPkeys[prm.TranTable[i]];
                        } 
                        sql = this.CreateTable(prm.Targetdb, prm.TranTable[i], ColumnInfo, Pkeys);
                        tblScript.AppendLine(sql);
                    }
                    catch (Exception ex)
                    {
                        sbrlt.AppendLine(string.Format("读取表【{0}】主键并生成建表脚本时生异常,异常信信：{1} ", prm.TranTable[i], ex.Message));
                    }

                    try
                    {
                        if (prm.NeedTransTable)
                        {
                            try
                            {
                                string dropSQL = "DROP TABLE " + prm.Targetdb.QuoteIdentifier(prm.TranTable[i]);
                                prm.Targetdb.ExecuteSQL(dropSQL, null);
                            }
                            catch (Exception ex)
                            {
                                sbrlt.AppendLine(string.Format("删除目标表【{0}】失败：{1}", prm.TranTable[i], ex.Message));
                                continue;
                            }
                            prm.Targetdb.ExecuteSQL(sql.ToString(), null);
                        } 
                        ReportStatus RST = new ReportStatus()
                        {
                            Percent = (i + 1) * 100 / prm.TranTable.Count,
                            TransObject = "Table [" + prm.TranTable[i] + "] Created",
                            TransType = "Table"
                        };
                        bgw.ReportProgress(RS.Percent, RST);

                    }
                    catch (Exception ex)
                    {
                        sbrlt.AppendLine(string.Format("创建表【{0}】时发生异常,建表脚本  {1}   ，异常信信：{2} ", prm.TranTable[i], sql.ToString(), ex.Message));
                    }
                    try
                    {
                        if (prm.NeedTransData)
                        {
                            var trgCol = SelectTableRows(prm.Targetdb.GetTableColumns(), prm.TranTable[i]);
                            ODAParameter[] Oprms = new ODAParameter[trgCol.Length];
                            for (int j = 0; j < trgCol.Length; j++)
                            {
                                int collng = 2000;
                                int.TryParse(trgCol[j]["LENGTH"].ToString().Trim(), out collng);
                                DBColumnInfo ODAColInfo = new DBColumnInfo()
                                {
                                    ColumnName = trgCol[j]["COLUMN_NAME"].ToString(),
                                    ColumnType = trgCol[j]["DATATYPE"].ToString().Trim(),
                                    Length = collng,
                                    IsBigData = isBigData,
                                    NoLength = false,
                                    Scale = 0,
                                    NotNull = false
                                };

                                CurrentDatabase.GetTargetsType(prm.Targetdb.DBMS, "ODA", ref ODAColInfo);
                                ODAdbType OdaType = (ODAdbType)Enum.Parse(typeof(ODAdbType), ODAColInfo.ColumnType, true);

                                Oprms[j] = new ODAParameter()
                                {
                                    ColumnName = trgCol[j]["COLUMN_NAME"].ToString(),
                                    DBDataType = OdaType,
                                    Direction = ParameterDirection.Input,
                                    ParamsName = trgCol[j]["COLUMN_NAME"].ToString(),
                                    Size = collng
                                };
                            }

                            int total = 0;
                            int maxR = isBigData ? 50 : 10000;
                            int startIndx = 0;
                            DataTable DT_total = prm.Sourcedb.Select("SELECT COUNT(*) FROM " + prm.Sourcedb.QuoteIdentifier(prm.TranTable[i]), null);
                            int.TryParse(DT_total.Rows[0][0].ToString(), out total);
                            while (startIndx < total)
                            {
                                ReportStatus RSData0 = new ReportStatus()
                                {
                                    Percent = total == 0 ? 0 : startIndx * 100 / total,
                                    TransObject = prm.TranTable[i] + " Preparing " + startIndx.ToString() + " ~ " + (startIndx + maxR).ToString() + "/" + total.ToString() + " record ",
                                    TransType = "Data"
                                };
                                bgw.ReportProgress(RS.Percent, RSData0);
                                DataTable Source = prm.Sourcedb.Select("SELECT * FROM " + prm.Sourcedb.QuoteIdentifier(prm.TranTable[i]), null, startIndx, maxR, null);
                                Source.TableName = prm.TranTable[i];

                                int endIdx = (startIndx + maxR) > total ? total : startIndx + maxR;
                                ReportStatus RSData1 = new ReportStatus()
                                {
                                    Percent = total == 0 ? 0 : endIdx * 100 / total,
                                    TransObject = prm.TranTable[i] + " Importing " + startIndx.ToString() + " ~ " + endIdx.ToString() + "/" + total.ToString() + " record ",
                                    TransType = "Data"
                                };
                                bgw.ReportProgress(RS.Percent, RSData1);

                                prm.Targetdb.Import(Source, Oprms);
                                startIndx = startIndx + maxR;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        sbrlt.AppendLine(string.Format("导入数据到表【{0}】时发生异常：{1} ", prm.TranTable[i], ex.Message));
                    }
                }
                if (sbrlt.Length == 0)
                    sbrlt.Append("数据复制完成！");
                rtlMsg[0] = sbrlt.ToString();
                rtlMsg[1] = tblScript.ToString();
            }
            catch (Exception ex)
            {
                rtlMsg[0] = ex.ToString();
            }
            e.Result = rtlMsg;
        }

        void bgw_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            _copyRunning = false;
            DBAccess completedTarget = _activeTarget;
            _activeTarget = null;
            if (completedTarget != null)
                completedTarget.Dispose();
            if (!this.InvokeRequired)
            {
                this.pnlTranStatus.Visible = false;
                this.ckbxTarDB.Visible = true; 
                this.ckbxTarDB.Items.Clear();
                if (cbxTransData.Checked || cbxCreateTable.Checked) 
                    this.ckbxTarDB.Items.AddRange(this.TDBSchema.GetUserTables());

                if (cbxTableScript.Checked && !string.IsNullOrWhiteSpace(((string[])e.Result)[1]))
                {
                    SaveFileDialog saveFile = new SaveFileDialog();
                    saveFile.Filter = "SQL|*.sql";
                    if (saveFile.ShowDialog(this) == DialogResult.OK)
                    {
                        System.IO.File.WriteAllText(saveFile.FileName, ((string[])e.Result)[1], Encoding.UTF8);
                    }
                }
                this.TarDB = null;
                MessageBox.Show(((string[])e.Result)[0], "提示", MessageBoxButtons.OK);
            }
            else
            {
                this.BeginInvoke(new Action(() =>
                {
                    this.pnlTranStatus.Visible = false;
                    this.ckbxTarDB.Visible = true; 
                    this.ckbxTarDB.Items.Clear();
                    if (cbxTransData.Checked || cbxCreateTable.Checked)
                        this.ckbxTarDB.Items.AddRange(this.TDBSchema.GetUserTables());

                    if (cbxTableScript.Checked && !string.IsNullOrWhiteSpace(((string[])e.Result)[1]) )
                    {
                        SaveFileDialog saveFile = new SaveFileDialog();
                        saveFile.Filter = "SQL|sql";
                        if (saveFile.ShowDialog(this) == DialogResult.OK)
                        {
                            System.IO.File.WriteAllText(saveFile.FileName, ((string[])e.Result)[1], Encoding.UTF8);
                        }
                    }
                    this.TarDB = null;
                    MessageBox.Show(((string[])e.Result)[0], "提示", MessageBoxButtons.OK);

                }), null);
            }
        }
        void bgw_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            if (!this.InvokeRequired)
            {
                ReportStatus RS = e.UserState as ReportStatus;
                SetTranStatus(RS);
            }
            else
            {
                this.BeginInvoke(new Action<ReportStatus>(SetTranStatus), e.UserState);
            }
        }
        private void SetTranStatus(ReportStatus RS)
        {
            this.pnlTranStatus.Visible = true;
            this.ckbxTarDB.Visible = false ; 
            if (RS.TransType == "Table")
            {
                this.lblTransTable.Text = RS.TransObject;
                this.lblTransData.Text = "Preparing Data";
                pgbTable.Value = RS.Percent; 
                pgbTable.Update();
            }
            else if (RS.TransType == "Data")
            {
                this.lblTransData.Text = RS.TransObject;
                this.pgbData.Value = RS.Percent;
                this.pgbData.Update();
            }
        }
        private static DataRow[] SelectTableRows(DataTable table, string tableName)
        {
            List<DataRow> rows = new List<DataRow>();
            foreach (DataRow row in table.Rows)
            {
                if (string.Equals(Convert.ToString(row["TABLE_NAME"]), tableName, StringComparison.Ordinal))
                    rows.Add(row);
            }
            return rows.ToArray();
        }

        private string CreateTable(DBAccess TargetDB, string TableName, DBColumnInfo[] ColumnInfo, string[]  Pkeys )
        {
            StringBuilder creatSQL = new StringBuilder();
            try
            {
                creatSQL.AppendLine("CREATE TABLE " + TargetDB.QuoteIdentifier(TableName));
                creatSQL.AppendLine("(");

                for (int i = 0; i < ColumnInfo.Length; i++)
                {
                    if (ColumnInfo[i] != null)
                    {
                        if (ColumnInfo[i].NoLength)
                        {
                            creatSQL.Append(TargetDB.QuoteIdentifier(ColumnInfo[i].ColumnName) + " " + ColumnInfo[i].ColumnType);
                        }
                        else
                        {
                            if (ColumnInfo[i].Scale == 0)
                            {
                                creatSQL.Append(TargetDB.QuoteIdentifier(ColumnInfo[i].ColumnName) + " " + ColumnInfo[i].ColumnType + "(" + ColumnInfo[i].Length.ToString() + ")");
                            }
                            else
                            {
                                creatSQL.Append(TargetDB.QuoteIdentifier(ColumnInfo[i].ColumnName) + " " + ColumnInfo[i].ColumnType + "(" + ColumnInfo[i].Length.ToString() + "," + ColumnInfo[i].Scale.ToString() + ")");
                            }
                        }

                        if (ColumnInfo[i].NotNull)
                            creatSQL.Append(" NOT NULL ");
                        if (i + 1 < ColumnInfo.Length)
                            creatSQL.AppendLine(",");
                    }
                }

                if (Pkeys != null && Pkeys.Length > 0)
                {
                    string p = "";
                    for (int j = 0; j < Pkeys.Length; j++)
                        p += TargetDB.QuoteIdentifier(Pkeys[j]) + ",";
                    p = p.Remove(p.Length - ",".Length, ",".Length);
                    creatSQL.AppendLine(",");
                    creatSQL.AppendLine("PRIMARY KEY (" + p + ") ");
                }
                else
                {
                    creatSQL.AppendLine("");
                }
                creatSQL.AppendLine(")"); 
                return creatSQL.ToString();
            }
            catch(Exception ex)
            {
                creatSQL.Insert(0, "Create Table Error: " + ex.Message);
                return creatSQL.ToString();
            }
        }
    }
}
