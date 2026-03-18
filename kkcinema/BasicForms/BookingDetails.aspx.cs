using System;
using System.Configuration;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using Oracle.ManagedDataAccess.Client;

namespace kkcinema
{
    public partial class BookingDetails : System.Web.UI.Page
    {
        private string connectionString = ConfigurationManager.ConnectionStrings["OracleConnection"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadDropdowns();
                BindGrid();
                btnUpdate.Enabled = false;
                txtBookingDate.Text = DateTime.Today.ToString("yyyy-MM-dd");
            }
        }

        private void LoadDropdowns()
        {
            LoadUserDropdown();
            LoadPaymentDropdown();
        }

        private void LoadUserDropdown()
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

        private void LoadPaymentDropdown()
        {
            ddlPayment.Items.Clear();
            ddlPayment.Items.Add(new ListItem("-- None --", "0"));

            try
            {
                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    string query = "SELECT PAYMENT_ID FROM PAYMENT ORDER BY PAYMENT_ID DESC";
                    OracleDataAdapter adapter = new OracleDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    foreach (DataRow row in dt.Rows)
                    {
                        string paymentId = row["PAYMENT_ID"].ToString();
                        ddlPayment.Items.Add(new ListItem("Payment #" + paymentId, paymentId));
                    }
                }
            }
            catch
            {
                // Payment table may not be populated yet; booking can still be created with null payment.
            }
        }

        private void BindGrid()
        {
            using (OracleConnection conn = new OracleConnection(connectionString))
            {
                string query = @"SELECT b.BOOKING_ID, b.USER_ID, u.USERNAME, b.BOOKING_DATE, b.BOOKING_STATUS,
                                b.NO_OF_TICKETS, b.TOTAL_PRICES, b.PAYMENT_ID
                                FROM BOOKING b
                                INNER JOIN USERS u ON b.USER_ID = u.USER_ID
                                ORDER BY b.BOOKING_ID DESC";
                OracleDataAdapter adapter = new OracleDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                gvBookings.DataSource = dt;
                gvBookings.DataBind();
            }
        }

        protected void btnInsert_Click(object sender, EventArgs e)
        {
            try
            {
                if (Convert.ToInt32(txtNoOfTickets.Text) <= 0)
                {
                    ShowMessage("No. of tickets must be greater than 0.", "warning");
                    return;
                }

                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();
                    string query = @"INSERT INTO BOOKING (USER_ID, BOOKING_DATE, BOOKING_STATUS, NO_OF_TICKETS, TOTAL_PRICES, PAYMENT_ID)
                                   VALUES (:userId, :bookingDate, :bookingStatus, :noOfTickets, :totalPrices, :paymentId)";

                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        cmd.Parameters.Add(":userId", OracleDbType.Decimal).Value = Convert.ToInt32(ddlUser.SelectedValue);
                        cmd.Parameters.Add(":bookingDate", OracleDbType.Date).Value = Convert.ToDateTime(txtBookingDate.Text);
                        cmd.Parameters.Add(":bookingStatus", OracleDbType.Varchar2).Value = ddlBookingStatus.SelectedValue;
                        cmd.Parameters.Add(":noOfTickets", OracleDbType.Decimal).Value = Convert.ToInt32(txtNoOfTickets.Text);
                        cmd.Parameters.Add(":totalPrices", OracleDbType.Decimal).Value = Convert.ToDecimal(txtTotalPrices.Text);

                        if (ddlPayment.SelectedValue == "0")
                            cmd.Parameters.Add(":paymentId", OracleDbType.Decimal).Value = DBNull.Value;
                        else
                            cmd.Parameters.Add(":paymentId", OracleDbType.Decimal).Value = Convert.ToInt32(ddlPayment.SelectedValue);

                        cmd.ExecuteNonQuery();
                    }
                }

                ShowMessage("Booking inserted successfully!", "success");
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
                if (Convert.ToInt32(txtNoOfTickets.Text) <= 0)
                {
                    ShowMessage("No. of tickets must be greater than 0.", "warning");
                    return;
                }

                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();
                    string query = @"UPDATE BOOKING
                                   SET USER_ID = :userId,
                                       BOOKING_DATE = :bookingDate,
                                       BOOKING_STATUS = :bookingStatus,
                                       NO_OF_TICKETS = :noOfTickets,
                                       TOTAL_PRICES = :totalPrices,
                                       PAYMENT_ID = :paymentId
                                   WHERE BOOKING_ID = :bookingId";

                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        cmd.Parameters.Add(":userId", OracleDbType.Decimal).Value = Convert.ToInt32(ddlUser.SelectedValue);
                        cmd.Parameters.Add(":bookingDate", OracleDbType.Date).Value = Convert.ToDateTime(txtBookingDate.Text);
                        cmd.Parameters.Add(":bookingStatus", OracleDbType.Varchar2).Value = ddlBookingStatus.SelectedValue;
                        cmd.Parameters.Add(":noOfTickets", OracleDbType.Decimal).Value = Convert.ToInt32(txtNoOfTickets.Text);
                        cmd.Parameters.Add(":totalPrices", OracleDbType.Decimal).Value = Convert.ToDecimal(txtTotalPrices.Text);

                        if (ddlPayment.SelectedValue == "0")
                            cmd.Parameters.Add(":paymentId", OracleDbType.Decimal).Value = DBNull.Value;
                        else
                            cmd.Parameters.Add(":paymentId", OracleDbType.Decimal).Value = Convert.ToInt32(ddlPayment.SelectedValue);

                        cmd.Parameters.Add(":bookingId", OracleDbType.Decimal).Value = Convert.ToInt32(txtBookingId.Text);
                        cmd.ExecuteNonQuery();
                    }
                }

                ShowMessage("Booking updated successfully!", "success");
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

        protected void gvBookings_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int bookingId = Convert.ToInt32(e.CommandArgument);

            if (e.CommandName == "EditBooking")
            {
                LoadBookingForEdit(bookingId);
            }
            else if (e.CommandName == "DeleteBooking")
            {
                DeleteBooking(bookingId);
            }
        }

        protected void gvBookings_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvBookings.PageIndex = e.NewPageIndex;
            BindGrid();
        }

        private void LoadBookingForEdit(int bookingId)
        {
            using (OracleConnection conn = new OracleConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT * FROM BOOKING WHERE BOOKING_ID = :bookingId";

                using (OracleCommand cmd = new OracleCommand(query, conn))
                {
                    cmd.Parameters.Add(":bookingId", OracleDbType.Decimal).Value = bookingId;

                    using (OracleDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            txtBookingId.Text = reader["BOOKING_ID"].ToString();
                            ddlUser.SelectedValue = reader["USER_ID"].ToString();
                            txtBookingDate.Text = Convert.ToDateTime(reader["BOOKING_DATE"]).ToString("yyyy-MM-dd");
                            ddlBookingStatus.SelectedValue = reader["BOOKING_STATUS"].ToString();
                            txtNoOfTickets.Text = reader["NO_OF_TICKETS"].ToString();
                            txtTotalPrices.Text = reader["TOTAL_PRICES"].ToString();

                            if (reader["PAYMENT_ID"] != DBNull.Value)
                                ddlPayment.SelectedValue = reader["PAYMENT_ID"].ToString();
                            else
                                ddlPayment.SelectedIndex = 0;

                            btnInsert.Enabled = false;
                            btnUpdate.Enabled = true;
                        }
                    }
                }
            }
        }

        private void DeleteBooking(int bookingId)
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();
                    string query = "DELETE FROM BOOKING WHERE BOOKING_ID = :bookingId";

                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        cmd.Parameters.Add(":bookingId", OracleDbType.Decimal).Value = bookingId;
                        cmd.ExecuteNonQuery();
                    }
                }

                ShowMessage("Booking deleted successfully!", "success");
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
            txtBookingId.Text = "";
            ddlUser.SelectedIndex = 0;
            txtBookingDate.Text = DateTime.Today.ToString("yyyy-MM-dd");
            ddlBookingStatus.SelectedValue = "BOOKED";
            txtNoOfTickets.Text = "";
            txtTotalPrices.Text = "";
            ddlPayment.SelectedIndex = 0;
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
