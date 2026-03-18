using System;
using System.Web.UI;
using Oracle.ManagedDataAccess.Client;
using System.Configuration;

namespace kkcinema
{
    public partial class SimpleWebForm : System.Web.UI.Page
    {
        private string connectionString = ConfigurationManager.ConnectionStrings["OracleConnection"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CheckDatabaseConnection();
                LoadStatistics();
            }
        }

        private void CheckDatabaseConnection()
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();
                    lblConnectionStatus.Text = "🟢 Connected";
                    lblConnectionStatus.CssClass = "badge bg-success fs-6";
                }
            }
            catch (Exception ex)
            {
                lblConnectionStatus.Text = "🔴 Disconnected";
                lblConnectionStatus.CssClass = "badge bg-danger fs-6";
                lblConnectionStatus.ToolTip = ex.Message;
            }
        }

        private void LoadStatistics()
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();

                    // Get user count
                    using (OracleCommand cmd = new OracleCommand("SELECT COUNT(*) FROM USERS", conn))
                    {
                        object result = cmd.ExecuteScalar();
                        lblUserCount.Text = result != null ? result.ToString() : "0";
                    }

                    // Get theater count
                    using (OracleCommand cmd = new OracleCommand("SELECT COUNT(*) FROM THEATER", conn))
                    {
                        object result = cmd.ExecuteScalar();
                        lblTheaterCount.Text = result != null ? result.ToString() : "0";
                    }

                    // Get hall count
                    using (OracleCommand cmd = new OracleCommand("SELECT COUNT(*) FROM HALL", conn))
                    {
                        object result = cmd.ExecuteScalar();
                        lblHallCount.Text = result != null ? result.ToString() : "0";
                    }

                    // Get movie count
                    using (OracleCommand cmd = new OracleCommand("SELECT COUNT(*) FROM MOVIE", conn))
                    {
                        object result = cmd.ExecuteScalar();
                        lblMovieCount.Text = result != null ? result.ToString() : "0";
                    }

                    // Get showtime count
                    using (OracleCommand cmd = new OracleCommand("SELECT COUNT(*) FROM SHOWTIME", conn))
                    {
                        object result = cmd.ExecuteScalar();
                        lblShowtimeCount.Text = result != null ? result.ToString() : "0";
                    }

                    // Get ticket count
                    using (OracleCommand cmd = new OracleCommand("SELECT COUNT(*) FROM TICKET", conn))
                    {
                        object result = cmd.ExecuteScalar();
                        lblTicketCount.Text = result != null ? result.ToString() : "0";
                    }
                }
            }
            catch (Exception ex)
            {
                // If there's an error loading statistics, set all to N/A
                lblUserCount.Text = "N/A";
                lblTheaterCount.Text = "N/A";
                lblHallCount.Text = "N/A";
                lblMovieCount.Text = "N/A";
                lblShowtimeCount.Text = "N/A";
                lblTicketCount.Text = "N/A";
            }
        }
    }
}
