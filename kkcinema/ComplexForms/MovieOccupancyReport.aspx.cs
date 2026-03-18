using System;
using System.Configuration;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using Oracle.ManagedDataAccess.Client;

namespace kkcinema
{
    public partial class MovieOccupancyReport : System.Web.UI.Page
    {
        private string connectionString = ConfigurationManager.ConnectionStrings["OracleConnection"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadMovieDropdown();
                pnlResults.Visible = false;
                pnlNoSelection.Visible = true;
            }
        }

        private void LoadMovieDropdown()
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    string query = "SELECT MOVIE_ID, TITLE FROM MOVIE ORDER BY TITLE";
                    OracleDataAdapter adapter = new OracleDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    ddlMovie.DataSource = dt;
                    ddlMovie.DataTextField = "TITLE";
                    ddlMovie.DataValueField = "MOVIE_ID";
                    ddlMovie.DataBind();
                    ddlMovie.Items.Insert(0, new ListItem("-- Select Movie --", "0"));
                }
            }
            catch (Exception ex)
            {
                ShowError("Error loading movies: " + ex.Message);
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                if (ddlMovie.SelectedValue == "0")
                {
                    ShowError("Please select a movie.");
                    return;
                }

                int movieId = Convert.ToInt32(ddlMovie.SelectedValue);
                LoadMovieOccupancy(movieId);
                pnlResults.Visible = true;
                pnlNoSelection.Visible = false;
            }
            catch (Exception ex)
            {
                ShowError("Error searching occupancy: " + ex.Message);
            }
        }

        private void LoadMovieOccupancy(int movieId)
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    string query = @"
                        SELECT
                          th.city_location,
                          th.theater_name,
                          h.hall_id,
                          h.hall_name,
                          h.hall_capacity,
                          COUNT(t.ticket_id) AS paid_tickets,
                          ROUND((COUNT(t.ticket_id) / h.hall_capacity) * 100, 2) AS occupancy_percent
                        FROM movie m
                        JOIN showtime st ON st.movie_id = m.movie_id
                        JOIN hall h ON h.hall_id = st.hall_id
                        JOIN theater th ON th.theater_id = h.theater_id
                        JOIN ticket t ON t.showtime_id = st.showtime_id
                        JOIN booking b ON b.booking_id = t.booking_id
                        WHERE m.movie_id = :p_movie_id
                          AND b.booking_status = 'PAID'
                        GROUP BY
                          th.city_location, th.theater_name,
                          h.hall_id, h.hall_name, h.hall_capacity
                        ORDER BY occupancy_percent DESC
                        FETCH FIRST 3 ROWS ONLY";

                    OracleCommand cmd = new OracleCommand(query, conn);
                    cmd.Parameters.Add(":p_movie_id", OracleDbType.Int32).Value = movieId;

                    OracleDataAdapter adapter = new OracleDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    gvOccupancy.DataSource = dt;
                    gvOccupancy.DataBind();

                    lblResultCount.Text = $"Total Records: {dt.Rows.Count}";

                    // Calculate summary statistics
                    if (dt.Rows.Count > 0)
                    {
                        decimal totalOccupancy = 0;
                        int totalTickets = 0;
                        int totalCapacity = 0;

                        foreach (DataRow row in dt.Rows)
                        {
                            totalOccupancy += Convert.ToDecimal(row["occupancy_percent"]);
                            totalTickets += Convert.ToInt32(row["paid_tickets"]);
                            totalCapacity += Convert.ToInt32(row["hall_capacity"]);
                        }

                        decimal avgOccupancy = totalOccupancy / dt.Rows.Count;
                        lblAvgOccupancy.Text = avgOccupancy.ToString("F2") + "%";
                        lblTotalTickets.Text = totalTickets.ToString();
                        lblTotalCapacity.Text = totalCapacity.ToString();
                    }

                    lblError.Visible = false;
                }
            }
            catch (Exception ex)
            {
                ShowError("Error loading occupancy data: " + ex.Message);
                pnlResults.Visible = false;
                pnlNoSelection.Visible = true;
            }
        }

        private void ShowError(string message)
        {
            lblError.Text = message;
            lblError.Visible = true;
        }
    }
}
