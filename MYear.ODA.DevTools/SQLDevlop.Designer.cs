namespace MYear.ODA.DevTools
{
    partial class SQLDevlop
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
            tvResource = new TreeView();
            CantainerSQLExecuting = new SplitContainer();
            rtbxSql = new ICSharpCode.TextEditor.TextEditorControl();
            tbc_ExecuteSqlResult = new TabControl();
            tpgGrid = new TabPage();
            dgvExecuteSql = new DataGridView();
            tpgMsg = new TabPage();
            panel1 = new Panel();
            lblExecuteRlt = new Label();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)CantainerSQLExecuting).BeginInit();
            CantainerSQLExecuting.Panel1.SuspendLayout();
            CantainerSQLExecuting.Panel2.SuspendLayout();
            CantainerSQLExecuting.SuspendLayout();
            tbc_ExecuteSqlResult.SuspendLayout();
            tpgGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvExecuteSql).BeginInit();
            tpgMsg.SuspendLayout();
            panel1.SuspendLayout();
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
            splitContainer1.Panel1.Controls.Add(tvResource);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(CantainerSQLExecuting);
            splitContainer1.Size = new Size(1222, 822);
            splitContainer1.SplitterDistance = 320;
            splitContainer1.SplitterWidth = 6;
            splitContainer1.TabIndex = 0;
            // 
            // tvResource
            // 
            tvResource.AllowDrop = true;
            tvResource.Dock = DockStyle.Fill;
            tvResource.Location = new Point(0, 0);
            tvResource.Name = "tvResource";
            tvResource.Size = new Size(320, 822);
            tvResource.TabIndex = 1;
            tvResource.NodeMouseDoubleClick += tvResource_NodeMouseDoubleClick;
            tvResource.QueryContinueDrag += tvResource_QueryContinueDrag;
            // 
            // CantainerSQLExecuting
            // 
            CantainerSQLExecuting.Dock = DockStyle.Fill;
            CantainerSQLExecuting.Location = new Point(0, 0);
            CantainerSQLExecuting.Margin = new Padding(4, 5, 4, 5);
            CantainerSQLExecuting.Name = "CantainerSQLExecuting";
            CantainerSQLExecuting.Orientation = Orientation.Horizontal;
            // 
            // CantainerSQLExecuting.Panel1
            // 
            CantainerSQLExecuting.Panel1.Controls.Add(rtbxSql);
            // 
            // CantainerSQLExecuting.Panel2
            // 
            CantainerSQLExecuting.Panel2.Controls.Add(tbc_ExecuteSqlResult);
            CantainerSQLExecuting.Size = new Size(896, 822);
            CantainerSQLExecuting.SplitterDistance = 331;
            CantainerSQLExecuting.SplitterIncrement = 5;
            CantainerSQLExecuting.SplitterWidth = 10;
            CantainerSQLExecuting.TabIndex = 0;
            // 
            // rtbxSql
            // 
            rtbxSql.AllowDrop = true;
            rtbxSql.Dock = DockStyle.Fill;
            rtbxSql.Font = new Font("Courier New", 10F);
            rtbxSql.IsReadOnly = false;
            rtbxSql.Location = new Point(0, 0);
            rtbxSql.Margin = new Padding(4, 5, 4, 5);
            rtbxSql.Name = "rtbxSql";
            rtbxSql.Size = new Size(896, 331);
            rtbxSql.TabIndex = 3;
            rtbxSql.Text = "SELECT";
            // 
            // tbc_ExecuteSqlResult
            // 
            tbc_ExecuteSqlResult.Controls.Add(tpgGrid);
            tbc_ExecuteSqlResult.Controls.Add(tpgMsg);
            tbc_ExecuteSqlResult.Dock = DockStyle.Fill;
            tbc_ExecuteSqlResult.Location = new Point(0, 0);
            tbc_ExecuteSqlResult.Margin = new Padding(4, 5, 4, 5);
            tbc_ExecuteSqlResult.Name = "tbc_ExecuteSqlResult";
            tbc_ExecuteSqlResult.SelectedIndex = 0;
            tbc_ExecuteSqlResult.Size = new Size(896, 481);
            tbc_ExecuteSqlResult.TabIndex = 2;
            // 
            // tpgGrid
            // 
            tpgGrid.Controls.Add(dgvExecuteSql);
            tpgGrid.Location = new Point(4, 29);
            tpgGrid.Margin = new Padding(4, 5, 4, 5);
            tpgGrid.Name = "tpgGrid";
            tpgGrid.Padding = new Padding(4, 5, 4, 5);
            tpgGrid.Size = new Size(888, 448);
            tpgGrid.TabIndex = 0;
            tpgGrid.Text = "Grid";
            tpgGrid.UseVisualStyleBackColor = true;
            // 
            // dgvExecuteSql
            // 
            dgvExecuteSql.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvExecuteSql.Dock = DockStyle.Fill;
            dgvExecuteSql.Location = new Point(4, 5);
            dgvExecuteSql.Margin = new Padding(4, 5, 4, 5);
            dgvExecuteSql.Name = "dgvExecuteSql";
            dgvExecuteSql.RowHeadersWidth = 51;
            dgvExecuteSql.RowTemplate.Height = 24;
            dgvExecuteSql.ShowCellErrors = false;
            dgvExecuteSql.Size = new Size(880, 438);
            dgvExecuteSql.TabIndex = 0;
            dgvExecuteSql.DataError += dgvExecuteSql_DataError;
            // 
            // tpgMsg
            // 
            tpgMsg.Controls.Add(panel1);
            tpgMsg.Location = new Point(4, 29);
            tpgMsg.Margin = new Padding(4, 5, 4, 5);
            tpgMsg.Name = "tpgMsg";
            tpgMsg.Padding = new Padding(4, 5, 4, 5);
            tpgMsg.Size = new Size(888, 448);
            tpgMsg.TabIndex = 1;
            tpgMsg.Text = "Message";
            tpgMsg.UseVisualStyleBackColor = true;
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel1.Controls.Add(lblExecuteRlt);
            panel1.Location = new Point(4, 5);
            panel1.Margin = new Padding(4, 5, 4, 5);
            panel1.Name = "panel1";
            panel1.Size = new Size(879, 428);
            panel1.TabIndex = 4;
            // 
            // lblExecuteRlt
            // 
            lblExecuteRlt.Dock = DockStyle.Fill;
            lblExecuteRlt.ForeColor = Color.Red;
            lblExecuteRlt.Location = new Point(0, 0);
            lblExecuteRlt.Margin = new Padding(4, 0, 4, 0);
            lblExecuteRlt.Name = "lblExecuteRlt";
            lblExecuteRlt.Size = new Size(879, 428);
            lblExecuteRlt.TabIndex = 2;
            lblExecuteRlt.Text = "Message";
            // 
            // SQLDevlop
            // 
            AllowDrop = true;
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1222, 822);
            Controls.Add(splitContainer1);
            Margin = new Padding(4, 5, 4, 5);
            Name = "SQLDevlop";
            Text = "SQLDev";
            Load += SQLDevlop_Load;
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            CantainerSQLExecuting.Panel1.ResumeLayout(false);
            CantainerSQLExecuting.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)CantainerSQLExecuting).EndInit();
            CantainerSQLExecuting.ResumeLayout(false);
            tbc_ExecuteSqlResult.ResumeLayout(false);
            tpgGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvExecuteSql).EndInit();
            tpgMsg.ResumeLayout(false);
            panel1.ResumeLayout(false);
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.SplitContainer CantainerSQLExecuting;
        private System.Windows.Forms.TabControl tbc_ExecuteSqlResult;
        private System.Windows.Forms.TabPage tpgGrid;
        private System.Windows.Forms.DataGridView dgvExecuteSql;
        private System.Windows.Forms.TabPage tpgMsg;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblExecuteRlt;
        private ICSharpCode.TextEditor.TextEditorControl rtbxSql;
        private TreeView tvResource;
    }
}