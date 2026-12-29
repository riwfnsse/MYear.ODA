namespace MYear.ODA.DevTools
{
    partial class ToolMain
    {
        /// <summary>
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ToolMain));
            menuStrip = new MenuStrip();
            fileMenu = new ToolStripMenuItem();
            mncNewConnect = new ToolStripMenuItem();
            toolStripSeparator5 = new ToolStripSeparator();
            mncQueryWm = new ToolStripMenuItem();
            mncORMCreateWm = new ToolStripMenuItem();
            mncDBCopyWm = new ToolStripMenuItem();
            toolStripSeparator3 = new ToolStripSeparator();
            mncExcuteSQL = new ToolStripMenuItem();
            mncRefresh = new ToolStripMenuItem();
            mncORMCodeCreate = new ToolStripMenuItem();
            mncORMCodeSave = new ToolStripMenuItem();
            mncDBConnectTest = new ToolStripMenuItem();
            mncDBCopy = new ToolStripMenuItem();
            toolStripSeparator4 = new ToolStripSeparator();
            exitToolStripMenuItem = new ToolStripMenuItem();
            viewMenu = new ToolStripMenuItem();
            toolBarToolStripMenuItem = new ToolStripMenuItem();
            statusBarToolStripMenuItem = new ToolStripMenuItem();
            windowsMenu = new ToolStripMenuItem();
            newWindowToolStripMenuItem = new ToolStripMenuItem();
            cascadeToolStripMenuItem = new ToolStripMenuItem();
            tileVerticalToolStripMenuItem = new ToolStripMenuItem();
            tileHorizontalToolStripMenuItem = new ToolStripMenuItem();
            closeAllToolStripMenuItem = new ToolStripMenuItem();
            arrangeIconsToolStripMenuItem = new ToolStripMenuItem();
            toolStrip = new ToolStrip();
            tlbrExecuteSQL = new ToolStripButton();
            tlbrDBRefresh = new ToolStripButton();
            tlbrSqlFormat = new ToolStripButton();
            toolStripSeparator2 = new ToolStripSeparator();
            tlbrORMCodeCreate = new ToolStripButton();
            tlbrORMCodeSave = new ToolStripButton();
            toolStripSeparator1 = new ToolStripSeparator();
            tlbrDBConnectTest = new ToolStripButton();
            tlbrDBCopy = new ToolStripButton();
            statusStrip = new StatusStrip();
            toolStripStatusLabel = new ToolStripStatusLabel();
            menuStrip.SuspendLayout();
            toolStrip.SuspendLayout();
            statusStrip.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip
            // 
            menuStrip.ImageScalingSize = new Size(20, 20);
            menuStrip.Items.AddRange(new ToolStripItem[] { fileMenu, viewMenu, windowsMenu });
            menuStrip.Location = new Point(0, 0);
            menuStrip.MdiWindowListItem = windowsMenu;
            menuStrip.Name = "menuStrip";
            menuStrip.Padding = new Padding(9, 4, 0, 4);
            menuStrip.Size = new Size(948, 32);
            menuStrip.TabIndex = 0;
            menuStrip.Text = "MenuStrip";
            // 
            // fileMenu
            // 
            fileMenu.DropDownItems.AddRange(new ToolStripItem[] { mncNewConnect, toolStripSeparator5, mncQueryWm, mncORMCreateWm, mncDBCopyWm, toolStripSeparator3, mncExcuteSQL, mncRefresh, mncORMCodeCreate, mncORMCodeSave, mncDBConnectTest, mncDBCopy, toolStripSeparator4, exitToolStripMenuItem });
            fileMenu.ImageTransparentColor = SystemColors.ActiveBorder;
            fileMenu.Name = "fileMenu";
            fileMenu.Size = new Size(71, 24);
            fileMenu.Text = "文件(&F)";
            // 
            // mncNewConnect
            // 
            mncNewConnect.Name = "mncNewConnect";
            mncNewConnect.Size = new Size(245, 26);
            mncNewConnect.Text = "连接数据库";
            mncNewConnect.Click += mncNewConnect_Click;
            // 
            // toolStripSeparator5
            // 
            toolStripSeparator5.Name = "toolStripSeparator5";
            toolStripSeparator5.Size = new Size(242, 6);
            // 
            // mncQueryWm
            // 
            mncQueryWm.Image = (Image)resources.GetObject("mncQueryWm.Image");
            mncQueryWm.Name = "mncQueryWm";
            mncQueryWm.ShortcutKeys = Keys.Control | Keys.Q;
            mncQueryWm.Size = new Size(245, 26);
            mncQueryWm.Text = "SQL查询(&Q)";
            mncQueryWm.Click += ShowNewForm_SQLDevlop;
            // 
            // mncORMCreateWm
            // 
            mncORMCreateWm.Name = "mncORMCreateWm";
            mncORMCreateWm.ShortcutKeys = Keys.Control | Keys.N;
            mncORMCreateWm.Size = new Size(245, 26);
            mncORMCreateWm.Text = "ORM代码(&N)";
            mncORMCreateWm.Click += ShowNewForm_ORMCode;
            // 
            // mncDBCopyWm
            // 
            mncDBCopyWm.Name = "mncDBCopyWm";
            mncDBCopyWm.ShortcutKeys = Keys.Control | Keys.D;
            mncDBCopyWm.Size = new Size(245, 26);
            mncDBCopyWm.Text = "数据库复制(&D)";
            mncDBCopyWm.Click += ShowNewForm_DBCopy;
            // 
            // toolStripSeparator3
            // 
            toolStripSeparator3.Name = "toolStripSeparator3";
            toolStripSeparator3.Size = new Size(242, 6);
            // 
            // mncExcuteSQL
            // 
            mncExcuteSQL.Name = "mncExcuteSQL";
            mncExcuteSQL.ShortcutKeys = Keys.Control | Keys.E;
            mncExcuteSQL.Size = new Size(245, 26);
            mncExcuteSQL.Text = "执行";
            // 
            // mncRefresh
            // 
            mncRefresh.Name = "mncRefresh";
            mncRefresh.ShortcutKeys = Keys.Control | Keys.R;
            mncRefresh.Size = new Size(245, 26);
            mncRefresh.Text = "刷新";
            // 
            // mncORMCodeCreate
            // 
            mncORMCodeCreate.Name = "mncORMCodeCreate";
            mncORMCodeCreate.Size = new Size(245, 26);
            mncORMCodeCreate.Text = "生成";
            // 
            // mncORMCodeSave
            // 
            mncORMCodeSave.ImageTransparentColor = Color.Black;
            mncORMCodeSave.Name = "mncORMCodeSave";
            mncORMCodeSave.ShortcutKeys = Keys.Control | Keys.S;
            mncORMCodeSave.Size = new Size(245, 26);
            mncORMCodeSave.Text = "保存(&S)";
            // 
            // mncDBConnectTest
            // 
            mncDBConnectTest.Name = "mncDBConnectTest";
            mncDBConnectTest.Size = new Size(245, 26);
            mncDBConnectTest.Text = "连接测试";
            // 
            // mncDBCopy
            // 
            mncDBCopy.Name = "mncDBCopy";
            mncDBCopy.Size = new Size(245, 26);
            mncDBCopy.Text = "数据库复制";
            // 
            // toolStripSeparator4
            // 
            toolStripSeparator4.Name = "toolStripSeparator4";
            toolStripSeparator4.Size = new Size(242, 6);
            // 
            // exitToolStripMenuItem
            // 
            exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            exitToolStripMenuItem.Size = new Size(245, 26);
            exitToolStripMenuItem.Text = "退出(&X)";
            exitToolStripMenuItem.Click += ExitToolsStripMenuItem_Click;
            // 
            // viewMenu
            // 
            viewMenu.DropDownItems.AddRange(new ToolStripItem[] { toolBarToolStripMenuItem, statusBarToolStripMenuItem });
            viewMenu.Name = "viewMenu";
            viewMenu.Size = new Size(73, 24);
            viewMenu.Text = "视图(&V)";
            // 
            // toolBarToolStripMenuItem
            // 
            toolBarToolStripMenuItem.Checked = true;
            toolBarToolStripMenuItem.CheckOnClick = true;
            toolBarToolStripMenuItem.CheckState = CheckState.Checked;
            toolBarToolStripMenuItem.Name = "toolBarToolStripMenuItem";
            toolBarToolStripMenuItem.Size = new Size(156, 26);
            toolBarToolStripMenuItem.Text = "工具栏(&T)";
            toolBarToolStripMenuItem.Click += ToolBarToolStripMenuItem_Click;
            // 
            // statusBarToolStripMenuItem
            // 
            statusBarToolStripMenuItem.Checked = true;
            statusBarToolStripMenuItem.CheckOnClick = true;
            statusBarToolStripMenuItem.CheckState = CheckState.Checked;
            statusBarToolStripMenuItem.Name = "statusBarToolStripMenuItem";
            statusBarToolStripMenuItem.Size = new Size(156, 26);
            statusBarToolStripMenuItem.Text = "状态栏(&S)";
            statusBarToolStripMenuItem.Click += StatusBarToolStripMenuItem_Click;
            // 
            // windowsMenu
            // 
            windowsMenu.DropDownItems.AddRange(new ToolStripItem[] { newWindowToolStripMenuItem, cascadeToolStripMenuItem, tileVerticalToolStripMenuItem, tileHorizontalToolStripMenuItem, closeAllToolStripMenuItem, arrangeIconsToolStripMenuItem });
            windowsMenu.Name = "windowsMenu";
            windowsMenu.Size = new Size(78, 24);
            windowsMenu.Text = "窗口(&W)";
            // 
            // newWindowToolStripMenuItem
            // 
            newWindowToolStripMenuItem.Name = "newWindowToolStripMenuItem";
            newWindowToolStripMenuItem.Size = new Size(174, 26);
            newWindowToolStripMenuItem.Text = "新建窗口(&N)";
            newWindowToolStripMenuItem.Click += ShowNewForm_SQLDevlop;
            // 
            // cascadeToolStripMenuItem
            // 
            cascadeToolStripMenuItem.Name = "cascadeToolStripMenuItem";
            cascadeToolStripMenuItem.Size = new Size(174, 26);
            cascadeToolStripMenuItem.Text = "层叠(&C)";
            cascadeToolStripMenuItem.Click += CascadeToolStripMenuItem_Click;
            // 
            // tileVerticalToolStripMenuItem
            // 
            tileVerticalToolStripMenuItem.Name = "tileVerticalToolStripMenuItem";
            tileVerticalToolStripMenuItem.Size = new Size(174, 26);
            tileVerticalToolStripMenuItem.Text = "垂直平铺(&V)";
            tileVerticalToolStripMenuItem.Click += TileVerticalToolStripMenuItem_Click;
            // 
            // tileHorizontalToolStripMenuItem
            // 
            tileHorizontalToolStripMenuItem.Name = "tileHorizontalToolStripMenuItem";
            tileHorizontalToolStripMenuItem.Size = new Size(174, 26);
            tileHorizontalToolStripMenuItem.Text = "水平平铺(&H)";
            tileHorizontalToolStripMenuItem.Click += TileHorizontalToolStripMenuItem_Click;
            // 
            // closeAllToolStripMenuItem
            // 
            closeAllToolStripMenuItem.Name = "closeAllToolStripMenuItem";
            closeAllToolStripMenuItem.Size = new Size(174, 26);
            closeAllToolStripMenuItem.Text = "全部关闭(&L)";
            closeAllToolStripMenuItem.Click += CloseAllToolStripMenuItem_Click;
            // 
            // arrangeIconsToolStripMenuItem
            // 
            arrangeIconsToolStripMenuItem.Name = "arrangeIconsToolStripMenuItem";
            arrangeIconsToolStripMenuItem.Size = new Size(174, 26);
            arrangeIconsToolStripMenuItem.Text = "排列图标(&A)";
            arrangeIconsToolStripMenuItem.Click += ArrangeIconsToolStripMenuItem_Click;
            // 
            // toolStrip
            // 
            toolStrip.ImageScalingSize = new Size(20, 20);
            toolStrip.Items.AddRange(new ToolStripItem[] { tlbrExecuteSQL, tlbrDBRefresh, tlbrSqlFormat, toolStripSeparator2, tlbrORMCodeCreate, tlbrORMCodeSave, toolStripSeparator1, tlbrDBConnectTest, tlbrDBCopy });
            toolStrip.Location = new Point(0, 32);
            toolStrip.Name = "toolStrip";
            toolStrip.Size = new Size(948, 27);
            toolStrip.TabIndex = 1;
            toolStrip.Text = "ToolStrip";
            // 
            // tlbrExecuteSQL
            // 
            tlbrExecuteSQL.DisplayStyle = ToolStripItemDisplayStyle.Image;
            tlbrExecuteSQL.Image = Properties.Resources.selectrigth_16;
            tlbrExecuteSQL.ImageTransparentColor = Color.Magenta;
            tlbrExecuteSQL.Name = "tlbrExecuteSQL";
            tlbrExecuteSQL.Size = new Size(29, 24);
            tlbrExecuteSQL.Text = "执行";
            // 
            // tlbrDBRefresh
            // 
            tlbrDBRefresh.DisplayStyle = ToolStripItemDisplayStyle.Image;
            tlbrDBRefresh.Image = Properties.Resources.database_refresh;
            tlbrDBRefresh.ImageTransparentColor = Color.Magenta;
            tlbrDBRefresh.Name = "tlbrDBRefresh";
            tlbrDBRefresh.Size = new Size(29, 24);
            tlbrDBRefresh.Text = "Refresh";
            // 
            // tlbrSqlFormat
            // 
            tlbrSqlFormat.DisplayStyle = ToolStripItemDisplayStyle.Image;
            tlbrSqlFormat.Image = Properties.Resources.Scripts_16x16;
            tlbrSqlFormat.ImageTransparentColor = Color.Magenta;
            tlbrSqlFormat.Name = "tlbrSqlFormat";
            tlbrSqlFormat.Size = new Size(29, 24);
            tlbrSqlFormat.Text = "格式化";
            // 
            // toolStripSeparator2
            // 
            toolStripSeparator2.Name = "toolStripSeparator2";
            toolStripSeparator2.Size = new Size(6, 27);
            // 
            // tlbrORMCodeCreate
            // 
            tlbrORMCodeCreate.DisplayStyle = ToolStripItemDisplayStyle.Image;
            tlbrORMCodeCreate.Image = Properties.Resources.CSharp_16x16;
            tlbrORMCodeCreate.ImageTransparentColor = Color.Black;
            tlbrORMCodeCreate.Name = "tlbrORMCodeCreate";
            tlbrORMCodeCreate.Size = new Size(29, 24);
            tlbrORMCodeCreate.Text = "生成ORM代码";
            // 
            // tlbrORMCodeSave
            // 
            tlbrORMCodeSave.DisplayStyle = ToolStripItemDisplayStyle.Image;
            tlbrORMCodeSave.Image = Properties.Resources.SaveTo_16x16;
            tlbrORMCodeSave.ImageTransparentColor = Color.Black;
            tlbrORMCodeSave.Name = "tlbrORMCodeSave";
            tlbrORMCodeSave.Size = new Size(29, 24);
            tlbrORMCodeSave.Text = "保存代码";
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(6, 27);
            // 
            // tlbrDBConnectTest
            // 
            tlbrDBConnectTest.DisplayStyle = ToolStripItemDisplayStyle.Image;
            tlbrDBConnectTest.Image = Properties.Resources.SelectDataMember_16x16;
            tlbrDBConnectTest.ImageTransparentColor = Color.Magenta;
            tlbrDBConnectTest.Name = "tlbrDBConnectTest";
            tlbrDBConnectTest.Size = new Size(29, 24);
            tlbrDBConnectTest.Text = "连接测试";
            // 
            // tlbrDBCopy
            // 
            tlbrDBCopy.DisplayStyle = ToolStripItemDisplayStyle.Image;
            tlbrDBCopy.Image = Properties.Resources.Apply_16x16;
            tlbrDBCopy.ImageTransparentColor = Color.Magenta;
            tlbrDBCopy.Name = "tlbrDBCopy";
            tlbrDBCopy.Size = new Size(29, 24);
            tlbrDBCopy.Text = "数据库复制";
            // 
            // statusStrip
            // 
            statusStrip.ImageScalingSize = new Size(20, 20);
            statusStrip.Items.AddRange(new ToolStripItem[] { toolStripStatusLabel });
            statusStrip.Location = new Point(0, 670);
            statusStrip.Name = "statusStrip";
            statusStrip.Padding = new Padding(1, 0, 21, 0);
            statusStrip.Size = new Size(948, 26);
            statusStrip.TabIndex = 2;
            statusStrip.Text = "StatusStrip";
            // 
            // toolStripStatusLabel
            // 
            toolStripStatusLabel.Name = "toolStripStatusLabel";
            toolStripStatusLabel.Size = new Size(39, 20);
            toolStripStatusLabel.Text = "状态";
            // 
            // ToolMain
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(948, 696);
            Controls.Add(statusStrip);
            Controls.Add(toolStrip);
            Controls.Add(menuStrip);
            IsMdiContainer = true;
            MainMenuStrip = menuStrip;
            Margin = new Padding(5);
            Name = "ToolMain";
            Text = "ODA开发工具";
            Shown += ToolMain_Shown;
            menuStrip.ResumeLayout(false);
            menuStrip.PerformLayout();
            toolStrip.ResumeLayout(false);
            toolStrip.PerformLayout();
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
        #endregion


        private MenuStrip menuStrip;
        private ToolStrip toolStrip;
        private StatusStrip statusStrip;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripSeparator toolStripSeparator3;
        private ToolStripSeparator toolStripSeparator4;
        private ToolStripStatusLabel toolStripStatusLabel;
        private ToolStripMenuItem tileHorizontalToolStripMenuItem;
        private ToolStripMenuItem fileMenu;
        private ToolStripMenuItem mncORMCodeSave;
        private ToolStripMenuItem exitToolStripMenuItem;
        private ToolStripMenuItem viewMenu;
        private ToolStripMenuItem toolBarToolStripMenuItem;
        private ToolStripMenuItem statusBarToolStripMenuItem;
        private ToolStripMenuItem windowsMenu;
        private ToolStripMenuItem newWindowToolStripMenuItem;
        private ToolStripMenuItem cascadeToolStripMenuItem;
        private ToolStripMenuItem tileVerticalToolStripMenuItem;
        private ToolStripMenuItem closeAllToolStripMenuItem;
        private ToolStripMenuItem arrangeIconsToolStripMenuItem;
        private ToolStripButton tlbrORMCodeSave;
        private ToolStripButton tlbrORMCodeCreate;
        private ToolStripMenuItem mncQueryWm;
        private ToolStripMenuItem mncORMCreateWm;
        private ToolStripMenuItem mncDBCopyWm;
        private ToolStripMenuItem mncExcuteSQL;
        private ToolStripMenuItem mncORMCodeCreate;
        private ToolStripButton tlbrExecuteSQL;
        private ToolStripSeparator toolStripSeparator2;
        private ToolStripButton tlbrDBConnectTest;
        private ToolStripButton tlbrDBCopy;
        private ToolStripMenuItem mncDBConnectTest;
        private ToolStripMenuItem mncDBCopy;
        private ToolStripMenuItem mncNewConnect;
        private ToolStripSeparator toolStripSeparator5;
        private ToolStripButton tlbrDBRefresh;
        private ToolStripMenuItem mncRefresh;
        private ToolStripButton tlbrSqlFormat;
    }
}



