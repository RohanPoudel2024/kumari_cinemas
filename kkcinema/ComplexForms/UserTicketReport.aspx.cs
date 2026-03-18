using System;
using System.Configuration;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using Oracle.ManagedDataAccess.Client;

namespace kkcinema
{
    public partial class UserTicketReport : System.Web.UI.Page
    {
        private string connectionString = ConfigurationManager.ConnectionStrings["OracleConnection"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadUserDropdown();
                pnlResults.Visible = false;
                pnlNoSelection.Visible = true;
            }
        }

        private void LoadUserDropdown()
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    string query = "SELECT USER_ID, USERNAME FROM USERS ORDER BY USERNAME";
                    OracleDataAdapter adapter = new OracleDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    ddlUser.DataSource = dt;
                    ddlUser.DataTextField = "USERNAME";
                    ddlUser.DataValueField = "USER_ID";
                    ddlUser.DataBind();
                    ddlUser.Items.Insert(0, new ListItem("-- Select User --", "0"));
                }
            }
            catch (Exception ex)
            {
                ShowError("Error loading users: " + ex.Message);
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                if (ddlUser.SelectedValue == "0")
                {
                    ShowError("Please select a user.");
                    return;
                }

                int userId = Convert.ToInt32(ddlUser.SelectedValue);
                LoadUserTickets(userId);
                pnlResults.Visible = true;
                pnlNoSelection.Visible = false;
            }
            catch (Exception ex)
            {
                ShowError("Error searching tickets: " + ex.Message);
            }
        }

        private void LoadUserTickets(int userId)
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    string query = @"
                        SELECT
                          u.user_id,
                          u.username,
                          u.email,
                          u.phone,
                          b.booking_id,
                          b.booking_date,
                          b.booking_status,
                          t.ticket_id,
                          t.seat_no,
                          t.booking_time,
                          t.total_amount,
                          st.show_date,
                          st.show_time,
                          st.ticket_price,
                          m.title AS movie_title,
                          h.hall_name,
                          th.city_location AS theater_city
                        FROM users u
                        JOIN booking b ON b.user_id = u.user_id
                        JOIN ticket t ON t.booking_id = b.booking_id
                        JOIN showtime st ON st.showtime_id = t.showtime_id
                        JOIN movie m ON m.movie_id = st.movie_id
                        JOIN hall h ON h.hall_id = st.hall_id
                        JOIN theater th ON th.theater_id = h.theater_id
                        WHERE u.user_id = :p_user_id
                          AND b.booking_date >= ADD_MONTHS(TRUNC(SYSDATE), -6)
                          AND b.booking_status = 'PAID'
                        ORDER BY b.booking_date DESC, t.ticket_id";

                    OracleCommand cmd = new OracleCommand(query, conn);
                    cmd.Parameters.Add(":p_user_id", OracleDbType.Int32).Value = userId;

                    OracleDataAdapter adapter = new OracleDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    gvUserTickets.DataSource = dt;
                    gvUserTickets.DataBind();

                    lblResultCount.Text = $"Total Records: {dt.Rows.Count}";
                    lblError.Visible = false;
                }
            }
            catch (Exception ex)
            {
                ShowError("Error loading tickets: " + ex.Message);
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
