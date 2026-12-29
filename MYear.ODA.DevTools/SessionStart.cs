namespace MYear.ODA.DevTools
{
    public partial class SessionStart : Form
    {
        // Connection strings are kept in memory only. Passwords are never written
        // to ConnectString.json or any other plaintext history file.
        readonly List<string> _ConnectString = new List<string>();
        public SessionStart()
        {
            InitializeComponent();
            this.cbbx_database.DataSource = new BindingSource(Adapters.DBAccessDict,null);
            this.cbbx_database.DisplayMember = "Key";
            this.cbbx_database.ValueMember = "Key";
            this.cbbxConnectstring.DataSource = _ConnectString;
        }

        private void cbbx_database_SelectedIndexChanged(object sender, EventArgs e)
        {
            var rtl = Adapters.GetDbDescript(this.cbbx_database.Text);
            cbbxConnectstring.Text = rtl.conn;
            this.lblExecuteRlt.Text = rtl.comment;
        }

        private void btn_connect_Click(object sender, EventArgs e)
        {
            try
            {
                ODA.DBAccess dbAccess = Adapters.InstanceDBAccess(this.cbbx_database.Text, this.cbbxConnectstring.Text);
                if (dbAccess == null)
                    throw new InvalidOperationException("请选择受支持的数据库类型。");
                try
                {
                    // Fail before publishing global state if the connection cannot be opened.
                    dbAccess.GetUserTables();
                }
                catch
                {
                    dbAccess.Dispose();
                    throw;
                }
                CurrentDatabase.SetDBAccess(dbAccess);
                if (!_ConnectString.Contains(this.cbbxConnectstring.Text))
                {
                    _ConnectString.Add(this.cbbxConnectstring.Text);
                }
                this.Close();
            }
            catch (Exception ex)
            {
                CurrentDatabase.SetDBAccess(null);
                this.lblExecuteRlt.Text = "Create DataSource Error : " + ex.Message;
            }
        }
    }
}
