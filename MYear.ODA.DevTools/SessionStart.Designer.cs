namespace MYear.ODA.DevTools
{
    partial class SessionStart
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SessionStart));
            btn_connect = new Button();
            lbl_connect_string = new Label();
            cbbx_database = new ComboBox();
            lbl_database = new Label();
            lblExecuteRlt = new Label();
            cbbxConnectstring = new ComboBox();
            SuspendLayout();
            // 
            // btn_connect
            // 
            btn_connect.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btn_connect.Image = (Image)resources.GetObject("btn_connect.Image");
            btn_connect.Location = new Point(814, 3);
            btn_connect.Margin = new Padding(4, 5, 4, 5);
            btn_connect.Name = "btn_connect";
            btn_connect.Size = new Size(112, 80);
            btn_connect.TabIndex = 21;
            btn_connect.Text = "Connect";
            btn_connect.TextAlign = ContentAlignment.BottomCenter;
            btn_connect.Click += btn_connect_Click;
            // 
            // lbl_connect_string
            // 
            lbl_connect_string.Location = new Point(18, 48);
            lbl_connect_string.Margin = new Padding(4, 0, 4, 0);
            lbl_connect_string.Name = "lbl_connect_string";
            lbl_connect_string.Size = new Size(122, 38);
            lbl_connect_string.TabIndex = 25;
            lbl_connect_string.Text = "Connect String";
            // 
            // cbbx_database
            // 
            cbbx_database.DropDownStyle = ComboBoxStyle.DropDownList;
            cbbx_database.Location = new Point(171, 10);
            cbbx_database.Margin = new Padding(4, 5, 4, 5);
            cbbx_database.Name = "cbbx_database";
            cbbx_database.Size = new Size(180, 28);
            cbbx_database.TabIndex = 23;
            cbbx_database.SelectedIndexChanged += cbbx_database_SelectedIndexChanged;
            // 
            // lbl_database
            // 
            lbl_database.Location = new Point(18, 15);
            lbl_database.Margin = new Padding(4, 0, 4, 0);
            lbl_database.Name = "lbl_database";
            lbl_database.Size = new Size(144, 33);
            lbl_database.TabIndex = 22;
            lbl_database.Text = "DataBase";
            // 
            // lblExecuteRlt
            // 
            lblExecuteRlt.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblExecuteRlt.ForeColor = Color.Red;
            lblExecuteRlt.Location = new Point(0, 88);
            lblExecuteRlt.Margin = new Padding(4, 0, 4, 0);
            lblExecuteRlt.Name = "lblExecuteRlt";
            lblExecuteRlt.Size = new Size(927, 275);
            lblExecuteRlt.TabIndex = 26;
            lblExecuteRlt.Text = "Message";
            // 
            // cbbxConnectstring
            // 
            cbbxConnectstring.FormattingEnabled = true;
            cbbxConnectstring.Location = new Point(171, 50);
            cbbxConnectstring.Margin = new Padding(4, 5, 4, 5);
            cbbxConnectstring.Name = "cbbxConnectstring";
            cbbxConnectstring.Size = new Size(632, 28);
            cbbxConnectstring.TabIndex = 27;
            cbbxConnectstring.Text = "Connecting String...";
            // 
            // SessionStart
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(927, 365);
            Controls.Add(cbbxConnectstring);
            Controls.Add(lblExecuteRlt);
            Controls.Add(btn_connect);
            Controls.Add(lbl_connect_string);
            Controls.Add(cbbx_database);
            Controls.Add(lbl_database);
            Margin = new Padding(4, 5, 4, 5);
            Name = "SessionStart";
            Text = "Session";
            ResumeLayout(false);
        }

        #endregion

        private Button btn_connect;
        private Label lbl_connect_string;
        private ComboBox cbbx_database;
        private Label lbl_database;
        private Label lblExecuteRlt;
        private ComboBox cbbxConnectstring;
    }
}