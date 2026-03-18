using System;
using System.Data;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;
using Oracle.ManagedDataAccess.Client;
using System.Configuration;

namespace kkcinema
{
    public partial class MovieDetails : System.Web.UI.Page
    {
        private string connectionString = ConfigurationManager.ConnectionStrings["OracleConnection"].ConnectionString;
        private const int MAX_IMAGE_SIZE = 5242880; // 5MB in bytes

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadGenreFilterDropdown();
                BindGrid();
                btnUpdate.Enabled = false;
            }
        }

        private void LoadGenreFilterDropdown()
        {
            using (OracleConnection conn = new OracleConnection(connectionString))
            {
                string query = "SELECT DISTINCT GENRE FROM MOVIE WHERE GENRE IS NOT NULL ORDER BY GENRE";
                OracleDataAdapter adapter = new OracleDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                ddlGenreFilter.DataSource = dt;
                ddlGenreFilter.DataTextField = "GENRE";
                ddlGenreFilter.DataValueField = "GENRE";
                ddlGenreFilter.DataBind();
                ddlGenreFilter.Items.Insert(0, new ListItem("-- All Genres --", ""));
            }
        }

        private void BindGrid()
        {
            using (OracleConnection conn = new OracleConnection(connectionString))
            {
                string selectedGenre = ddlGenreFilter != null ? ddlGenreFilter.SelectedValue : string.Empty;
                string query = @"SELECT MOVIE_ID, TITLE, DURATION, LANGUAGE, GENRE, RELEASE_DATE, 
                                DESCRIPTION, CASE WHEN IMAGE_BLOB IS NOT NULL THEN 1 ELSE 0 END as HAS_IMAGE 
                                FROM MOVIE";

                OracleCommand cmd = new OracleCommand();
                cmd.Connection = conn;

                if (!string.IsNullOrWhiteSpace(selectedGenre))
                {
                    query += " WHERE GENRE = :genre";
                    cmd.Parameters.Add(":genre", OracleDbType.Varchar2).Value = selectedGenre;
                }

                query += " ORDER BY MOVIE_ID DESC";
                cmd.CommandText = query;

                OracleDataAdapter adapter = new OracleDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                gvMovies.DataSource = dt;
                gvMovies.DataBind();
            }
        }

        protected void btnInsert_Click(object sender, EventArgs e)
        {
            try
            {
                byte[] imageData = null;
                
                // Handle image upload
                if (fileUploadImage.HasFile)
                {
                    if (fileUploadImage.PostedFile.ContentLength > MAX_IMAGE_SIZE)
                    {
                        ShowMessage("Image size must be less than 5MB", "warning");
                        return;
                    }
                    
                    imageData = fileUploadImage.FileBytes;
                }

                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();
                    string query = @"INSERT INTO MOVIE (TITLE, DURATION, LANGUAGE, GENRE, RELEASE_DATE, DESCRIPTION, IMAGE_BLOB) 
                                   VALUES (:title, :duration, :language, :genre, :releaseDate, :description, :imageBlob)";
                    
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        cmd.Parameters.Add(":title", OracleDbType.Varchar2).Value = txtTitle.Text.Trim();
                        cmd.Parameters.Add(":duration", OracleDbType.Decimal).Value = 
                            string.IsNullOrEmpty(txtDuration.Text) ? (object)DBNull.Value : Convert.ToInt32(txtDuration.Text);
                        cmd.Parameters.Add(":language", OracleDbType.Varchar2).Value = 
                            string.IsNullOrEmpty(txtLanguage.Text) ? (object)DBNull.Value : txtLanguage.Text.Trim();
                        cmd.Parameters.Add(":genre", OracleDbType.Varchar2).Value = 
                            string.IsNullOrEmpty(txtGenre.Text) ? (object)DBNull.Value : txtGenre.Text.Trim();
                        cmd.Parameters.Add(":releaseDate", OracleDbType.Date).Value = 
                            string.IsNullOrEmpty(txtReleaseDate.Text) ? (object)DBNull.Value : Convert.ToDateTime(txtReleaseDate.Text);
                        cmd.Parameters.Add(":description", OracleDbType.Varchar2).Value = 
                            string.IsNullOrEmpty(txtDescription.Text) ? (object)DBNull.Value : txtDescription.Text.Trim();
                        cmd.Parameters.Add(":imageBlob", OracleDbType.Blob).Value = 
                            imageData != null ? (object)imageData : DBNull.Value;
                        
                        cmd.ExecuteNonQuery();
                    }
                }
                
                ShowMessage("Movie inserted successfully!", "success");
                ClearFields();
                LoadGenreFilterDropdown();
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
                byte[] imageData = null;
                bool updateImage = false;
                
                // Handle image upload
                if (fileUploadImage.HasFile)
                {
                    if (fileUploadImage.PostedFile.ContentLength > MAX_IMAGE_SIZE)
                    {
                        ShowMessage("Image size must be less than 5MB", "warning");
                        return;
                    }
                    
                    imageData = fileUploadImage.FileBytes;
                    updateImage = true;
                }

                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();
                    string query = @"UPDATE MOVIE SET TITLE = :title, DURATION = :duration, 
                                   LANGUAGE = :language, GENRE = :genre, RELEASE_DATE = :releaseDate, 
                                   DESCRIPTION = :description";
                    
                    if (updateImage)
                    {
                        query += ", IMAGE_BLOB = :imageBlob";
                    }
                    
                    query += " WHERE MOVIE_ID = :movieId";
                    
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        cmd.Parameters.Add(":title", OracleDbType.Varchar2).Value = txtTitle.Text.Trim();
                        cmd.Parameters.Add(":duration", OracleDbType.Decimal).Value = 
                            string.IsNullOrEmpty(txtDuration.Text) ? (object)DBNull.Value : Convert.ToInt32(txtDuration.Text);
                        cmd.Parameters.Add(":language", OracleDbType.Varchar2).Value = 
                            string.IsNullOrEmpty(txtLanguage.Text) ? (object)DBNull.Value : txtLanguage.Text.Trim();
                        cmd.Parameters.Add(":genre", OracleDbType.Varchar2).Value = 
                            string.IsNullOrEmpty(txtGenre.Text) ? (object)DBNull.Value : txtGenre.Text.Trim();
                        cmd.Parameters.Add(":releaseDate", OracleDbType.Date).Value = 
                            string.IsNullOrEmpty(txtReleaseDate.Text) ? (object)DBNull.Value : Convert.ToDateTime(txtReleaseDate.Text);
                        cmd.Parameters.Add(":description", OracleDbType.Varchar2).Value = 
                            string.IsNullOrEmpty(txtDescription.Text) ? (object)DBNull.Value : txtDescription.Text.Trim();
                        
                        if (updateImage)
                        {
                            cmd.Parameters.Add(":imageBlob", OracleDbType.Blob).Value = imageData;
                        }
                        
                        cmd.Parameters.Add(":movieId", OracleDbType.Decimal).Value = Convert.ToInt32(txtMovieId.Text);
                        
                        cmd.ExecuteNonQuery();
                    }
                }
                
                ShowMessage("Movie updated successfully!", "success");
                ClearFields();
                LoadGenreFilterDropdown();
                BindGrid();
                btnInsert.Enabled = true;
                btnUpdate.Enabled = false;
            }
            catch (Exception ex)
            {
                ShowMessage("Error: " + ex.Message, "danger");
            }
        }

        protected void gvMovies_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int movieId = Convert.ToInt32(e.CommandArgument);
            
            if (e.CommandName == "EditMovie")
            {
                LoadMovieForEdit(movieId);
            }
            else if (e.CommandName == "DeleteMovie")
            {
                DeleteMovie(movieId);
            }
        }

        protected void gvMovies_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvMovies.PageIndex = e.NewPageIndex;
            BindGrid();
        }

        protected void ddlGenreFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            gvMovies.PageIndex = 0;
            BindGrid();
        }

        protected void btnResetGenreFilter_Click(object sender, EventArgs e)
        {
            ddlGenreFilter.SelectedIndex = 0;
            gvMovies.PageIndex = 0;
            BindGrid();
        }

        private void LoadMovieForEdit(int movieId)
        {
            using (OracleConnection conn = new OracleConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT * FROM MOVIE WHERE MOVIE_ID = :movieId";
                
                using (OracleCommand cmd = new OracleCommand(query, conn))
                {
                    cmd.Parameters.Add(":movieId", OracleDbType.Decimal).Value = movieId;
                    
                    using (OracleDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            txtMovieId.Text = reader["MOVIE_ID"].ToString();
                            txtTitle.Text = reader["TITLE"].ToString();
                            txtDuration.Text = reader["DURATION"] != DBNull.Value ? reader["DURATION"].ToString() : "";
                            txtLanguage.Text = reader["LANGUAGE"] != DBNull.Value ? reader["LANGUAGE"].ToString() : "";
                            txtGenre.Text = reader["GENRE"] != DBNull.Value ? reader["GENRE"].ToString() : "";
                            txtReleaseDate.Text = reader["RELEASE_DATE"] != DBNull.Value ? 
                                Convert.ToDateTime(reader["RELEASE_DATE"]).ToString("yyyy-MM-dd") : "";
                            txtDescription.Text = reader["DESCRIPTION"] != DBNull.Value ? reader["DESCRIPTION"].ToString() : "";
                            
                            btnInsert.Enabled = false;
                            btnUpdate.Enabled = true;
                        }
                    }
                }
            }
        }

        private void DeleteMovie(int movieId)
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();
                    string query = "DELETE FROM MOVIE WHERE MOVIE_ID = :movieId";
                    
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        cmd.Parameters.Add(":movieId", OracleDbType.Decimal).Value = movieId;
                        cmd.ExecuteNonQuery();
                    }
                }
                
                ShowMessage("Movie deleted successfully!", "success");
                LoadGenreFilterDropdown();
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
            txtMovieId.Text = "";
            txtTitle.Text = "";
            txtDuration.Text = "";
            txtLanguage.Text = "";
            txtGenre.Text = "";
            txtReleaseDate.Text = "";
            txtDescription.Text = "";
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
