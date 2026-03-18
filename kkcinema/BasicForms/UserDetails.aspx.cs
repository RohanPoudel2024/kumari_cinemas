using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using Oracle.ManagedDataAccess.Client;
using System.Configuration;

namespace kkcinema
{
    public partial class UserDetails : System.Web.UI.Page
    {
        private string connectionString = ConfigurationManager.ConnectionStrings["OracleConnection"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindGrid();
                btnUpdate.Enabled = false;
            }
        }

        private void BindGrid()
        {
            using (OracleConnection conn = new OracleConnection(connectionString))
            {
                string selectedRole = ddlRoleFilter != null ? ddlRoleFilter.SelectedValue : string.Empty;
                string query = "SELECT USER_ID, USERNAME, ADDRESS, EMAIL, PHONE, ROLE FROM USERS";

                OracleCommand cmd = new OracleCommand();
                cmd.Connection = conn;

                if (!string.IsNullOrWhiteSpace(selectedRole))
                {
                    query += " WHERE ROLE = :role";
                    cmd.Parameters.Add(":role", OracleDbType.Varchar2).Value = selectedRole;
                }

                query += " ORDER BY USER_ID";
                cmd.CommandText = query;

                OracleDataAdapter adapter = new OracleDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                gvUsers.DataSource = dt;
                gvUsers.DataBind();
            }
        }

        protected void btnInsert_Click(object sender, EventArgs e)
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();
                    string query = @"INSERT INTO USERS (USERNAME, ADDRESS, EMAIL, PHONE, ROLE, PASSWORD_HASH) 
                                   VALUES (:username, :address, :email, :phone, :role, :password)";
                    
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        cmd.Parameters.Add(":username", OracleDbType.Varchar2).Value = txtUsername.Text.Trim();
                        cmd.Parameters.Add(":address", OracleDbType.Varchar2).Value = string.IsNullOrEmpty(txtAddress.Text) ? (object)DBNull.Value : txtAddress.Text.Trim();
                        cmd.Parameters.Add(":email", OracleDbType.Varchar2).Value = txtEmail.Text.Trim();
                        cmd.Parameters.Add(":phone", OracleDbType.Varchar2).Value = string.IsNullOrEmpty(txtPhone.Text) ? (object)DBNull.Value : txtPhone.Text.Trim();
                        cmd.Parameters.Add(":role", OracleDbType.Varchar2).Value = ddlRole.SelectedValue;
                        
                        // Simple password hashing (in production, use proper hashing like BCrypt)
                        string passwordHash = string.IsNullOrEmpty(txtPassword.Text) ? null : HashPassword(txtPassword.Text);
                        cmd.Parameters.Add(":password", OracleDbType.Varchar2).Value = (object)passwordHash ?? DBNull.Value;
                        
                        cmd.ExecuteNonQuery();
                    }
                }
                
                ShowMessage("User inserted successfully!", "success");
                ClearFields();
                BindGrid();
            }
            catch (OracleException ex)
            {
                if (ex.Number == 1)
                {
                    ShowMessage("Error: Email already exists. Please use a different email address.", "danger");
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
                    string query = @"UPDATE USERS SET USERNAME = :username, ADDRESS = :address, 
                                   EMAIL = :email, PHONE = :phone, ROLE = :role";
                    
                    // Only update password if a new one is provided
                    if (!string.IsNullOrEmpty(txtPassword.Text))
                    {
                        query += ", PASSWORD_HASH = :password";
                    }
                    
                    query += " WHERE USER_ID = :userId";
                    
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        cmd.Parameters.Add(":username", OracleDbType.Varchar2).Value = txtUsername.Text.Trim();
                        cmd.Parameters.Add(":address", OracleDbType.Varchar2).Value = string.IsNullOrEmpty(txtAddress.Text) ? (object)DBNull.Value : txtAddress.Text.Trim();
                        cmd.Parameters.Add(":email", OracleDbType.Varchar2).Value = txtEmail.Text.Trim();
                        cmd.Parameters.Add(":phone", OracleDbType.Varchar2).Value = string.IsNullOrEmpty(txtPhone.Text) ? (object)DBNull.Value : txtPhone.Text.Trim();
                        cmd.Parameters.Add(":role", OracleDbType.Varchar2).Value = ddlRole.SelectedValue;
                        
                        if (!string.IsNullOrEmpty(txtPassword.Text))
                        {
                            cmd.Parameters.Add(":password", OracleDbType.Varchar2).Value = HashPassword(txtPassword.Text);
                        }
                        
                        cmd.Parameters.Add(":userId", OracleDbType.Decimal).Value = Convert.ToInt32(txtUserId.Text);
                        
                        cmd.ExecuteNonQuery();
                    }
                }
                
                ShowMessage("User updated successfully!", "success");
                ClearFields();
                BindGrid();
                btnInsert.Enabled = true;
                btnUpdate.Enabled = false;
            }
            catch (OracleException ex)
            {
                if (ex.Number == 1)
                {
                    ShowMessage("Error: Email already exists. Please use a different email address.", "danger");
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

        protected void gvUsers_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int userId = Convert.ToInt32(e.CommandArgument);
            
            if (e.CommandName == "EditUser")
            {
                LoadUserForEdit(userId);
            }
            else if (e.CommandName == "DeleteUser")
            {
                DeleteUser(userId);
            }
        }

        private void LoadUserForEdit(int userId)
        {
            using (OracleConnection conn = new OracleConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT * FROM USERS WHERE USER_ID = :userId";
                
                using (OracleCommand cmd = new OracleCommand(query, conn))
                {
                    cmd.Parameters.Add(":userId", OracleDbType.Decimal).Value = userId;
                    
                    using (OracleDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            txtUserId.Text = reader["USER_ID"].ToString();
                            txtUsername.Text = reader["USERNAME"].ToString();
                            txtAddress.Text = reader["ADDRESS"] != DBNull.Value ? reader["ADDRESS"].ToString() : "";
                            txtEmail.Text = reader["EMAIL"].ToString();
                            txtPhone.Text = reader["PHONE"] != DBNull.Value ? reader["PHONE"].ToString() : "";
                            ddlRole.SelectedValue = reader["ROLE"].ToString();
                            txtPassword.Text = ""; // Don't show password
                            
                            btnInsert.Enabled = false;
                            btnUpdate.Enabled = true;
                        }
                    }
                }
            }
        }

        private void DeleteUser(int userId)
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();
                    string query = "DELETE FROM USERS WHERE USER_ID = :userId";
                    
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        cmd.Parameters.Add(":userId", OracleDbType.Decimal).Value = userId;
                        cmd.ExecuteNonQuery();
                    }
                }
                
                ShowMessage("User deleted successfully!", "success");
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

        protected void ddlRoleFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindGrid();
        }

        protected void btnResetFilter_Click(object sender, EventArgs e)
        {
            ddlRoleFilter.SelectedIndex = 0;
            BindGrid();
        }

        private void ClearFields()
        {
            txtUserId.Text = "";
            txtUsername.Text = "";
            txtAddress.Text = "";
            txtEmail.Text = "";
            txtPhone.Text = "";
            txtPassword.Text = "";
            ddlRole.SelectedIndex = 0;
            btnInsert.Enabled = true;
            btnUpdate.Enabled = false;
            lblMessage.Text = "";
        }

        private void ShowMessage(string message, string type)
        {
            lblMessage.Text = $"<div class='alert alert-{type}'>{message}</div>";
        }

        private string HashPassword(string password)
        {
            // Simple hash for demonstration - use BCrypt or similar in production
            using (var sha256 = System.Security.Cryptography.SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(System.Text.Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(bytes);
            }
        }
    }
}
