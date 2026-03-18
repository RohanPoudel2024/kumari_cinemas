using System;
using System.Configuration;
using System.Data;
using System.Web.UI;
using Oracle.ManagedDataAccess.Client;

namespace kkcinema
{
    public partial class BookingConfirmation : System.Web.UI.Page
    {
        private string connectionString = ConfigurationManager.ConnectionStrings["OracleConnection"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                int bookingId = 0;
                if (Request.QueryString["booking"] != null && int.TryParse(Request.QueryString["booking"], out bookingId))
                {
                    LoadBookingInfo(bookingId);
                }
            }
        }

        private void LoadBookingInfo(int bookingId)
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();

                    // Get booking info
                    string bookingQuery = @"
                        SELECT 
                            b.BOOKING_ID,
                            b.USER_ID,
                            u.USERNAME,
                            u.EMAIL,
                            b.BOOKING_DATE,
                            b.BOOKING_STATUS,
                            b.NO_OF_TICKETS,
                            b.TOTAL_PRICES,
                            m.TITLE AS movie_title,
                            th.THEATER_NAME || ' (' || th.CITY_LOCATION || ')' AS theater_display,
                            h.HALL_NAME,
                            st.SHOW_DATE,
                            st.SHOW_TIME
                        FROM BOOKING b
                        JOIN USERS u ON u.USER_ID = b.USER_ID
                        JOIN TICKET t ON t.BOOKING_ID = b.BOOKING_ID
                        JOIN SHOWTIME st ON st.SHOWTIME_ID = t.SHOWTIME_ID
                        JOIN MOVIE m ON m.MOVIE_ID = st.MOVIE_ID
                        JOIN HALL h ON h.HALL_ID = st.HALL_ID
                        JOIN THEATER th ON th.THEATER_ID = h.THEATER_ID
                        WHERE b.BOOKING_ID = :booking_id
                        FETCH FIRST 1 ROW ONLY";

                    OracleCommand bookingCmd = new OracleCommand(bookingQuery, conn);
                    bookingCmd.Parameters.Add(":booking_id", OracleDbType.Int32).Value = bookingId;

                    using (OracleDataReader reader = bookingCmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            lblBookingId.Text = reader["BOOKING_ID"].ToString();
                            lblBookingIdWarning.Text = reader["BOOKING_ID"].ToString();
                            lblUser.Text = reader["USERNAME"].ToString();
                            lblBookingDate.Text = ((DateTime)reader["BOOKING_DATE"]).ToString("MMM dd, yyyy HH:mm");
                            lblStatus.Text = reader["BOOKING_STATUS"].ToString();
                            lblMovie.Text = reader["movie_title"].ToString();
                            lblTheater.Text = reader["theater_display"].ToString();
                            lblHall.Text = reader["HALL_NAME"].ToString();
                            lblShowDateTime.Text = ((DateTime)reader["SHOW_DATE"]).ToString("MMM dd, yyyy") + " at " + reader["SHOW_TIME"].ToString();
                            lblTotalAmount.Text = "Rs. " + Convert.ToDecimal(reader["TOTAL_PRICES"]).ToString("F2");
                        }
                    }

                    // Get tickets
                    string ticketQuery = @"
                        SELECT TICKET_ID, SEAT_NO, TOTAL_AMOUNT
                        FROM TICKET
                        WHERE BOOKING_ID = :booking_id
                        ORDER BY TICKET_ID";

                    OracleCommand ticketCmd = new OracleCommand(ticketQuery, conn);
                    ticketCmd.Parameters.Add(":booking_id", OracleDbType.Int32).Value = bookingId;

                    OracleDataAdapter adapter = new OracleDataAdapter(ticketCmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    gvTickets.DataSource = dt;
                    gvTickets.DataBind();
                }
            }
            catch (Exception ex)
            {
                // Error loading booking info
            }
        }
    }
}
