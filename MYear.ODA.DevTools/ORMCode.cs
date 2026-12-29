using ICSharpCode.TextEditor.Document;
using System.Text;

namespace MYear.ODA.DevTools
{
    public partial class ORMCode : Form
    {
        public ORMCode()
        {
            InitializeComponent();
        }
        private void ORMCode_Load(object sender, EventArgs e)
        {
            this.ckbx_databaseobject.Items.Clear();
            this.ckbx_databaseobject.Items.AddRange(CurrentDatabase.DBSchema.GetUserTables());
            this.ckbx_databaseobject.Items.AddRange(CurrentDatabase.DBSchema.GetUserViews());

            if (this.MdiParent is MdiParentForm)
            {
                this.MdiParent.MdiChildActivate += MdiParent_MdiChildActivate;
            }
            this.rtbxModel.Document.HighlightingStrategy = HighlightingStrategyFactory.CreateHighlightingStrategy("C#");
            this.rtbxModel.Encoding = Encoding.GetEncoding("UTF-8");

            this.rtbx_code.Document.HighlightingStrategy = HighlightingStrategyFactory.CreateHighlightingStrategy("C#");
            this.rtbx_code.Encoding = Encoding.GetEncoding("UTF-8");

            this.rtbxCtx.Document.HighlightingStrategy = HighlightingStrategyFactory.CreateHighlightingStrategy("C#");
            this.rtbxCtx.Encoding = Encoding.GetEncoding("UTF-8");
        }
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            this.MdiParent.MdiChildActivate -= MdiParent_MdiChildActivate;
            ((MdiParentForm)this.MdiParent).ORMCodeCreate -= btn_gena_Click;
            ((MdiParentForm)this.MdiParent).ORMCodeSave -= SaveORMCode;
            base.OnFormClosed(e);
        } 
        private void MdiParent_MdiChildActivate(object sender, EventArgs e)
        {
            if (this.MdiParent.ActiveMdiChild == null || this.MdiParent.ActiveMdiChild != this)
            {
                ((MdiParentForm)this.MdiParent).ORMCodeCreate -= btn_gena_Click;
                ((MdiParentForm)this.MdiParent).ORMCodeSave -= SaveORMCode;
            }
            else
            {
                ((MdiParentForm)this.MdiParent).ORMCodeCreate += btn_gena_Click;
                ((MdiParentForm)this.MdiParent).ORMCodeSave += SaveORMCode;
            }
        }

        private void btn_gena_Click(object sender, System.EventArgs e)
        {
            string[] creat = new string[this.ckbx_databaseobject.CheckedItems.Count];
            string tranSeq = "";
            for (int i = 0; i < creat.Length; i++)
            {
                creat[i] = this.ckbx_databaseobject.CheckedItems[i].ToString();
                tranSeq += ",\"" + creat[i] + "\"";
            }
            CodeGenerator codeGen = new CodeGenerator(CurrentDatabase.DBSchema);
            this.rtbxCtx.Text = codeGen.GenerateContext(this.cbxIsPascal.Checked, creat);
            string[] Code = codeGen.Generate_Code(this.cbxIsPascal.Checked, creat);

            this.rtbx_code.Text = Code[0];
            this.rtbxModel.Text = Code[1];
            this.tbc_databaseinfo.SelectedTab = this.tpgCtx;
        }

        private void SaveORMCode(object sender, System.EventArgs e)
        {

            SaveFileDialog  SaveDlg = new SaveFileDialog();
            SaveDlg.DefaultExt = ".cs";
            SaveDlg.Filter = "指令(*.Cmd.cs),实体(*.Model.cs)|*.cs";
            //“文本文件(*.txt) | *.txt | 所有文件(*.*) | *.*””

            SaveDlg.InitialDirectory = AppDomain.CurrentDomain.BaseDirectory;
            if (SaveDlg.ShowDialog(this) == DialogResult.OK)
            {

                var sfi = new FileInfo(SaveDlg.FileName);
                string baseFile = Path.Combine(sfi.DirectoryName, Path.GetFileNameWithoutExtension(sfi.Name));
                var modelFile = baseFile + ".Model.cs";
                var cmdFile = baseFile + ".Cmd.cs";
                if (File.Exists(modelFile) )
                {
                    if(MessageBox.Show("File ["+ Path.GetFileName(modelFile) + "] exists. Replace it?", "File exists", MessageBoxButtons.YesNo) == DialogResult.No)
                    {
                        return;
                    }
                }
                if (File.Exists(cmdFile))
                {
                    if (MessageBox.Show("File [" + Path.GetFileName(cmdFile) + "] exists. Replace it?", "File exists", MessageBoxButtons.YesNo) == DialogResult.No)
                    {
                        return;
                    }
                }
                string cmdTemp = cmdFile + "." + Guid.NewGuid().ToString("N") + ".tmp";
                string modelTemp = modelFile + "." + Guid.NewGuid().ToString("N") + ".tmp";
                string oldCmd = File.Exists(cmdFile) ? File.ReadAllText(cmdFile) : null;
                string oldModel = File.Exists(modelFile) ? File.ReadAllText(modelFile) : null;
                try
                {
                    if (!sfi.Directory.Exists)
                        sfi.Directory.Create();
                    UTF8Encoding utf8 = new UTF8Encoding(false);
                    // Validate both temporary writes before either destination is replaced.
                    File.WriteAllText(cmdTemp, rtbx_code.Text, utf8);
                    File.WriteAllText(modelTemp, rtbxModel.Text, utf8);
                    try
                    {
                        File.Move(cmdTemp, cmdFile, true);
                        File.Move(modelTemp, modelFile, true);
                    }
                    catch
                    {
                        // Restore both previous files if the second replacement fails.
                        try
                        {
                            if (oldCmd == null) File.Delete(cmdFile); else File.WriteAllText(cmdFile, oldCmd, utf8);
                            if (oldModel == null) File.Delete(modelFile); else File.WriteAllText(modelFile, oldModel, utf8);
                        }
                        catch { }
                        throw;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("保存失败，原文件已保留。\r\n" + ex.Message, "保存失败", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    try { if (File.Exists(cmdTemp)) File.Delete(cmdTemp); } catch { }
                    try { if (File.Exists(modelTemp)) File.Delete(modelTemp); } catch { }
                }
            }
        }

        private void cbx_table_CheckStateChanged(object sender, System.EventArgs e)
        {
            if (sender.Equals(this.cbx_table))
            {
                if (this.cbx_table.Checked)
                {
                    this.ckbx_databaseobject.Items.AddRange(CurrentDatabase.DBSchema.GetUserTables());
                }
                else
                {
                    string[] tables = CurrentDatabase.DBSchema.GetUserTables();
                    for (int i = 0; i < tables.Length; i++)
                    {
                        this.ckbx_databaseobject.Items.Remove(tables[i]);
                    }
                }
            }

            if (sender.Equals(this.cbx_veiw))
            {
                if (this.cbx_veiw.Checked)
                {
                    this.ckbx_databaseobject.Items.AddRange(CurrentDatabase.DBSchema.GetUserViews());
                }
                else
                {
                    string[] tables = CurrentDatabase.DBSchema.GetUserViews();
                    for (int i = 0; i < tables.Length; i++)
                    {
                        this.ckbx_databaseobject.Items.Remove(tables[i]);
                    }
                }
            }
            this.ckbx_databaseobject.Refresh();
        }

        private void cbx_selectall_CheckStateChanged(object sender, System.EventArgs e)
        {
            for (int i = 0; i < this.ckbx_databaseobject.Items.Count; i++)
            {
                this.ckbx_databaseobject.SetItemCheckState(i, this.cbx_selectall.CheckState);
            }
            this.ckbx_databaseobject.Update();
            this.ckbx_databaseobject.Refresh();
        }
    }
}
