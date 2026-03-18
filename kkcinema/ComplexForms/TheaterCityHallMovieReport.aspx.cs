using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Oracle.ManagedDataAccess.Client;

namespace kkcinema
{
    public partial class TheaterCityHallMovieReport : System.Web.UI.Page
    {
        private string connectionString = ConfigurationManager.ConnectionStrings["OracleConnection"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadHallDropdown();
                pnlResults.Visible = false;
                pnlNoSelection.Visible = true;
            }
        }

        private void LoadHallDropdown()
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    string query = @"
                        SELECT 
                            h.hall_id,
                            th.city_location || ' - ' || th.theater_name || ' - ' || h.hall_name AS hall_display
                        FROM hall h
                        JOIN theater th ON th.theater_id = h.theater_id
                        ORDER BY th.city_location, th.theater_name, h.hall_name";
                    
                    OracleDataAdapter adapter = new OracleDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    ddlHall.DataSource = dt;
                    ddlHall.DataTextField = "hall_display";
                    ddlHall.DataValueField = "hall_id";
                    ddlHall.DataBind();
                    ddlHall.Items.Insert(0, new ListItem("-- Select Hall --", "0"));
                }
            }
            catch (Exception ex)
            {
                ShowError("Error loading halls: " + ex.Message);
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                if (ddlHall.SelectedValue == "0")
                {
                    ShowError("Please select a hall.");
                    return;
                }

                int hallId = Convert.ToInt32(ddlHall.SelectedValue);
                LoadHallMovies(hallId);
                pnlResults.Visible = true;
                pnlNoSelection.Visible = false;
            }
            catch (Exception ex)
            {
                ShowError("Error searching movies: " + ex.Message);
            }
        }

        private void LoadHallMovies(int hallId)
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    string query = @"
                        SELECT
                          th.theater_id,
                          th.theater_name,
                          th.city_location,
                          h.hall_id,
                          h.hall_name,
                          h.hall_capacity,
                          st.showtime_id,
                          st.show_date,
                          st.show_time,
                          st.ticket_price,
                          st.show_status,
                          m.movie_id,
                          m.title,
                          m.genre,
                          m.language,
                          m.duration
                        FROM theater th
                        JOIN hall h ON h.theater_id = th.theater_id
                        JOIN showtime st ON st.hall_id = h.hall_id
                        JOIN movie m ON m.movie_id = st.movie_id
                        WHERE h.hall_id = :p_hall_id
                        ORDER BY st.show_date DESC, st.show_time";

                    OracleCommand cmd = new OracleCommand(query, conn);
                    cmd.Parameters.Add(":p_hall_id", OracleDbType.Int32).Value = hallId;

                    OracleDataAdapter adapter = new OracleDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    gvHallMovies.DataSource = dt;
                    gvHallMovies.DataBind();

                    BindShowtimeChart(dt);

                    lblResultCount.Text = $"Total Records: {dt.Rows.Count}";
                    lblError.Visible = false;
                }
            }
            catch (Exception ex)
            {
                ShowError("Error loading movies: " + ex.Message);
                pnlResults.Visible = false;
                pnlNoSelection.Visible = true;
            }
        }

        private void BindShowtimeChart(DataTable dt)
        {
            Dictionary<string, int> showtimeByMovie = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

            foreach (DataRow row in dt.Rows)
            {
                string movieTitle = Convert.ToString(row["title"]);
                if (string.IsNullOrWhiteSpace(movieTitle))
                {
                    continue;
                }

                if (showtimeByMovie.ContainsKey(movieTitle))
                {
                    showtimeByMovie[movieTitle]++;
                }
                else
                {
                    showtimeByMovie[movieTitle] = 1;
                }
            }

            JavaScriptSerializer serializer = new JavaScriptSerializer();
            string labelsJson = serializer.Serialize(showtimeByMovie.Keys.ToList());
            string countsJson = serializer.Serialize(showtimeByMovie.Values.ToList());
            string startupScript = $"renderHallMovieChart({labelsJson}, {countsJson});";

            ClientScript.RegisterStartupScript(GetType(), "RenderHallMovieChart", startupScript, true);
        }

        private void ShowError(string message)
        {
            lblError.Text = message;
            lblError.Visible = true;
        }
    }
}
