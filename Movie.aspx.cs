using System;
using System.Configuration;
using System.Data;
using Oracle.ManagedDataAccess.Client;

namespace Hello_Webform
{
    public partial class Movie : System.Web.UI.Page
    {
        // Connection string from Web.config
        private string connectionString = ConfigurationManager.ConnectionStrings["OracleDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadMovies();
            }
        }

        // Load all movies into GridView
        private void LoadMovies()
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    string query = "SELECT MOVIE_ID, TITLE, DURATION, LANGUAGE, GENRE, RELEASE_DATE, RATING, MOVIE_STATUS " +
                                  "FROM MOVIE ORDER BY TITLE";
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        using (OracleDataAdapter da = new OracleDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            da.Fill(dt);
                            gvMovies.DataSource = dt;
                            gvMovies.DataBind();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error loading movies: " + ex.Message;
            }
        }

        // Clear form fields
        private void ClearForm()
        {
            txtMovieId.Text = "";
            txtTitle.Text = "";
            txtDuration.Text = "";
            ddlLanguage.SelectedIndex = 0;
            ddlGenre.SelectedIndex = 0;
            txtReleaseDate.Text = "";
            txtRating.Text = "";
            ddlMovieStatus.SelectedIndex = 0;
            lblMessage.Text = "";
        }

        // Get next movie ID
        private int GetNextMovieId()
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    string query = "SELECT NVL(MAX(MOVIE_ID), 0) + 1 FROM MOVIE";
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        conn.Open();
                        object result = cmd.ExecuteScalar();
                        conn.Close();
                        return Convert.ToInt32(result);
                    }
                }
            }
            catch (Exception)
            {
                return 1; // Default to 1 if there's an error
            }
        }

        // Save new movie
        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtTitle.Text) || string.IsNullOrEmpty(txtDuration.Text) ||
                    ddlLanguage.SelectedIndex == 0 || ddlGenre.SelectedIndex == 0)
                {
                    lblMessage.Text = "Title, Duration, Language, and Genre are required!";
                    return;
                }

                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    string query = "INSERT INTO MOVIE (MOVIE_ID, TITLE, DURATION, LANGUAGE, GENRE, RELEASE_DATE, RATING, MOVIE_STATUS) " +
                                  "VALUES (:MOVIE_ID, :TITLE, :DURATION, :LANGUAGE, :GENRE, :RELEASE_DATE, :RATING, :MOVIE_STATUS)";
                    
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        int movieId = GetNextMovieId();
                        cmd.Parameters.Add(":MOVIE_ID", OracleDbType.Int32).Value = movieId;
                        cmd.Parameters.Add(":TITLE", OracleDbType.Varchar2).Value = txtTitle.Text;
                        cmd.Parameters.Add(":DURATION", OracleDbType.Int32).Value = Convert.ToInt32(txtDuration.Text);
                        cmd.Parameters.Add(":LANGUAGE", OracleDbType.Varchar2).Value = ddlLanguage.SelectedValue;
                        cmd.Parameters.Add(":GENRE", OracleDbType.Varchar2).Value = ddlGenre.SelectedValue;
                        
                        if (!string.IsNullOrEmpty(txtReleaseDate.Text))
                            cmd.Parameters.Add(":RELEASE_DATE", OracleDbType.Date).Value = Convert.ToDateTime(txtReleaseDate.Text);
                        else
                            cmd.Parameters.Add(":RELEASE_DATE", OracleDbType.Date).Value = DBNull.Value;
                        
                        if (!string.IsNullOrEmpty(txtRating.Text))
                            cmd.Parameters.Add(":RATING", OracleDbType.Decimal).Value = Convert.ToDecimal(txtRating.Text);
                        else
                            cmd.Parameters.Add(":RATING", OracleDbType.Decimal).Value = DBNull.Value;
                        
                        cmd.Parameters.Add(":MOVIE_STATUS", OracleDbType.Varchar2).Value = ddlMovieStatus.SelectedValue;
                        
                        conn.Open();
                        cmd.ExecuteNonQuery();
                        conn.Close();
                    }
                }
                
                lblMessage.Text = "Movie saved successfully!";
                ClearForm();
                LoadMovies();
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error saving movie: " + ex.Message;
            }
        }

        // Update existing movie
        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtMovieId.Text))
                {
                    lblMessage.Text = "Movie ID is required for update!";
                    return;
                }

                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    string query = "UPDATE MOVIE SET TITLE = :TITLE, DURATION = :DURATION, LANGUAGE = :LANGUAGE, " +
                                  "GENRE = :GENRE, RELEASE_DATE = :RELEASE_DATE, RATING = :RATING, MOVIE_STATUS = :MOVIE_STATUS " +
                                  "WHERE MOVIE_ID = :MOVIE_ID";
                    
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        cmd.Parameters.Add(":TITLE", OracleDbType.Varchar2).Value = txtTitle.Text;
                        cmd.Parameters.Add(":DURATION", OracleDbType.Int32).Value = Convert.ToInt32(txtDuration.Text);
                        cmd.Parameters.Add(":LANGUAGE", OracleDbType.Varchar2).Value = ddlLanguage.SelectedValue;
                        cmd.Parameters.Add(":GENRE", OracleDbType.Varchar2).Value = ddlGenre.SelectedValue;
                        
                        if (!string.IsNullOrEmpty(txtReleaseDate.Text))
                            cmd.Parameters.Add(":RELEASE_DATE", OracleDbType.Date).Value = Convert.ToDateTime(txtReleaseDate.Text);
                        else
                            cmd.Parameters.Add(":RELEASE_DATE", OracleDbType.Date).Value = DBNull.Value;
                        
                        if (!string.IsNullOrEmpty(txtRating.Text))
                            cmd.Parameters.Add(":RATING", OracleDbType.Decimal).Value = Convert.ToDecimal(txtRating.Text);
                        else
                            cmd.Parameters.Add(":RATING", OracleDbType.Decimal).Value = DBNull.Value;
                        
                        cmd.Parameters.Add(":MOVIE_STATUS", OracleDbType.Varchar2).Value = ddlMovieStatus.SelectedValue;
                        cmd.Parameters.Add(":MOVIE_ID", OracleDbType.Int32).Value = Convert.ToInt32(txtMovieId.Text);
                        
                        conn.Open();
                        int rowsAffected = cmd.ExecuteNonQuery();
                        conn.Close();
                        
                        if (rowsAffected > 0)
                        {
                            lblMessage.Text = "Movie updated successfully!";
                            ClearForm();
                            LoadMovies();
                        }
                        else
                        {
                            lblMessage.Text = "Movie not found!";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error updating movie: " + ex.Message;
            }
        }

        // Delete movie
        protected void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtMovieId.Text))
                {
                    lblMessage.Text = "Movie ID is required for deletion!";
                    return;
                }

                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    string query = "DELETE FROM MOVIE WHERE MOVIE_ID = :MOVIE_ID";
                    
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        cmd.Parameters.Add(":MOVIE_ID", OracleDbType.Int32).Value = Convert.ToInt32(txtMovieId.Text);
                        
                        conn.Open();
                        int rowsAffected = cmd.ExecuteNonQuery();
                        conn.Close();
                        
                        if (rowsAffected > 0)
                        {
                            lblMessage.Text = "Movie deleted successfully!";
                            ClearForm();
                            LoadMovies();
                        }
                        else
                        {
                            lblMessage.Text = "Movie not found!";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error deleting movie: " + ex.Message;
            }
        }

        // Clear form
        protected void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        // Select movie from GridView
        protected void gvMovies_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                int movieId = Convert.ToInt32(gvMovies.SelectedDataKey.Value);
                
                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    string query = "SELECT MOVIE_ID, TITLE, DURATION, LANGUAGE, GENRE, RELEASE_DATE, RATING, MOVIE_STATUS " +
                                  "FROM MOVIE WHERE MOVIE_ID = :MOVIE_ID";
                    
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        cmd.Parameters.Add(":MOVIE_ID", OracleDbType.Int32).Value = movieId;
                        
                        conn.Open();
                        using (OracleDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                txtMovieId.Text = reader["MOVIE_ID"].ToString();
                                txtTitle.Text = reader["TITLE"].ToString();
                                txtDuration.Text = reader["DURATION"].ToString();
                                
                                // Set dropdown values
                                string language = reader["LANGUAGE"].ToString();
                                ddlLanguage.SelectedValue = language;
                                
                                string genre = reader["GENRE"].ToString();
                                ddlGenre.SelectedValue = genre;
                                
                                // Handle date
                                if (reader["RELEASE_DATE"] != DBNull.Value)
                                    txtReleaseDate.Text = Convert.ToDateTime(reader["RELEASE_DATE"]).ToString("yyyy-MM-dd");
                                else
                                    txtReleaseDate.Text = "";
                                
                                // Handle rating
                                if (reader["RATING"] != DBNull.Value)
                                    txtRating.Text = reader["RATING"].ToString();
                                else
                                    txtRating.Text = "";
                                
                                // Set status dropdown
                                string status = reader["MOVIE_STATUS"].ToString();
                                ddlMovieStatus.SelectedValue = status;
                            }
                        }
                        conn.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error loading movie details: " + ex.Message;
            }
        }
    }
}
