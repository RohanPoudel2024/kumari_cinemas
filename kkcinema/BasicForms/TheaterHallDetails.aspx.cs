using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using Oracle.ManagedDataAccess.Client;
using System.Configuration;

namespace kkcinema
{
    public partial class TheaterHallDetails : System.Web.UI.Page
    {
        private string connectionString = ConfigurationManager.ConnectionStrings["OracleConnection"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindTheaterGrid();
                LoadTheaterDropdown();
                LoadHallTheaterFilterDropdown();
                BindHallGrid();
                btnTheaterUpdate.Enabled = false;
                btnHallUpdate.Enabled = false;
            }
        }

        #region Theater Management

        private void BindTheaterGrid()
        {
            using (OracleConnection conn = new OracleConnection(connectionString))
            {
                string query = "SELECT THEATER_ID, THEATER_NAME, CITY_LOCATION, CONTACT_NO FROM THEATER ORDER BY THEATER_ID";
                OracleDataAdapter adapter = new OracleDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                gvTheaters.DataSource = dt;
                gvTheaters.DataBind();
            }
        }

        protected void btnTheaterInsert_Click(object sender, EventArgs e)
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();
                    string query = @"INSERT INTO THEATER (THEATER_NAME, CITY_LOCATION, CONTACT_NO) 
                                   VALUES (:name, :city, :contact)";
                    
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        cmd.Parameters.Add(":name", OracleDbType.Varchar2).Value = txtTheaterName.Text.Trim();
                        cmd.Parameters.Add(":city", OracleDbType.Varchar2).Value = txtCityLocation.Text.Trim();
                        cmd.Parameters.Add(":contact", OracleDbType.Varchar2).Value = 
                            string.IsNullOrEmpty(txtTheaterContact.Text) ? (object)DBNull.Value : txtTheaterContact.Text.Trim();
                        
                        cmd.ExecuteNonQuery();
                    }
                }
                
                ShowTheaterMessage("Theater inserted successfully!", "success");
                ClearTheaterFields();
                BindTheaterGrid();
                LoadTheaterDropdown();
                LoadHallTheaterFilterDropdown();
            }
            catch (OracleException ex)
            {
                if (ex.Number == 1)
                {
                    ShowTheaterMessage("Error: Theater with same name and city already exists.", "danger");
                }
                else
                {
                    ShowTheaterMessage("Error: " + ex.Message, "danger");
                }
            }
            catch (Exception ex)
            {
                ShowTheaterMessage("Error: " + ex.Message, "danger");
            }
        }

        protected void btnTheaterUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();
                    string query = @"UPDATE THEATER SET THEATER_NAME = :name, CITY_LOCATION = :city, 
                                   CONTACT_NO = :contact WHERE THEATER_ID = :id";
                    
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        cmd.Parameters.Add(":name", OracleDbType.Varchar2).Value = txtTheaterName.Text.Trim();
                        cmd.Parameters.Add(":city", OracleDbType.Varchar2).Value = txtCityLocation.Text.Trim();
                        cmd.Parameters.Add(":contact", OracleDbType.Varchar2).Value = 
                            string.IsNullOrEmpty(txtTheaterContact.Text) ? (object)DBNull.Value : txtTheaterContact.Text.Trim();
                        cmd.Parameters.Add(":id", OracleDbType.Decimal).Value = Convert.ToInt32(txtTheaterId.Text);
                        
                        cmd.ExecuteNonQuery();
                    }
                }
                
                ShowTheaterMessage("Theater updated successfully!", "success");
                ClearTheaterFields();
                BindTheaterGrid();
                LoadTheaterDropdown();
                LoadHallTheaterFilterDropdown();
                btnTheaterInsert.Enabled = true;
                btnTheaterUpdate.Enabled = false;
            }
            catch (OracleException ex)
            {
                if (ex.Number == 1)
                {
                    ShowTheaterMessage("Error: Theater with same name and city already exists.", "danger");
                }
                else
                {
                    ShowTheaterMessage("Error: " + ex.Message, "danger");
                }
            }
            catch (Exception ex)
            {
                ShowTheaterMessage("Error: " + ex.Message, "danger");
            }
        }

        protected void gvTheaters_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int theaterId = Convert.ToInt32(e.CommandArgument);
            
            if (e.CommandName == "EditTheater")
            {
                LoadTheaterForEdit(theaterId);
            }
            else if (e.CommandName == "DeleteTheater")
            {
                DeleteTheater(theaterId);
            }
        }

        private void LoadTheaterForEdit(int theaterId)
        {
            using (OracleConnection conn = new OracleConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT * FROM THEATER WHERE THEATER_ID = :id";
                
                using (OracleCommand cmd = new OracleCommand(query, conn))
                {
                    cmd.Parameters.Add(":id", OracleDbType.Decimal).Value = theaterId;
                    
                    using (OracleDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            txtTheaterId.Text = reader["THEATER_ID"].ToString();
                            txtTheaterName.Text = reader["THEATER_NAME"].ToString();
                            txtCityLocation.Text = reader["CITY_LOCATION"].ToString();
                            txtTheaterContact.Text = reader["CONTACT_NO"] != DBNull.Value ? reader["CONTACT_NO"].ToString() : "";
                            
                            btnTheaterInsert.Enabled = false;
                            btnTheaterUpdate.Enabled = true;
                        }
                    }
                }
            }
        }

        private void DeleteTheater(int theaterId)
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();
                    string query = "DELETE FROM THEATER WHERE THEATER_ID = :id";
                    
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        cmd.Parameters.Add(":id", OracleDbType.Decimal).Value = theaterId;
                        cmd.ExecuteNonQuery();
                    }
                }
                
                ShowTheaterMessage("Theater deleted successfully!", "success");
                BindTheaterGrid();
                LoadTheaterDropdown();
                LoadHallTheaterFilterDropdown();
            }
            catch (Exception ex)
            {
                ShowTheaterMessage("Error: " + ex.Message, "danger");
            }
        }

        protected void btnTheaterClear_Click(object sender, EventArgs e)
        {
            ClearTheaterFields();
        }

        private void ClearTheaterFields()
        {
            txtTheaterId.Text = "";
            txtTheaterName.Text = "";
            txtCityLocation.Text = "";
            txtTheaterContact.Text = "";
            btnTheaterInsert.Enabled = true;
            btnTheaterUpdate.Enabled = false;
            lblTheaterMessage.Text = "";
        }

        private void ShowTheaterMessage(string message, string type)
        {
            lblTheaterMessage.Text = $"<div class='alert alert-{type}'>{message}</div>";
        }

        #endregion

        #region Hall Management

        private void BindHallGrid()
        {
            using (OracleConnection conn = new OracleConnection(connectionString))
            {
                string selectedTheater = ddlHallTheaterFilter != null ? ddlHallTheaterFilter.SelectedValue : "0";
                string query = @"SELECT h.HALL_ID, h.HALL_NAME, t.THEATER_NAME, h.HALL_CAPACITY, 
                                h.HALL_TYPE, h.HALL_STATUS, h.THEATER_ID
                                FROM HALL h
                                INNER JOIN THEATER t ON h.THEATER_ID = t.THEATER_ID";

                OracleCommand cmd = new OracleCommand();
                cmd.Connection = conn;

                if (!string.IsNullOrWhiteSpace(selectedTheater) && selectedTheater != "0")
                {
                    query += " WHERE h.THEATER_ID = :theaterId";
                    cmd.Parameters.Add(":theaterId", OracleDbType.Decimal).Value = Convert.ToInt32(selectedTheater);
                }

                query += " ORDER BY h.HALL_ID";
                cmd.CommandText = query;

                OracleDataAdapter adapter = new OracleDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                gvHalls.DataSource = dt;
                gvHalls.DataBind();
            }
        }

        private void LoadHallTheaterFilterDropdown()
        {
            using (OracleConnection conn = new OracleConnection(connectionString))
            {
                string query = "SELECT THEATER_ID, THEATER_NAME || ' - ' || CITY_LOCATION AS THEATER_INFO FROM THEATER ORDER BY THEATER_NAME";
                OracleDataAdapter adapter = new OracleDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                ddlHallTheaterFilter.DataSource = dt;
                ddlHallTheaterFilter.DataTextField = "THEATER_INFO";
                ddlHallTheaterFilter.DataValueField = "THEATER_ID";
                ddlHallTheaterFilter.DataBind();
                ddlHallTheaterFilter.Items.Insert(0, new ListItem("-- All Theaters --", "0"));
            }
        }

        private void LoadTheaterDropdown()
        {
            using (OracleConnection conn = new OracleConnection(connectionString))
            {
                string query = "SELECT THEATER_ID, THEATER_NAME || ' - ' || CITY_LOCATION as THEATER_INFO FROM THEATER ORDER BY THEATER_NAME";
                OracleDataAdapter adapter = new OracleDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                
                ddlTheater.DataSource = dt;
                ddlTheater.DataTextField = "THEATER_INFO";
                ddlTheater.DataValueField = "THEATER_ID";
                ddlTheater.DataBind();
                ddlTheater.Items.Insert(0, new ListItem("-- Select Theater --", "0"));
            }
        }

        protected void btnHallInsert_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(txtHallCapacity.Text, out int hallCapacity) || hallCapacity <= 0)
                {
                    ShowHallMessage("Error: Hall capacity must be greater than 0.", "danger");
                    return;
                }

                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();
                    string query = @"INSERT INTO HALL (HALL_NAME, HALL_CAPACITY, HALL_TYPE, HALL_STATUS, THEATER_ID) 
                                   VALUES (:name, :capacity, :type, :status, :theaterId)";
                    
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        cmd.Parameters.Add(":name", OracleDbType.Varchar2).Value = txtHallName.Text.Trim();
                        cmd.Parameters.Add(":capacity", OracleDbType.Decimal).Value = hallCapacity;
                        cmd.Parameters.Add(":type", OracleDbType.Varchar2).Value = 
                            string.IsNullOrEmpty(txtHallType.Text) ? (object)DBNull.Value : txtHallType.Text.Trim();
                        cmd.Parameters.Add(":status", OracleDbType.Varchar2).Value = ddlHallStatus.SelectedValue;
                        cmd.Parameters.Add(":theaterId", OracleDbType.Decimal).Value = Convert.ToInt32(ddlTheater.SelectedValue);
                        
                        cmd.ExecuteNonQuery();
                    }
                }
                
                ShowHallMessage("Hall inserted successfully!", "success");
                ClearHallFields();
                BindHallGrid();
            }
            catch (Exception ex)
            {
                ShowHallMessage("Error: " + ex.Message, "danger");
            }
        }

        protected void btnHallUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(txtHallCapacity.Text, out int hallCapacity) || hallCapacity <= 0)
                {
                    ShowHallMessage("Error: Hall capacity must be greater than 0.", "danger");
                    return;
                }

                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();
                    string query = @"UPDATE HALL SET HALL_NAME = :name, HALL_CAPACITY = :capacity, 
                                   HALL_TYPE = :type, HALL_STATUS = :status, THEATER_ID = :theaterId 
                                   WHERE HALL_ID = :id";
                    
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        cmd.Parameters.Add(":name", OracleDbType.Varchar2).Value = txtHallName.Text.Trim();
                        cmd.Parameters.Add(":capacity", OracleDbType.Decimal).Value = hallCapacity;
                        cmd.Parameters.Add(":type", OracleDbType.Varchar2).Value = 
                            string.IsNullOrEmpty(txtHallType.Text) ? (object)DBNull.Value : txtHallType.Text.Trim();
                        cmd.Parameters.Add(":status", OracleDbType.Varchar2).Value = ddlHallStatus.SelectedValue;
                        cmd.Parameters.Add(":theaterId", OracleDbType.Decimal).Value = Convert.ToInt32(ddlTheater.SelectedValue);
                        cmd.Parameters.Add(":id", OracleDbType.Decimal).Value = Convert.ToInt32(txtHallId.Text);
                        
                        cmd.ExecuteNonQuery();
                    }
                }
                
                ShowHallMessage("Hall updated successfully!", "success");
                ClearHallFields();
                BindHallGrid();
                btnHallInsert.Enabled = true;
                btnHallUpdate.Enabled = false;
            }
            catch (Exception ex)
            {
                ShowHallMessage("Error: " + ex.Message, "danger");
            }
        }

        protected void gvHalls_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int hallId = Convert.ToInt32(e.CommandArgument);
            
            if (e.CommandName == "EditHall")
            {
                LoadHallForEdit(hallId);
            }
            else if (e.CommandName == "DeleteHall")
            {
                DeleteHall(hallId);
            }
        }

        private void LoadHallForEdit(int hallId)
        {
            using (OracleConnection conn = new OracleConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT * FROM HALL WHERE HALL_ID = :id";
                
                using (OracleCommand cmd = new OracleCommand(query, conn))
                {
                    cmd.Parameters.Add(":id", OracleDbType.Decimal).Value = hallId;
                    
                    using (OracleDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            txtHallId.Text = reader["HALL_ID"].ToString();
                            txtHallName.Text = reader["HALL_NAME"].ToString();
                            txtHallCapacity.Text = reader["HALL_CAPACITY"].ToString();
                            txtHallType.Text = reader["HALL_TYPE"] != DBNull.Value ? reader["HALL_TYPE"].ToString() : "";
                            ddlHallStatus.SelectedValue = reader["HALL_STATUS"].ToString();
                            ddlTheater.SelectedValue = reader["THEATER_ID"].ToString();
                            
                            btnHallInsert.Enabled = false;
                            btnHallUpdate.Enabled = true;
                        }
                    }
                }
            }
        }

        private void DeleteHall(int hallId)
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();
                    string query = "DELETE FROM HALL WHERE HALL_ID = :id";
                    
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        cmd.Parameters.Add(":id", OracleDbType.Decimal).Value = hallId;
                        cmd.ExecuteNonQuery();
                    }
                }
                
                ShowHallMessage("Hall deleted successfully!", "success");
                BindHallGrid();
            }
            catch (Exception ex)
            {
                ShowHallMessage("Error: " + ex.Message, "danger");
            }
        }

        protected void btnHallClear_Click(object sender, EventArgs e)
        {
            ClearHallFields();
        }

        protected void ddlHallTheaterFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindHallGrid();
        }

        protected void btnHallResetFilter_Click(object sender, EventArgs e)
        {
            ddlHallTheaterFilter.SelectedIndex = 0;
            BindHallGrid();
        }

        private void ClearHallFields()
        {
            txtHallId.Text = "";
            txtHallName.Text = "";
            txtHallCapacity.Text = "";
            txtHallType.Text = "";
            ddlHallStatus.SelectedIndex = 0;
            ddlTheater.SelectedIndex = 0;
            btnHallInsert.Enabled = true;
            btnHallUpdate.Enabled = false;
            lblHallMessage.Text = "";
        }

        private void ShowHallMessage(string message, string type)
        {
            lblHallMessage.Text = $"<div class='alert alert-{type}'>{message}</div>";
        }

        #endregion
    }
}
