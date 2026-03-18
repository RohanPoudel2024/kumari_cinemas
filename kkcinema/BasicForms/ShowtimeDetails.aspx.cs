using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using Oracle.ManagedDataAccess.Client;
using System.Configuration;

namespace kkcinema
{
    public partial class ShowtimeDetails : System.Web.UI.Page
    {
        private string connectionString = ConfigurationManager.ConnectionStrings["OracleConnection"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadDropdowns();
                BindGrid();
                btnUpdate.Enabled = false;
            }
        }

        private void LoadDropdowns()
        {
            LoadMovieDropdown();
            LoadHallDropdown();
            LoadHolidayPricingDropdown();
            LoadHallFilterDropdown();
        }

        private void LoadHallFilterDropdown()
        {
            using (OracleConnection conn = new OracleConnection(connectionString))
            {
                string query = @"SELECT h.HALL_ID, h.HALL_NAME || ' - ' || t.THEATER_NAME || ' (' || t.CITY_LOCATION || ')' AS HALL_INFO
                                FROM HALL h
                                INNER JOIN THEATER t ON h.THEATER_ID = t.THEATER_ID
                                ORDER BY t.THEATER_NAME, h.HALL_NAME";
                OracleDataAdapter adapter = new OracleDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                ddlHallFilter.DataSource = dt;
                ddlHallFilter.DataTextField = "HALL_INFO";
                ddlHallFilter.DataValueField = "HALL_ID";
                ddlHallFilter.DataBind();
                ddlHallFilter.Items.Insert(0, new ListItem("-- All Halls --", "0"));
            }
        }

        private void LoadMovieDropdown()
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

        private void LoadHallDropdown()
        {
            using (OracleConnection conn = new OracleConnection(connectionString))
            {
                string query = @"SELECT h.HALL_ID, h.HALL_NAME || ' - ' || t.THEATER_NAME || ' (' || t.CITY_LOCATION || ')' as HALL_INFO 
                                FROM HALL h 
                                INNER JOIN THEATER t ON h.THEATER_ID = t.THEATER_ID 
                                WHERE h.HALL_STATUS = 'ACTIVE'
                                ORDER BY t.THEATER_NAME, h.HALL_NAME";
                OracleDataAdapter adapter = new OracleDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                
                ddlHall.DataSource = dt;
                ddlHall.DataTextField = "HALL_INFO";
                ddlHall.DataValueField = "HALL_ID";
                ddlHall.DataBind();
                ddlHall.Items.Insert(0, new ListItem("-- Select Hall --", "0"));
            }
        }

        private void LoadHolidayPricingDropdown()
        {
            using (OracleConnection conn = new OracleConnection(connectionString))
            {
                string query = @"SELECT HOLIDAY_PRICING_ID, HOLIDAY_NAME || ' (' || TO_CHAR(HOLIDAY_DATE, 'DD-MON-YYYY') || ')' as HOLIDAY_INFO 
                                FROM HOLIDAYPRICING 
                                ORDER BY HOLIDAY_DATE";
                OracleDataAdapter adapter = new OracleDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                
                ddlHolidayPricing.DataSource = dt;
                ddlHolidayPricing.DataTextField = "HOLIDAY_INFO";
                ddlHolidayPricing.DataValueField = "HOLIDAY_PRICING_ID";
                ddlHolidayPricing.DataBind();
                ddlHolidayPricing.Items.Insert(0, new ListItem("-- None --", "0"));
            }
        }

        private void BindGrid()
        {
            using (OracleConnection conn = new OracleConnection(connectionString))
            {
                string selectedHall = ddlHallFilter != null ? ddlHallFilter.SelectedValue : "0";
                string query = @"SELECT s.SHOWTIME_ID, m.TITLE as MOVIE_TITLE, 
                                h.HALL_NAME || ' - ' || t.THEATER_NAME as HALL_INFO,
                                s.SHOW_DATE, s.SHOW_TIME, s.TICKET_PRICE, s.SHOW_STATUS,
                                s.MOVIE_ID, s.HALL_ID, s.HOLIDAY_PRICING_ID
                                FROM SHOWTIME s
                                INNER JOIN MOVIE m ON s.MOVIE_ID = m.MOVIE_ID
                                INNER JOIN HALL h ON s.HALL_ID = h.HALL_ID
                                INNER JOIN THEATER t ON h.THEATER_ID = t.THEATER_ID";

                OracleCommand cmd = new OracleCommand();
                cmd.Connection = conn;

                if (!string.IsNullOrWhiteSpace(selectedHall) && selectedHall != "0")
                {
                    query += " WHERE s.HALL_ID = :hallId";
                    cmd.Parameters.Add(":hallId", OracleDbType.Decimal).Value = Convert.ToInt32(selectedHall);
                }

                query += " ORDER BY s.SHOW_DATE DESC, s.SHOW_TIME DESC";
                cmd.CommandText = query;

                OracleDataAdapter adapter = new OracleDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                gvShowtimes.DataSource = dt;
                gvShowtimes.DataBind();
            }
        }

        protected void btnInsert_Click(object sender, EventArgs e)
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();
                    string query = @"INSERT INTO SHOWTIME (SHOW_DATE, SHOW_TIME, TICKET_PRICE, SHOW_STATUS, MOVIE_ID, HALL_ID, HOLIDAY_PRICING_ID) 
                                   VALUES (:showDate, :showTime, :ticketPrice, :showStatus, :movieId, :hallId, :holidayPricingId)";
                    
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        cmd.Parameters.Add(":showDate", OracleDbType.Date).Value = Convert.ToDateTime(txtShowDate.Text);
                        cmd.Parameters.Add(":showTime", OracleDbType.Varchar2).Value = txtShowTime.Text;
                        cmd.Parameters.Add(":ticketPrice", OracleDbType.Decimal).Value = Convert.ToDecimal(txtTicketPrice.Text);
                        cmd.Parameters.Add(":showStatus", OracleDbType.Varchar2).Value = ddlShowStatus.SelectedValue;
                        cmd.Parameters.Add(":movieId", OracleDbType.Decimal).Value = Convert.ToInt32(ddlMovie.SelectedValue);
                        cmd.Parameters.Add(":hallId", OracleDbType.Decimal).Value = Convert.ToInt32(ddlHall.SelectedValue);
                        
                        if (ddlHolidayPricing.SelectedValue == "0")
                            cmd.Parameters.Add(":holidayPricingId", OracleDbType.Decimal).Value = DBNull.Value;
                        else
                            cmd.Parameters.Add(":holidayPricingId", OracleDbType.Decimal).Value = Convert.ToInt32(ddlHolidayPricing.SelectedValue);
                        
                        cmd.ExecuteNonQuery();
                    }
                }
                
                ShowMessage("Showtime inserted successfully!", "success");
                ClearFields();
                BindGrid();
            }
            catch (Exception ex)
            {
                ShowMessage("Error: " + ex.Message, "danger");
            }
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();
                    string query = @"UPDATE SHOWTIME SET SHOW_DATE = :showDate, SHOW_TIME = :showTime, 
                                   TICKET_PRICE = :ticketPrice, SHOW_STATUS = :showStatus, 
                                   MOVIE_ID = :movieId, HALL_ID = :hallId, HOLIDAY_PRICING_ID = :holidayPricingId 
                                   WHERE SHOWTIME_ID = :showtimeId";
                    
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        cmd.Parameters.Add(":showDate", OracleDbType.Date).Value = Convert.ToDateTime(txtShowDate.Text);
                        cmd.Parameters.Add(":showTime", OracleDbType.Varchar2).Value = txtShowTime.Text;
                        cmd.Parameters.Add(":ticketPrice", OracleDbType.Decimal).Value = Convert.ToDecimal(txtTicketPrice.Text);
                        cmd.Parameters.Add(":showStatus", OracleDbType.Varchar2).Value = ddlShowStatus.SelectedValue;
                        cmd.Parameters.Add(":movieId", OracleDbType.Decimal).Value = Convert.ToInt32(ddlMovie.SelectedValue);
                        cmd.Parameters.Add(":hallId", OracleDbType.Decimal).Value = Convert.ToInt32(ddlHall.SelectedValue);
                        
                        if (ddlHolidayPricing.SelectedValue == "0")
                            cmd.Parameters.Add(":holidayPricingId", OracleDbType.Decimal).Value = DBNull.Value;
                        else
                            cmd.Parameters.Add(":holidayPricingId", OracleDbType.Decimal).Value = Convert.ToInt32(ddlHolidayPricing.SelectedValue);
                        
                        cmd.Parameters.Add(":showtimeId", OracleDbType.Decimal).Value = Convert.ToInt32(txtShowtimeId.Text);
                        
                        cmd.ExecuteNonQuery();
                    }
                }
                
                ShowMessage("Showtime updated successfully!", "success");
                ClearFields();
                BindGrid();
                btnInsert.Enabled = true;
                btnUpdate.Enabled = false;
            }
            catch (Exception ex)
            {
                ShowMessage("Error: " + ex.Message, "danger");
            }
        }

        protected void gvShowtimes_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int showtimeId = Convert.ToInt32(e.CommandArgument);
            
            if (e.CommandName == "EditShowtime")
            {
                LoadShowtimeForEdit(showtimeId);
            }
            else if (e.CommandName == "DeleteShowtime")
            {
                DeleteShowtime(showtimeId);
            }
        }

        protected void gvShowtimes_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvShowtimes.PageIndex = e.NewPageIndex;
            BindGrid();
        }

        protected void ddlHallFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            gvShowtimes.PageIndex = 0;
            BindGrid();
        }

        protected void btnResetHallFilter_Click(object sender, EventArgs e)
        {
            ddlHallFilter.SelectedIndex = 0;
            gvShowtimes.PageIndex = 0;
            BindGrid();
        }

        private void LoadShowtimeForEdit(int showtimeId)
        {
            using (OracleConnection conn = new OracleConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT * FROM SHOWTIME WHERE SHOWTIME_ID = :showtimeId";
                
                using (OracleCommand cmd = new OracleCommand(query, conn))
                {
                    cmd.Parameters.Add(":showtimeId", OracleDbType.Decimal).Value = showtimeId;
                    
                    using (OracleDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            txtShowtimeId.Text = reader["SHOWTIME_ID"].ToString();
                            txtShowDate.Text = Convert.ToDateTime(reader["SHOW_DATE"]).ToString("yyyy-MM-dd");
                            txtShowTime.Text = reader["SHOW_TIME"].ToString();
                            txtTicketPrice.Text = reader["TICKET_PRICE"].ToString();
                            ddlShowStatus.SelectedValue = reader["SHOW_STATUS"].ToString();
                            ddlMovie.SelectedValue = reader["MOVIE_ID"].ToString();
                            ddlHall.SelectedValue = reader["HALL_ID"].ToString();
                            
                            if (reader["HOLIDAY_PRICING_ID"] != DBNull.Value)
                                ddlHolidayPricing.SelectedValue = reader["HOLIDAY_PRICING_ID"].ToString();
                            else
                                ddlHolidayPricing.SelectedIndex = 0;
                            
                            btnInsert.Enabled = false;
                            btnUpdate.Enabled = true;
                        }
                    }
                }
            }
        }

        private void DeleteShowtime(int showtimeId)
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();
                    string query = "DELETE FROM SHOWTIME WHERE SHOWTIME_ID = :showtimeId";
                    
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        cmd.Parameters.Add(":showtimeId", OracleDbType.Decimal).Value = showtimeId;
                        cmd.ExecuteNonQuery();
                    }
                }
                
                ShowMessage("Showtime deleted successfully!", "success");
                BindGrid();
            }
            catch (Exception ex)
            {
                ShowMessage("Error: " + ex.Message, "danger");
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            txtShowtimeId.Text = "";
            txtShowDate.Text = "";
            txtShowTime.Text = "";
            txtTicketPrice.Text = "";
            ddlShowStatus.SelectedIndex = 0;
            ddlMovie.SelectedIndex = 0;
            ddlHall.SelectedIndex = 0;
            ddlHolidayPricing.SelectedIndex = 0;
            btnInsert.Enabled = true;
            btnUpdate.Enabled = false;
            lblMessage.Text = "";
        }

        private void ShowMessage(string message, string type)
        {
            lblMessage.Text = $"<div class='alert alert-{type}'>{message}</div>";
        }
    }
}
