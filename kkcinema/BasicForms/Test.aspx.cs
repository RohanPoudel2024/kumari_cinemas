using System;
using System.Data;
using System.Web.UI;
using Oracle.ManagedDataAccess.Client;

namespace kkcinema
{
    public partial class Test : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadUsers();
            }
        }

        private void LoadUsers()
        {
            string connStr = "User Id=kumaricinemas;Password=hello;Data Source=10.211.55.2:1521/ORCLPDB1;";

            try
            {
                using (var conn = new OracleConnection(connStr))
                {
                    conn.Open();
                    lblMessage.Text = "Oracle connected successfully. Displaying all users:";
                    lblMessage.CssClass = "text-success";

                    // Query to get all users - adjust the table name and columns as needed
                    string query = "SELECT * FROM USERS ORDER BY 1";

                    using (var cmd = new OracleCommand(query, conn))
                    {
                        using (var adapter = new OracleDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);

                            gvUsers.DataSource = dt;
                            gvUsers.DataBind();

                            lblMessage.Text += $"<br/><br/>Total users found: {dt.Rows.Count}";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error: " + ex.Message;
                lblMessage.CssClass = "text-danger";
            }
        }
    }
}
