using System;
using System.Configuration;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using Oracle.ManagedDataAccess.Client;

namespace kkcinema
{
    public partial class BrowseMovies : System.Web.UI.Page
    {
        private string connectionString = ConfigurationManager.ConnectionStrings["OracleConnection"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadCities();
                LoadGenres();
                LoadMovies();
            }
        }

        private void LoadCities()
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    string query = "SELECT DISTINCT CITY_LOCATION FROM THEATER ORDER BY CITY_LOCATION";
                    OracleDataAdapter adapter = new OracleDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    ddlCity.DataSource = dt;
                    ddlCity.DataTextField = "CITY_LOCATION";
                    ddlCity.DataValueField = "CITY_LOCATION";
                    ddlCity.DataBind();
                    ddlCity.Items.Insert(0, new ListItem("-- All Cities --", "0"));
                }
            }
            catch { }
        }

        private void LoadGenres()
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    string query = "SELECT DISTINCT GENRE FROM MOVIE WHERE GENRE IS NOT NULL ORDER BY GENRE";
                    OracleDataAdapter adapter = new OracleDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    foreach (DataRow row in dt.Rows)
                    {
                        ddlGenre.Items.Add(new ListItem(row["GENRE"].ToString(), row["GENRE"].ToString()));
                    }
                }
            }
            catch { }
        }

        private void LoadMovies()
        {
            try
            {
                string query = @"
                    SELECT DISTINCT
                        m.MOVIE_ID,
                        m.TITLE,
                        m.GENRE,
                        m.LANGUAGE,
                        m.DURATION,
                        m.RELEASE_DATE,
                        m.DESCRIPTION
                    FROM MOVIE m
                    JOIN SHOWTIME st ON st.MOVIE_ID = m.MOVIE_ID
                    WHERE st.SHOW_DATE >= TRUNC(SYSDATE)
                    ";

                if (ddlCity.SelectedValue != "0")
                {
                    query += @"
                        AND st.HALL_ID IN (
                            SELECT h.HALL_ID FROM HALL h
                            JOIN THEATER th ON th.THEATER_ID = h.THEATER_ID
                            WHERE th.CITY_LOCATION = :p_city
                        )
                    ";
                }

                if (!string.IsNullOrEmpty(ddlGenre.SelectedValue) && ddlGenre.SelectedValue != "")
                {
                    query += " AND m.GENRE = :p_genre ";
                }

                query += " ORDER BY m.RELEASE_DATE DESC";

                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    OracleCommand cmd = new OracleCommand(query, conn);

                    if (ddlCity.SelectedValue != "0")
                    {
                        cmd.Parameters.Add(":p_city", OracleDbType.Varchar2).Value = ddlCity.SelectedValue;
                    }

                    if (!string.IsNullOrEmpty(ddlGenre.SelectedValue) && ddlGenre.SelectedValue != "")
                    {
                        cmd.Parameters.Add(":p_genre", OracleDbType.Varchar2).Value = ddlGenre.SelectedValue;
                    }

                    OracleDataAdapter adapter = new OracleDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    rptMovies.DataSource = dt;
                    rptMovies.DataBind();
                    pnlNoResults.Visible = dt.Rows.Count == 0;
                }
            }
            catch (Exception)
            {
                pnlNoResults.Visible = true;
            }
        }

        protected void ddlCity_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadMovies();
        }

        protected void ddlGenre_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadMovies();
        }

        protected void btnClearFilters_Click(object sender, EventArgs e)
        {
            ddlCity.SelectedValue = "0";
            ddlGenre.SelectedValue = "";
            LoadMovies();
        }
    }
}
