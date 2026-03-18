using System;
using System.Configuration;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using Oracle.ManagedDataAccess.Client;

namespace kkcinema
{
    public partial class MovieDetail : System.Web.UI.Page
    {
        private string connectionString = ConfigurationManager.ConnectionStrings["OracleConnection"].ConnectionString;
        private int movieId = 0;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Request.QueryString["id"] != null && int.TryParse(Request.QueryString["id"], out movieId))
                {
                    LoadMovieDetail();
                    LoadTheaters();
                    LoadShowtimes();
                }
                else
                {
                    pnlNotFound.Visible = true;
                    pnlMovieDetail.Visible = false;
                }
            }
        }

        private void LoadMovieDetail()
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    string query = "SELECT MOVIE_ID, TITLE, GENRE, LANGUAGE, DURATION, RELEASE_DATE, DESCRIPTION FROM MOVIE WHERE MOVIE_ID = :p_id";
                    OracleCommand cmd = new OracleCommand(query, conn);
                    cmd.Parameters.Add(":p_id", OracleDbType.Int32).Value = movieId;

                    conn.Open();
                    using (OracleDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            lblMovieTitle.Text = reader["TITLE"].ToString();
                            lblGenre.Text = reader["GENRE"] != DBNull.Value ? reader["GENRE"].ToString() : "N/A";
                            lblLanguage.Text = reader["LANGUAGE"] != DBNull.Value ? reader["LANGUAGE"].ToString() : "N/A";
                            lblDuration.Text = reader["DURATION"] != DBNull.Value ? reader["DURATION"].ToString() : "0";
                            lblReleaseDate.Text = reader["RELEASE_DATE"] != DBNull.Value ? ((DateTime)reader["RELEASE_DATE"]).ToString("MMM d, yyyy") : "N/A";
                            lblDescription.Text = reader["DESCRIPTION"] != DBNull.Value ? reader["DESCRIPTION"].ToString() : "No description available";

                            pnlMovieDetail.Visible = true;
                            pnlNotFound.Visible = false;
                        }
                        else
                        {
                            pnlNotFound.Visible = true;
                            pnlMovieDetail.Visible = false;
                        }
                    }
                }
            }
            catch
            {
                pnlNotFound.Visible = true;
                pnlMovieDetail.Visible = false;
            }
        }

        private void LoadTheaters()
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    string query = @"
                        SELECT DISTINCT th.THEATER_ID, th.CITY_LOCATION || ' - ' || th.THEATER_NAME AS theater_display
                        FROM THEATER th
                        JOIN HALL h ON h.THEATER_ID = th.THEATER_ID
                        JOIN SHOWTIME st ON st.HALL_ID = h.HALL_ID
                        WHERE st.MOVIE_ID = :p_movie_id AND st.SHOW_DATE >= TRUNC(SYSDATE)
                        ORDER BY th.CITY_LOCATION, th.THEATER_NAME";

                    OracleCommand cmd = new OracleCommand(query, conn);
                    cmd.Parameters.Add(":p_movie_id", OracleDbType.Int32).Value = movieId;

                    OracleDataAdapter adapter = new OracleDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    ddlTheater.DataSource = dt;
                    ddlTheater.DataTextField = "theater_display";
                    ddlTheater.DataValueField = "THEATER_ID";
                    ddlTheater.DataBind();
                    ddlTheater.Items.Insert(0, new ListItem("-- Select Theater --", "0"));
                }
            }
            catch { }
        }

        protected void ddlTheater_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadHalls();
        }

        private void LoadHalls()
        {
            try
            {
                if (ddlTheater.SelectedValue == "0") return;

                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    string query = @"
                        SELECT DISTINCT h.HALL_ID, h.HALL_NAME || ' (Cap: ' || h.HALL_CAPACITY || ')' AS hall_display
                        FROM HALL h
                        JOIN SHOWTIME st ON st.HALL_ID = h.HALL_ID
                        WHERE st.MOVIE_ID = :p_movie_id 
                          AND h.THEATER_ID = :p_theater_id
                          AND st.SHOW_DATE >= TRUNC(SYSDATE)
                        ORDER BY h.HALL_NAME";

                    OracleCommand cmd = new OracleCommand(query, conn);
                    cmd.Parameters.Add(":p_movie_id", OracleDbType.Int32).Value = movieId;
                    cmd.Parameters.Add(":p_theater_id", OracleDbType.Int32).Value = Convert.ToInt32(ddlTheater.SelectedValue);

                    OracleDataAdapter adapter = new OracleDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    ddlHall.DataSource = dt;
                    ddlHall.DataTextField = "hall_display";
                    ddlHall.DataValueField = "HALL_ID";
                    ddlHall.DataBind();
                    ddlHall.Items.Insert(0, new ListItem("-- Select Hall --", "0"));
                }
            }
            catch { }
        }

        protected void ddlHall_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadShowtimes();
        }

        private void LoadShowtimes()
        {
            try
            {
                string query = @"
                    SELECT 
                        SHOWTIME_ID,
                        SHOW_DATE,
                        SHOW_TIME,
                        TICKET_PRICE,
                        SHOW_STATUS
                    FROM SHOWTIME
                    WHERE MOVIE_ID = :p_movie_id
                      AND SHOW_DATE >= TRUNC(SYSDATE)";

                if (ddlHall.SelectedValue != "0")
                {
                    query += " AND HALL_ID = :p_hall_id";
                }

                query += " ORDER BY SHOW_DATE ASC, SHOW_TIME ASC";

                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    OracleCommand cmd = new OracleCommand(query, conn);
                    cmd.Parameters.Add(":p_movie_id", OracleDbType.Int32).Value = movieId;

                    if (ddlHall.SelectedValue != "0")
                    {
                        cmd.Parameters.Add(":p_hall_id", OracleDbType.Int32).Value = Convert.ToInt32(ddlHall.SelectedValue);
                    }

                    OracleDataAdapter adapter = new OracleDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    gvShowtimes.DataSource = dt;
                    gvShowtimes.DataBind();
                }
            }
            catch { }
        }

        protected void btnBook_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            int showtimeId = Convert.ToInt32(btn.CommandArgument);
            Response.Redirect($"BookingTicket.aspx?showtime={showtimeId}");
        }
    }
}
