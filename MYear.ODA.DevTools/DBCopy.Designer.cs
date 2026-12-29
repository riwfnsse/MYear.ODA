namespace MYear.ODA.DevTools
{
    partial class DBCopy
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
            splitContainer1 = new SplitContainer();
            cbx_selectall = new CheckBox();
            ckbxDatabaseobject = new CheckedListBox();
            Target = new GroupBox();
            cbxTableScript = new CheckBox();
            gbxInformation = new GroupBox();
            pnlTranStatus = new Panel();
            lblTransData = new Label();
            lblTransTable = new Label();
            pgbData = new ProgressBar();
            pgbTable = new ProgressBar();
            ckbxTarDB = new CheckedListBox();
            label1 = new Label();
            cbxCreateTable = new CheckBox();
            cbxTransData = new CheckBox();
            tbx_connectstring = new TextBox();
            cbbx_database = new ComboBox();
            lbl_database = new Label();
            lbl_connect_string = new Label();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            Target.SuspendLayout();
            gbxInformation.SuspendLayout();
            pnlTranStatus.SuspendLayout();
            SuspendLayout();
            // 
            // splitContainer1
            // 
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.Location = new Point(0, 0);
            splitContainer1.Margin = new Padding(4, 5, 4, 5);
            splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(cbx_selectall);
            splitContainer1.Panel1.Controls.Add(ckbxDatabaseobject);
            splitContainer1.Panel1MinSize = 100;
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(Target);
            splitContainer1.Size = new Size(1258, 673);
            splitContainer1.SplitterDistance = 341;
            splitContainer1.SplitterWidth = 6;
            splitContainer1.TabIndex = 0;
            // 
            // cbx_selectall
            // 
            cbx_selectall.Location = new Point(9, 7);
            cbx_selectall.Margin = new Padding(4, 5, 4, 5);
            cbx_selectall.Name = "cbx_selectall";
            cbx_selectall.Size = new Size(156, 40);
            cbx_selectall.TabIndex = 16;
            cbx_selectall.Text = "Select All";
            cbx_selectall.CheckedChanged += cbx_selectall_CheckStateChanged;
            // 
            // ckbxDatabaseobject
            // 
            ckbxDatabaseobject.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            ckbxDatabaseobject.ColumnWidth = 240;
            ckbxDatabaseobject.Location = new Point(4, 48);
            ckbxDatabaseobject.Margin = new Padding(4, 5, 4, 5);
            ckbxDatabaseobject.Name = "ckbxDatabaseobject";
            ckbxDatabaseobject.Size = new Size(330, 598);
            ckbxDatabaseobject.TabIndex = 15;
            // 
            // Target
            // 
            Target.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            Target.Controls.Add(cbxTableScript);
            Target.Controls.Add(gbxInformation);
            Target.Controls.Add(label1);
            Target.Controls.Add(cbxCreateTable);
            Target.Controls.Add(cbxTransData);
            Target.Controls.Add(tbx_connectstring);
            Target.Controls.Add(cbbx_database);
            Target.Controls.Add(lbl_database);
            Target.Controls.Add(lbl_connect_string);
            Target.Location = new Point(4, 5);
            Target.Margin = new Padding(4, 5, 4, 5);
            Target.Name = "Target";
            Target.Padding = new Padding(4, 5, 4, 5);
            Target.Size = new Size(897, 663);
            Target.TabIndex = 35;
            Target.TabStop = false;
            Target.Text = "Target DataBase";
            // 
            // cbxTableScript
            // 
            cbxTableScript.Location = new Point(129, 25);
            cbxTableScript.Margin = new Padding(4, 5, 4, 5);
            cbxTableScript.Name = "cbxTableScript";
            cbxTableScript.Size = new Size(156, 40);
            cbxTableScript.TabIndex = 36;
            cbxTableScript.Text = "Table Script";
            // 
            // gbxInformation
            // 
            gbxInformation.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            gbxInformation.Controls.Add(pnlTranStatus);
            gbxInformation.Controls.Add(ckbxTarDB);
            gbxInformation.Location = new Point(8, 163);
            gbxInformation.Margin = new Padding(4, 5, 4, 5);
            gbxInformation.Name = "gbxInformation";
            gbxInformation.Padding = new Padding(4, 5, 4, 5);
            gbxInformation.Size = new Size(871, 487);
            gbxInformation.TabIndex = 18;
            gbxInformation.TabStop = false;
            gbxInformation.Text = "Information";
            // 
            // pnlTranStatus
            // 
            pnlTranStatus.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlTranStatus.Controls.Add(lblTransData);
            pnlTranStatus.Controls.Add(lblTransTable);
            pnlTranStatus.Controls.Add(pgbData);
            pnlTranStatus.Controls.Add(pgbTable);
            pnlTranStatus.Location = new Point(59, 76);
            pnlTranStatus.Margin = new Padding(4, 5, 4, 5);
            pnlTranStatus.Name = "pnlTranStatus";
            pnlTranStatus.Size = new Size(713, 213);
            pnlTranStatus.TabIndex = 19;
            pnlTranStatus.Visible = false;
            // 
            // lblTransData
            // 
            lblTransData.AutoSize = true;
            lblTransData.Location = new Point(6, 120);
            lblTransData.Margin = new Padding(4, 0, 4, 0);
            lblTransData.Name = "lblTransData";
            lblTransData.Size = new Size(81, 20);
            lblTransData.TabIndex = 6;
            lblTransData.Text = "TransData";
            // 
            // lblTransTable
            // 
            lblTransTable.AutoSize = true;
            lblTransTable.Location = new Point(6, 33);
            lblTransTable.Margin = new Padding(4, 0, 4, 0);
            lblTransTable.Name = "lblTransTable";
            lblTransTable.Size = new Size(88, 20);
            lblTransTable.TabIndex = 5;
            lblTransTable.Text = "TransTable";
            // 
            // pgbData
            // 
            pgbData.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pgbData.Location = new Point(0, 145);
            pgbData.Margin = new Padding(4, 5, 4, 5);
            pgbData.Name = "pgbData";
            pgbData.Size = new Size(708, 38);
            pgbData.TabIndex = 4;
            // 
            // pgbTable
            // 
            pgbTable.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pgbTable.Location = new Point(0, 63);
            pgbTable.Margin = new Padding(4, 5, 4, 5);
            pgbTable.Name = "pgbTable";
            pgbTable.Size = new Size(708, 38);
            pgbTable.TabIndex = 3;
            // 
            // ckbxTarDB
            // 
            ckbxTarDB.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            ckbxTarDB.BorderStyle = BorderStyle.FixedSingle;
            ckbxTarDB.ColumnWidth = 240;
            ckbxTarDB.Location = new Point(9, 27);
            ckbxTarDB.Margin = new Padding(4, 5, 4, 5);
            ckbxTarDB.MultiColumn = true;
            ckbxTarDB.Name = "ckbxTarDB";
            ckbxTarDB.Size = new Size(851, 420);
            ckbxTarDB.TabIndex = 18;
            // 
            // label1
            // 
            label1.Location = new Point(15, 33);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(130, 33);
            label1.TabIndex = 35;
            label1.Text = "Copy Object";
            // 
            // cbxCreateTable
            // 
            cbxCreateTable.Location = new Point(294, 25);
            cbxCreateTable.Margin = new Padding(4, 5, 4, 5);
            cbxCreateTable.Name = "cbxCreateTable";
            cbxCreateTable.Size = new Size(156, 40);
            cbxCreateTable.TabIndex = 32;
            cbxCreateTable.Text = "Table";
            // 
            // cbxTransData
            // 
            cbxTransData.Location = new Point(458, 25);
            cbxTransData.Margin = new Padding(4, 5, 4, 5);
            cbxTransData.Name = "cbxTransData";
            cbxTransData.Size = new Size(156, 40);
            cbxTransData.TabIndex = 33;
            cbxTransData.Text = "Data";
            // 
            // tbx_connectstring
            // 
            tbx_connectstring.Location = new Point(129, 115);
            tbx_connectstring.Margin = new Padding(4, 5, 4, 5);
            tbx_connectstring.Name = "tbx_connectstring";
            tbx_connectstring.Size = new Size(771, 27);
            tbx_connectstring.TabIndex = 30;
            // 
            // cbbx_database
            // 
            cbbx_database.DisplayMember = "Key";
            cbbx_database.DropDownStyle = ComboBoxStyle.DropDownList;
            cbbx_database.Location = new Point(129, 75);
            cbbx_database.Margin = new Padding(4, 5, 4, 5);
            cbbx_database.Name = "cbbx_database";
            cbbx_database.Size = new Size(180, 28);
            cbbx_database.TabIndex = 29;
            cbbx_database.ValueMember = "Key";
            cbbx_database.SelectedIndexChanged += cbbx_database_SelectedIndexChanged;
            // 
            // lbl_database
            // 
            lbl_database.Location = new Point(15, 80);
            lbl_database.Margin = new Padding(4, 0, 4, 0);
            lbl_database.Name = "lbl_database";
            lbl_database.Size = new Size(94, 33);
            lbl_database.TabIndex = 28;
            lbl_database.Text = "DataBase";
            // 
            // lbl_connect_string
            // 
            lbl_connect_string.Location = new Point(15, 120);
            lbl_connect_string.Margin = new Padding(4, 0, 4, 0);
            lbl_connect_string.Name = "lbl_connect_string";
            lbl_connect_string.Size = new Size(88, 38);
            lbl_connect_string.TabIndex = 31;
            lbl_connect_string.Text = "Connect String";
            // 
            // DBCopy
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1258, 673);
            Controls.Add(splitContainer1);
            Margin = new Padding(4, 5, 4, 5);
            Name = "DBCopy";
            Text = "DB Copy";
            Load += DBCopy_Load;
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            Target.ResumeLayout(false);
            Target.PerformLayout();
            gbxInformation.ResumeLayout(false);
            pnlTranStatus.ResumeLayout(false);
            pnlTranStatus.PerformLayout();
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.CheckedListBox ckbxDatabaseobject;
        private System.Windows.Forms.CheckBox cbx_selectall;
        private System.Windows.Forms.Label lbl_database;
        private System.Windows.Forms.Label lbl_connect_string;
        private System.Windows.Forms.ComboBox cbbx_database;
        private System.Windows.Forms.TextBox tbx_connectstring;
        private System.Windows.Forms.CheckBox cbxTransData;
        private System.Windows.Forms.CheckBox cbxCreateTable;
        private System.Windows.Forms.GroupBox Target;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox gbxInformation;
        private System.Windows.Forms.Panel pnlTranStatus;
        private System.Windows.Forms.Label lblTransData;
        private System.Windows.Forms.Label lblTransTable;
        private System.Windows.Forms.ProgressBar pgbData;
        private System.Windows.Forms.ProgressBar pgbTable;
        private System.Windows.Forms.CheckedListBox ckbxTarDB;
        private System.Windows.Forms.CheckBox cbxTableScript;
    }
}