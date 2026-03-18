using System;
using System.Configuration;
using System.Web.UI;
using Oracle.ManagedDataAccess.Client;

namespace kkcinema
{
    public partial class AdminDashboard : System.Web.UI.Page
    {
        private string connectionString = ConfigurationManager.ConnectionStrings["OracleConnection"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CheckDatabaseConnection();
                LoadStatistics();
                lblLastRefresh.Text = DateTime.Now.ToString("MMM d, yyyy HH:mm:ss");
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
                    lblConnectionStatusDetail.Text = "Connected";
                }
            }
            catch (Exception ex)
            {
                lblConnectionStatus.Text = "🔴 Disconnected";
                lblConnectionStatus.CssClass = "badge bg-danger fs-6";
                lblConnectionStatusDetail.Text = "Disconnected";
                lblConnectionStatusDetail.ToolTip = ex.Message;
            }
        }

        private void LoadStatistics()
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();

                    // User count
                    using (OracleCommand cmd = new OracleCommand("SELECT COUNT(*) FROM USERS", conn))
                    {
                        object result = cmd.ExecuteScalar();
                        lblUserCount.Text = result != null ? result.ToString() : "0";
                    }

                    // Hall count
                    using (OracleCommand cmd = new OracleCommand("SELECT COUNT(*) FROM HALL", conn))
                    {
                        object result = cmd.ExecuteScalar();
                        lblHallCount.Text = result != null ? result.ToString() : "0";
                    }

                    // Active movie count
                    using (OracleCommand cmd = new OracleCommand("SELECT COUNT(DISTINCT m.MOVIE_ID) FROM MOVIE m JOIN SHOWTIME st ON st.MOVIE_ID = m.MOVIE_ID WHERE st.SHOW_DATE >= TRUNC(SYSDATE)", conn))
                    {
                        object result = cmd.ExecuteScalar();
                        lblMovieCount.Text = result != null ? result.ToString() : "0";
                    }

                    // Booking count this month
                    using (OracleCommand cmd = new OracleCommand("SELECT COUNT(*) FROM BOOKING WHERE TRUNC(BOOKING_DATE) >= TRUNC(SYSDATE, 'MONTH')", conn))
                    {
                        object result = cmd.ExecuteScalar();
                        lblBookingCount.Text = result != null ? result.ToString() : "0";
                    }
                }
            }
            catch
            {
                lblUserCount.Text = "N/A";
                lblHallCount.Text = "N/A";
                lblMovieCount.Text = "N/A";
                lblBookingCount.Text = "N/A";
            }
        }
    }
}
