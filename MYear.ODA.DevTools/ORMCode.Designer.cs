namespace MYear.ODA.DevTools
{
    partial class ORMCode
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            tpgModel = new TabPage();
            rtbxModel = new ICSharpCode.TextEditor.TextEditorControl();
            tpgCommand = new TabPage();
            rtbx_code = new ICSharpCode.TextEditor.TextEditorControl();
            tpgTableView = new TabPage();
            cbxIsPascal = new CheckBox();
            ckbx_databaseobject = new CheckedListBox();
            btn_gena = new Button();
            cbx_selectall = new CheckBox();
            cbx_veiw = new CheckBox();
            cbx_table = new CheckBox();
            tbc_databaseinfo = new TabControl();
            tpgCtx = new TabPage();
            rtbxCtx = new ICSharpCode.TextEditor.TextEditorControl();
            tpgModel.SuspendLayout();
            tpgCommand.SuspendLayout();
            tpgTableView.SuspendLayout();
            tbc_databaseinfo.SuspendLayout();
            tpgCtx.SuspendLayout();
            SuspendLayout();
            // 
            // tpgModel
            // 
            tpgModel.Controls.Add(rtbxModel);
            tpgModel.Location = new Point(4, 29);
            tpgModel.Margin = new Padding(4, 5, 4, 5);
            tpgModel.Name = "tpgModel";
            tpgModel.Size = new Size(1320, 760);
            tpgModel.TabIndex = 2;
            tpgModel.Text = "Model";
            tpgModel.UseVisualStyleBackColor = true;
            // 
            // rtbxModel
            // 
            rtbxModel.Dock = DockStyle.Fill;
            rtbxModel.Font = new Font("Courier New", 10F);
            rtbxModel.IsReadOnly = false;
            rtbxModel.Location = new Point(0, 0);
            rtbxModel.Margin = new Padding(4, 5, 4, 5);
            rtbxModel.Name = "rtbxModel";
            rtbxModel.Size = new Size(1320, 760);
            rtbxModel.TabIndex = 6;
            // 
            // tpgCommand
            // 
            tpgCommand.Controls.Add(rtbx_code);
            tpgCommand.Location = new Point(4, 29);
            tpgCommand.Margin = new Padding(4, 5, 4, 5);
            tpgCommand.Name = "tpgCommand";
            tpgCommand.Size = new Size(1320, 760);
            tpgCommand.TabIndex = 1;
            tpgCommand.Text = "Command";
            tpgCommand.UseVisualStyleBackColor = true;
            // 
            // rtbx_code
            // 
            rtbx_code.Dock = DockStyle.Fill;
            rtbx_code.Font = new Font("Courier New", 10F);
            rtbx_code.IsReadOnly = false;
            rtbx_code.Location = new Point(0, 0);
            rtbx_code.Margin = new Padding(4, 5, 4, 5);
            rtbx_code.Name = "rtbx_code";
            rtbx_code.Size = new Size(1320, 760);
            rtbx_code.TabIndex = 4;
            // 
            // tpgTableView
            // 
            tpgTableView.Controls.Add(cbxIsPascal);
            tpgTableView.Controls.Add(ckbx_databaseobject);
            tpgTableView.Controls.Add(btn_gena);
            tpgTableView.Controls.Add(cbx_selectall);
            tpgTableView.Controls.Add(cbx_veiw);
            tpgTableView.Controls.Add(cbx_table);
            tpgTableView.Location = new Point(4, 29);
            tpgTableView.Margin = new Padding(4, 5, 4, 5);
            tpgTableView.Name = "tpgTableView";
            tpgTableView.Size = new Size(1320, 760);
            tpgTableView.TabIndex = 0;
            tpgTableView.Text = "Table View";
            tpgTableView.UseVisualStyleBackColor = true;
            // 
            // cbxIsPascal
            // 
            cbxIsPascal.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            cbxIsPascal.Location = new Point(1166, 0);
            cbxIsPascal.Margin = new Padding(4, 5, 4, 5);
            cbxIsPascal.Name = "cbxIsPascal";
            cbxIsPascal.Size = new Size(144, 40);
            cbxIsPascal.TabIndex = 15;
            cbxIsPascal.Text = "Pascal Name";
            // 
            // ckbx_databaseobject
            // 
            ckbx_databaseobject.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            ckbx_databaseobject.ColumnWidth = 240;
            ckbx_databaseobject.Location = new Point(0, 89);
            ckbx_databaseobject.Margin = new Padding(4, 5, 4, 5);
            ckbx_databaseobject.MultiColumn = true;
            ckbx_databaseobject.Name = "ckbx_databaseobject";
            ckbx_databaseobject.Size = new Size(1310, 642);
            ckbx_databaseobject.TabIndex = 14;
            // 
            // btn_gena
            // 
            btn_gena.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btn_gena.Location = new Point(1166, 41);
            btn_gena.Margin = new Padding(4, 5, 4, 5);
            btn_gena.Name = "btn_gena";
            btn_gena.Size = new Size(144, 38);
            btn_gena.TabIndex = 13;
            btn_gena.Text = "Generate  Code";
            btn_gena.Click += btn_gena_Click;
            // 
            // cbx_selectall
            // 
            cbx_selectall.Location = new Point(4, 55);
            cbx_selectall.Margin = new Padding(4, 5, 4, 5);
            cbx_selectall.Name = "cbx_selectall";
            cbx_selectall.Size = new Size(156, 24);
            cbx_selectall.TabIndex = 12;
            cbx_selectall.Text = "Select All";
            cbx_selectall.CheckedChanged += cbx_selectall_CheckStateChanged;
            // 
            // cbx_veiw
            // 
            cbx_veiw.Checked = true;
            cbx_veiw.CheckState = CheckState.Checked;
            cbx_veiw.Location = new Point(177, 5);
            cbx_veiw.Margin = new Padding(4, 5, 4, 5);
            cbx_veiw.Name = "cbx_veiw";
            cbx_veiw.Size = new Size(156, 40);
            cbx_veiw.TabIndex = 10;
            cbx_veiw.Text = "System View";
            cbx_veiw.CheckedChanged += cbx_table_CheckStateChanged;
            // 
            // cbx_table
            // 
            cbx_table.Checked = true;
            cbx_table.CheckState = CheckState.Checked;
            cbx_table.Location = new Point(34, 5);
            cbx_table.Margin = new Padding(4, 5, 4, 5);
            cbx_table.Name = "cbx_table";
            cbx_table.Size = new Size(156, 40);
            cbx_table.TabIndex = 9;
            cbx_table.Text = "System Table";
            cbx_table.CheckedChanged += cbx_table_CheckStateChanged;
            // 
            // tbc_databaseinfo
            // 
            tbc_databaseinfo.Controls.Add(tpgTableView);
            tbc_databaseinfo.Controls.Add(tpgCtx);
            tbc_databaseinfo.Controls.Add(tpgCommand);
            tbc_databaseinfo.Controls.Add(tpgModel);
            tbc_databaseinfo.Dock = DockStyle.Fill;
            tbc_databaseinfo.Location = new Point(0, 0);
            tbc_databaseinfo.Margin = new Padding(4, 5, 4, 5);
            tbc_databaseinfo.Name = "tbc_databaseinfo";
            tbc_databaseinfo.SelectedIndex = 0;
            tbc_databaseinfo.Size = new Size(1328, 793);
            tbc_databaseinfo.TabIndex = 20;
            // 
            // tpgCtx
            // 
            tpgCtx.Controls.Add(rtbxCtx);
            tpgCtx.Location = new Point(4, 29);
            tpgCtx.Margin = new Padding(4, 5, 4, 5);
            tpgCtx.Name = "tpgCtx";
            tpgCtx.Size = new Size(1320, 760);
            tpgCtx.TabIndex = 3;
            tpgCtx.Text = "Context";
            tpgCtx.UseVisualStyleBackColor = true;
            // 
            // rtbxCtx
            // 
            rtbxCtx.Dock = DockStyle.Fill;
            rtbxCtx.Font = new Font("Courier New", 10F);
            rtbxCtx.IsReadOnly = false;
            rtbxCtx.Location = new Point(0, 0);
            rtbxCtx.Margin = new Padding(4, 5, 4, 5);
            rtbxCtx.Name = "rtbxCtx";
            rtbxCtx.Size = new Size(1320, 760);
            rtbxCtx.TabIndex = 5;
            // 
            // ORMCode
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1328, 793);
            Controls.Add(tbc_databaseinfo);
            Margin = new Padding(4, 5, 4, 5);
            Name = "ORMCode";
            Text = "ORMCodeGen";
            Load += ORMCode_Load;
            tpgModel.ResumeLayout(false);
            tpgCommand.ResumeLayout(false);
            tpgTableView.ResumeLayout(false);
            tbc_databaseinfo.ResumeLayout(false);
            tpgCtx.ResumeLayout(false);
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabPage tpgModel;
        private ICSharpCode.TextEditor.TextEditorControl rtbxModel;
        private System.Windows.Forms.TabPage tpgCommand;
        private ICSharpCode.TextEditor.TextEditorControl rtbx_code;
        private System.Windows.Forms.TabPage tpgTableView;
        private System.Windows.Forms.CheckedListBox ckbx_databaseobject;
        private System.Windows.Forms.Button btn_gena;
        private System.Windows.Forms.CheckBox cbx_selectall;
        private System.Windows.Forms.CheckBox cbx_veiw;
        private System.Windows.Forms.CheckBox cbx_table;
        private System.Windows.Forms.TabControl tbc_databaseinfo;
        private System.Windows.Forms.TabPage tpgCtx;
        private ICSharpCode.TextEditor.TextEditorControl rtbxCtx;
        private System.Windows.Forms.CheckBox cbxIsPascal;
    }
}