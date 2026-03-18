using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using Oracle.ManagedDataAccess.Client;
using System.Configuration;

namespace kkcinema
{
    public partial class TicketDetails : System.Web.UI.Page
    {
        private string connectionString = ConfigurationManager.ConnectionStrings["OracleConnection"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadDropdowns();
                BindGrid();
                btnUpdate.Enabled = false;
                // Set default booking time to current datetime
                txtBookingTime.Text = DateTime.Now.ToString("yyyy-MM-ddTHH:mm");
            }
        }

        private void LoadDropdowns()
        {
            LoadBookingDropdown();
            LoadShowtimeDropdown();
            LoadShowtimeFilterDropdown();
        }

        private void LoadShowtimeFilterDropdown()
        {
            using (OracleConnection conn = new OracleConnection(connectionString))
            {
                string query = @"SELECT s.SHOWTIME_ID,
                                m.TITLE || ' - ' || TO_CHAR(s.SHOW_DATE, 'DD-MON-YYYY') || ' ' || s.SHOW_TIME ||
                                ' (' || h.HALL_NAME || ')' AS SHOWTIME_INFO
                                FROM SHOWTIME s
                                INNER JOIN MOVIE m ON s.MOVIE_ID = m.MOVIE_ID
                                INNER JOIN HALL h ON s.HALL_ID = h.HALL_ID
                                ORDER BY s.SHOW_DATE DESC, s.SHOW_TIME DESC";
                OracleDataAdapter adapter = new OracleDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                ddlShowtimeFilter.DataSource = dt;
                ddlShowtimeFilter.DataTextField = "SHOWTIME_INFO";
                ddlShowtimeFilter.DataValueField = "SHOWTIME_ID";
                ddlShowtimeFilter.DataBind();
                ddlShowtimeFilter.Items.Insert(0, new ListItem("-- All Showtimes --", "0"));
            }
        }

        private void LoadBookingDropdown()
        {
            using (OracleConnection conn = new OracleConnection(connectionString))
            {
                string query = @"SELECT b.BOOKING_ID, 
                                'Booking #' || b.BOOKING_ID || ' - ' || u.USERNAME || ' (' || b.BOOKING_STATUS || ')' as BOOKING_INFO 
                                FROM BOOKING b
                                INNER JOIN USERS u ON b.USER_ID = u.USER_ID
                                WHERE b.BOOKING_STATUS IN ('BOOKED', 'PAID')
                                ORDER BY b.BOOKING_ID DESC";
                OracleDataAdapter adapter = new OracleDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                
                ddlBooking.DataSource = dt;
                ddlBooking.DataTextField = "BOOKING_INFO";
                ddlBooking.DataValueField = "BOOKING_ID";
                ddlBooking.DataBind();
                ddlBooking.Items.Insert(0, new ListItem("-- Select Booking --", "0"));
            }
        }

        private void LoadShowtimeDropdown()
        {
            using (OracleConnection conn = new OracleConnection(connectionString))
            {
                string query = @"SELECT s.SHOWTIME_ID, 
                                m.TITLE || ' - ' || TO_CHAR(s.SHOW_DATE, 'DD-MON-YYYY') || ' ' || s.SHOW_TIME || 
                                ' (' || h.HALL_NAME || ')' as SHOWTIME_INFO,
                                s.TICKET_PRICE
                                FROM SHOWTIME s
                                INNER JOIN MOVIE m ON s.MOVIE_ID = m.MOVIE_ID
                                INNER JOIN HALL h ON s.HALL_ID = h.HALL_ID
                                WHERE s.SHOW_STATUS = 'SCHEDULED'
                                ORDER BY s.SHOW_DATE DESC, s.SHOW_TIME DESC";
                OracleDataAdapter adapter = new OracleDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                
                ddlShowtime.DataSource = dt;
                ddlShowtime.DataTextField = "SHOWTIME_INFO";
                ddlShowtime.DataValueField = "SHOWTIME_ID";
                ddlShowtime.DataBind();
                ddlShowtime.Items.Insert(0, new ListItem("-- Select Showtime --", "0"));
            }
        }

        protected void ddlShowtime_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Auto-fill ticket price when showtime is selected
            if (ddlShowtime.SelectedValue != "0")
            {
                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT TICKET_PRICE FROM SHOWTIME WHERE SHOWTIME_ID = :showtimeId";
                    
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        cmd.Parameters.Add(":showtimeId", OracleDbType.Decimal).Value = Convert.ToInt32(ddlShowtime.SelectedValue);
                        object result = cmd.ExecuteScalar();
                        
                        if (result != null && result != DBNull.Value)
                        {
                            txtTotalAmount.Text = result.ToString();
                        }
                    }
                }
            }
        }

        private void BindGrid()
        {
            using (OracleConnection conn = new OracleConnection(connectionString))
            {
                string selectedShowtime = ddlShowtimeFilter != null ? ddlShowtimeFilter.SelectedValue : "0";
                string query = @"SELECT t.TICKET_ID, t.BOOKING_ID, t.SHOWTIME_ID, t.SEAT_NO, 
                                t.BOOKING_TIME, t.TOTAL_AMOUNT,
                                u.USERNAME, m.TITLE as MOVIE_TITLE,
                                h.HALL_NAME || ' - ' || th.THEATER_NAME as HALL_INFO,
                                s.SHOW_DATE, s.SHOW_TIME
                                FROM TICKET t
                                INNER JOIN BOOKING b ON t.BOOKING_ID = b.BOOKING_ID
                                INNER JOIN USERS u ON b.USER_ID = u.USER_ID
                                INNER JOIN SHOWTIME s ON t.SHOWTIME_ID = s.SHOWTIME_ID
                                INNER JOIN MOVIE m ON s.MOVIE_ID = m.MOVIE_ID
                                INNER JOIN HALL h ON s.HALL_ID = h.HALL_ID
                                INNER JOIN THEATER th ON h.THEATER_ID = th.THEATER_ID";

                OracleCommand cmd = new OracleCommand();
                cmd.Connection = conn;

                if (!string.IsNullOrWhiteSpace(selectedShowtime) && selectedShowtime != "0")
                {
                    query += " WHERE t.SHOWTIME_ID = :showtimeId";
                    cmd.Parameters.Add(":showtimeId", OracleDbType.Decimal).Value = Convert.ToInt32(selectedShowtime);
                }

                query += " ORDER BY t.TICKET_ID DESC";
                cmd.CommandText = query;

                OracleDataAdapter adapter = new OracleDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                gvTickets.DataSource = dt;
                gvTickets.DataBind();
            }
        }

        protected void btnInsert_Click(object sender, EventArgs e)
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();
                    string query = @"INSERT INTO TICKET (BOOKING_ID, SHOWTIME_ID, SEAT_NO, BOOKING_TIME, TOTAL_AMOUNT) 
                                   VALUES (:bookingId, :showtimeId, :seatNo, :bookingTime, :totalAmount)";
                    
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        cmd.Parameters.Add(":bookingId", OracleDbType.Decimal).Value = Convert.ToInt32(ddlBooking.SelectedValue);
                        cmd.Parameters.Add(":showtimeId", OracleDbType.Decimal).Value = Convert.ToInt32(ddlShowtime.SelectedValue);
                        cmd.Parameters.Add(":seatNo", OracleDbType.Varchar2).Value = txtSeatNo.Text.Trim().ToUpper();
                        cmd.Parameters.Add(":bookingTime", OracleDbType.TimeStamp).Value = Convert.ToDateTime(txtBookingTime.Text);
                        cmd.Parameters.Add(":totalAmount", OracleDbType.Decimal).Value = Convert.ToDecimal(txtTotalAmount.Text);
                        
                        cmd.ExecuteNonQuery();
                    }
                }
                
                ShowMessage("Ticket inserted successfully!", "success");
                ClearFields();
                BindGrid();
            }
            catch (OracleException ex)
            {
                if (ex.Number == 1) // ORA-00001: unique constraint violated
                {
                    ShowMessage("Error: This seat is already booked for this showtime!", "danger");
                }
                else
                {
                    ShowMessage("Error: " + ex.Message, "danger");
                }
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
                    string query = @"UPDATE TICKET SET BOOKING_ID = :bookingId, SHOWTIME_ID = :showtimeId, 
                                   SEAT_NO = :seatNo, BOOKING_TIME = :bookingTime, TOTAL_AMOUNT = :totalAmount 
                                   WHERE TICKET_ID = :ticketId";
                    
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        cmd.Parameters.Add(":bookingId", OracleDbType.Decimal).Value = Convert.ToInt32(ddlBooking.SelectedValue);
                        cmd.Parameters.Add(":showtimeId", OracleDbType.Decimal).Value = Convert.ToInt32(ddlShowtime.SelectedValue);
                        cmd.Parameters.Add(":seatNo", OracleDbType.Varchar2).Value = txtSeatNo.Text.Trim().ToUpper();
                        cmd.Parameters.Add(":bookingTime", OracleDbType.TimeStamp).Value = Convert.ToDateTime(txtBookingTime.Text);
                        cmd.Parameters.Add(":totalAmount", OracleDbType.Decimal).Value = Convert.ToDecimal(txtTotalAmount.Text);
                        cmd.Parameters.Add(":ticketId", OracleDbType.Decimal).Value = Convert.ToInt32(txtTicketId.Text);
                        
                        cmd.ExecuteNonQuery();
                    }
                }
                
                ShowMessage("Ticket updated successfully!", "success");
                ClearFields();
                BindGrid();
                btnInsert.Enabled = true;
                btnUpdate.Enabled = false;
            }
            catch (OracleException ex)
            {
                if (ex.Number == 1) // ORA-00001: unique constraint violated
                {
                    ShowMessage("Error: This seat is already booked for this showtime!", "danger");
                }
                else
                {
                    ShowMessage("Error: " + ex.Message, "danger");
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error: " + ex.Message, "danger");
            }
        }

        protected void gvTickets_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int ticketId = Convert.ToInt32(e.CommandArgument);
            
            if (e.CommandName == "EditTicket")
            {
                LoadTicketForEdit(ticketId);
            }
            else if (e.CommandName == "DeleteTicket")
            {
                DeleteTicket(ticketId);
            }
        }

        protected void gvTickets_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvTickets.PageIndex = e.NewPageIndex;
            BindGrid();
        }

        protected void ddlShowtimeFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            gvTickets.PageIndex = 0;
            BindGrid();
        }

        protected void btnResetShowtimeFilter_Click(object sender, EventArgs e)
        {
            ddlShowtimeFilter.SelectedIndex = 0;
            gvTickets.PageIndex = 0;
            BindGrid();
        }

        private void LoadTicketForEdit(int ticketId)
        {
            using (OracleConnection conn = new OracleConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT * FROM TICKET WHERE TICKET_ID = :ticketId";
                
                using (OracleCommand cmd = new OracleCommand(query, conn))
                {
                    cmd.Parameters.Add(":ticketId", OracleDbType.Decimal).Value = ticketId;
                    
                    using (OracleDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            txtTicketId.Text = reader["TICKET_ID"].ToString();
                            ddlBooking.SelectedValue = reader["BOOKING_ID"].ToString();
                            ddlShowtime.SelectedValue = reader["SHOWTIME_ID"].ToString();
                            txtSeatNo.Text = reader["SEAT_NO"].ToString();
                            txtBookingTime.Text = Convert.ToDateTime(reader["BOOKING_TIME"]).ToString("yyyy-MM-ddTHH:mm");
                            txtTotalAmount.Text = reader["TOTAL_AMOUNT"].ToString();
                            
                            btnInsert.Enabled = false;
                            btnUpdate.Enabled = true;
                        }
                    }
                }
            }
        }

        private void DeleteTicket(int ticketId)
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();
                    string query = "DELETE FROM TICKET WHERE TICKET_ID = :ticketId";
                    
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        cmd.Parameters.Add(":ticketId", OracleDbType.Decimal).Value = ticketId;
                        cmd.ExecuteNonQuery();
                    }
                }
                
                ShowMessage("Ticket deleted successfully!", "success");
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
            txtTicketId.Text = "";
            ddlBooking.SelectedIndex = 0;
            ddlShowtime.SelectedIndex = 0;
            txtSeatNo.Text = "";
            txtBookingTime.Text = DateTime.Now.ToString("yyyy-MM-ddTHH:mm");
            txtTotalAmount.Text = "";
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
