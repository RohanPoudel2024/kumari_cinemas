using System;
using System.Configuration;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using Oracle.ManagedDataAccess.Client;

namespace kkcinema
{
    public partial class BookingTicket : System.Web.UI.Page
    {
        private string connectionString = ConfigurationManager.ConnectionStrings["OracleConnection"].ConnectionString;
        private int showtimeId = 0;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Request.QueryString["showtime"] != null && int.TryParse(Request.QueryString["showtime"], out showtimeId))
                {
                    LoadShowtimeInfo();
                    LoadUsers();
                }
                else
                {
                    Response.Redirect("BrowseMovies.aspx");
                }
            }
        }

        private void LoadShowtimeInfo()
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    string query = @"
                        SELECT 
                            m.TITLE,
                            th.THEATER_NAME || ' (' || th.CITY_LOCATION || ')' AS theater_display,
                            h.HALL_NAME,
                            st.SHOW_DATE,
                            st.SHOW_TIME,
                            st.TICKET_PRICE
                        FROM SHOWTIME st
                        JOIN MOVIE m ON m.MOVIE_ID = st.MOVIE_ID
                        JOIN HALL h ON h.HALL_ID = st.HALL_ID
                        JOIN THEATER th ON th.THEATER_ID = h.THEATER_ID
                        WHERE st.SHOWTIME_ID = :p_showtime_id";

                    OracleCommand cmd = new OracleCommand(query, conn);
                    cmd.Parameters.Add(":p_showtime_id", OracleDbType.Int32).Value = showtimeId;

                    conn.Open();
                    using (OracleDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            lblMovie.Text = reader["TITLE"].ToString();
                            lblTheater.Text = reader["theater_display"].ToString();
                            lblHall.Text = reader["HALL_NAME"].ToString();
                            lblShowDate.Text = ((DateTime)reader["SHOW_DATE"]).ToString("MMM dd, yyyy");
                            lblShowTime.Text = reader["SHOW_TIME"].ToString();
                            lblPrice.Text = "Rs. " + Convert.ToDecimal(reader["TICKET_PRICE"]).ToString("F2");

                            ViewState["TicketPrice"] = Convert.ToDecimal(reader["TICKET_PRICE"]);
                        }
                    }
                }
            }
            catch { }
        }

        private void LoadUsers()
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    string query = "SELECT USER_ID, USERNAME || ' (' || EMAIL || ')' AS user_display FROM USERS ORDER BY USERNAME";
                    OracleDataAdapter adapter = new OracleDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    ddlUser.DataSource = dt;
                    ddlUser.DataTextField = "user_display";
                    ddlUser.DataValueField = "USER_ID";
                    ddlUser.DataBind();
                    ddlUser.Items.Insert(0, new ListItem("-- Select User --", "0"));
                }
            }
            catch { }
        }

        protected void txtNoOfTickets_TextChanged(object sender, EventArgs e)
        {
            CalculateTotal();
        }

        private void CalculateTotal()
        {
            try
            {
                if (ViewState["TicketPrice"] != null && !string.IsNullOrEmpty(txtNoOfTickets.Text))
                {
                    decimal ticketPrice = (decimal)ViewState["TicketPrice"];
                    int noOfTickets = Convert.ToInt32(txtNoOfTickets.Text);
                    decimal subtotal = ticketPrice * noOfTickets;
                    decimal tax = subtotal * 0.13m;
                    decimal total = subtotal + tax;

                    lblSubtotal.Text = "Rs. " + subtotal.ToString("F2");
                    lblTax.Text = "Rs. " + tax.ToString("F2");
                    lblTotal.Text = "Rs. " + total.ToString("F2");

                    ViewState["Total"] = total;
                }
            }
            catch { }
        }

        protected void btnConfirmBooking_Click(object sender, EventArgs e)
        {
            if (ddlUser.SelectedValue == "0")
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "alert('Please select a user');", true);
                return;
            }

            try
            {
                int userId = Convert.ToInt32(ddlUser.SelectedValue);
                int noOfTickets = Convert.ToInt32(txtNoOfTickets.Text);
                decimal totalAmount = (decimal)ViewState["Total"];

                // Create booking
                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();

                    // Insert booking
                    string bookingQuery = @"
                        INSERT INTO BOOKING (USER_ID, BOOKING_DATE, BOOKING_STATUS, NO_OF_TICKETS, TOTAL_PRICES)
                        VALUES (:user_id, SYSDATE, 'BOOKED', :no_tickets, :total)
                        RETURNING BOOKING_ID INTO :booking_id";

                    OracleCommand bookingCmd = new OracleCommand(bookingQuery, conn);
                    bookingCmd.Parameters.Add(":user_id", OracleDbType.Int32).Value = userId;
                    bookingCmd.Parameters.Add(":no_tickets", OracleDbType.Int32).Value = noOfTickets;
                    bookingCmd.Parameters.Add(":total", OracleDbType.Decimal).Value = totalAmount;

                    OracleParameter bookingIdParam = new OracleParameter(":booking_id", OracleDbType.Int32);
                    bookingIdParam.Direction = System.Data.ParameterDirection.Output;
                    bookingCmd.Parameters.Add(bookingIdParam);

                    bookingCmd.ExecuteNonQuery();
                    int bookingId = (int)bookingIdParam.Value;

                    // Insert dummy tickets
                    string ticketQuery = @"
                        INSERT INTO TICKET (BOOKING_ID, SHOWTIME_ID, SEAT_NO, BOOKING_TIME, TOTAL_AMOUNT)
                        VALUES (:booking_id, :showtime_id, :seat_no, SYSTIMESTAMP, :amount)";

                    for (int i = 1; i <= noOfTickets; i++)
                    {
                        OracleCommand ticketCmd = new OracleCommand(ticketQuery, conn);
                        ticketCmd.Parameters.Add(":booking_id", OracleDbType.Int32).Value = bookingId;
                        ticketCmd.Parameters.Add(":showtime_id", OracleDbType.Int32).Value = showtimeId;
                        ticketCmd.Parameters.Add(":seat_no", OracleDbType.Varchar2).Value = "A" + i;
                        ticketCmd.Parameters.Add(":amount", OracleDbType.Decimal).Value = (decimal)ViewState["TicketPrice"];
                        ticketCmd.ExecuteNonQuery();
                    }

                    Response.Redirect($"BookingConfirmation.aspx?booking={bookingId}");
                }
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", $"alert('Error: {ex.Message}');", true);
            }
        }
    }
}
