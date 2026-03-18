using System;
using System.Configuration;
using System.Data;
using System.Web.UI;
using Oracle.ManagedDataAccess.Client;

namespace kkcinema
{
    public partial class Index : System.Web.UI.Page
    {
        private string connectionString = ConfigurationManager.ConnectionStrings["OracleConnection"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadFeaturedMovies();
                LoadLocations();
                LoadStatistics();
            }
        }

        private void LoadFeaturedMovies()
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    string query = @"
                        SELECT MOVIE_ID, TITLE, GENRE, LANGUAGE, DURATION, RELEASE_DATE
                        FROM MOVIE
                        WHERE RELEASE_DATE >= SYSDATE - 30
                        ORDER BY RELEASE_DATE DESC
                        FETCH FIRST 8 ROWS ONLY";

                    OracleDataAdapter adapter = new OracleDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    if (dt.Rows.Count > 0)
                    {
                        rptFeaturedMovies.DataSource = dt;
                        rptFeaturedMovies.DataBind();
                        pnlLoading.Visible = false;
                    }
                }
            }
            catch (Exception ex)
            {
                pnlLoading.Visible = true;
            }
        }

        private void LoadLocations()
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    string query = "SELECT THEATER_ID, THEATER_NAME, CITY_LOCATION, CONTACT_NO FROM THEATER ORDER BY CITY_LOCATION, THEATER_NAME";
                    OracleDataAdapter adapter = new OracleDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    rptLocations.DataSource = dt;
                    rptLocations.DataBind();
                }
            }
            catch { }
        }

        private void LoadStatistics()
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();

                    // Theater count
                    using (OracleCommand cmd = new OracleCommand("SELECT COUNT(DISTINCT THEATER_ID) FROM THEATER", conn))
                    {
                        object result = cmd.ExecuteScalar();
                        lblTheaterCount.Text = result != null ? result.ToString() : "0";
                    }

                    // Movie count
                    using (OracleCommand cmd = new OracleCommand("SELECT COUNT(*) FROM MOVIE", conn))
                    {
                        object result = cmd.ExecuteScalar();
                        lblMovieCount.Text = result != null ? result.ToString() : "0";
                    }

                    // Showtime count
                    using (OracleCommand cmd = new OracleCommand("SELECT COUNT(*) FROM SHOWTIME WHERE SHOW_DATE >= TRUNC(SYSDATE)", conn))
                    {
                        object result = cmd.ExecuteScalar();
                        lblShowtimeCount.Text = result != null ? result.ToString() : "0";
                    }

                    // Ticket/Booking count
                    using (OracleCommand cmd = new OracleCommand("SELECT COUNT(*) FROM BOOKING WHERE BOOKING_DATE >= TRUNC(SYSDATE) - 30", conn))
                    {
                        object result = cmd.ExecuteScalar();
                        lblTicketCount.Text = result != null ? result.ToString() : "0";
                    }
                }
            }
            catch { }
        }
    }
}
