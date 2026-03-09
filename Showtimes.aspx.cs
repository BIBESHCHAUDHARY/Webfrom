using System;
using System.Configuration;
using System.Data;
using Oracle.ManagedDataAccess.Client;

namespace Hello_Webform
{
    public partial class Showtimes : System.Web.UI.Page
    {
        // Connection string from Web.config
        private string connectionString = ConfigurationManager.ConnectionStrings["OracleDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadHalls();
                LoadMovies();
                LoadShowtimes();
            }
        }

        // Load halls into dropdown
        private void LoadHalls()
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    string query = "SELECT h.HALL_ID, c.CINEMA_NAME || ' - ' || h.HALL_LABEL AS HALL_INFO " +
                                  "FROM HALL h " +
                                  "JOIN CINEMA c ON h.CINEMA_ID = c.CINEMA_ID " +
                                  "ORDER BY c.CINEMA_NAME, h.HALL_LABEL";
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        using (OracleDataAdapter da = new OracleDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            da.Fill(dt);
                            
                            ddlHallId.DataSource = dt;
                            ddlHallId.DataTextField = "HALL_INFO";
                            ddlHallId.DataValueField = "HALL_ID";
                            ddlHallId.DataBind();
                            
                            ddlHallId.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select Hall", ""));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error loading halls: " + ex.Message;
            }
        }

        // Load movies into dropdown
        private void LoadMovies()
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    string query = "SELECT MOVIE_ID, TITLE FROM MOVIE WHERE MOVIE_STATUS = 'Now Showing' ORDER BY TITLE";
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        using (OracleDataAdapter da = new OracleDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            da.Fill(dt);
                            
                            ddlMovieId.DataSource = dt;
                            ddlMovieId.DataTextField = "TITLE";
                            ddlMovieId.DataValueField = "MOVIE_ID";
                            ddlMovieId.DataBind();
                            
                            ddlMovieId.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select Movie", ""));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error loading movies: " + ex.Message;
            }
        }

        // Load all showtimes into GridView
        private void LoadShowtimes()
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    string query = "SELECT s.SHOW_ID, c.CINEMA_NAME || ' - ' || h.HALL_LABEL AS HALL_INFO, " +
                                  "m.TITLE AS MOVIE_TITLE, s.SHOW_DATE, s.SHOW_TIME, s.TICKET_PRICE, " +
                                  "CASE WHEN s.IS_HOLIDAY = 1 THEN 'Yes' ELSE 'No' END AS IS_HOLIDAY, " +
                                  "CASE WHEN s.IS_NEW_RELEASE = 1 THEN 'Yes' ELSE 'No' END AS IS_NEW_RELEASE " +
                                  "FROM SHOW s " +
                                  "JOIN HALL h ON s.HALL_ID = h.HALL_ID " +
                                  "JOIN CINEMA c ON h.CINEMA_ID = c.CINEMA_ID " +
                                  "JOIN MOVIE m ON s.MOVIE_ID = m.MOVIE_ID " +
                                  "ORDER BY s.SHOW_DATE, s.SHOW_TIME";
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        using (OracleDataAdapter da = new OracleDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            da.Fill(dt);
                            gvShowtimes.DataSource = dt;
                            gvShowtimes.DataBind();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error loading showtimes: " + ex.Message;
            }
        }

        // Clear form fields
        private void ClearForm()
        {
            txtShowId.Text = "";
            ddlHallId.SelectedIndex = 0;
            ddlMovieId.SelectedIndex = 0;
            txtShowDate.Text = "";
            txtShowTime.Text = "";
            txtTicketPrice.Text = "";
            chkIsHoliday.Checked = false;
            chkIsNewRelease.Checked = false;
            lblMessage.Text = "";
        }

        // Get next show ID
        private int GetNextShowId()
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    string query = "SELECT NVL(MAX(SHOW_ID), 0) + 1 FROM SHOW";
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

        // Save new showtime
        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(ddlHallId.SelectedValue) || string.IsNullOrEmpty(ddlMovieId.SelectedValue) ||
                    string.IsNullOrEmpty(txtShowDate.Text) || string.IsNullOrEmpty(txtShowTime.Text) ||
                    string.IsNullOrEmpty(txtTicketPrice.Text))
                {
                    lblMessage.Text = "Hall, Movie, Show Date, Show Time, and Ticket Price are required!";
                    return;
                }

                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    string query = "INSERT INTO SHOW (SHOW_ID, HALL_ID, MOVIE_ID, SHOW_DATE, SHOW_TIME, TICKET_PRICE, IS_HOLIDAY, IS_NEW_RELEASE) " +
                                  "VALUES (:SHOW_ID, :HALL_ID, :MOVIE_ID, :SHOW_DATE, :SHOW_TIME, :TICKET_PRICE, :IS_HOLIDAY, :IS_NEW_RELEASE)";
                    
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        int showId = GetNextShowId();
                        cmd.Parameters.Add(":SHOW_ID", OracleDbType.Int32).Value = showId;
                        cmd.Parameters.Add(":HALL_ID", OracleDbType.Int32).Value = Convert.ToInt32(ddlHallId.SelectedValue);
                        cmd.Parameters.Add(":MOVIE_ID", OracleDbType.Int32).Value = Convert.ToInt32(ddlMovieId.SelectedValue);
                        cmd.Parameters.Add(":SHOW_DATE", OracleDbType.Date).Value = Convert.ToDateTime(txtShowDate.Text);
                        cmd.Parameters.Add(":SHOW_TIME", OracleDbType.Varchar2).Value = txtShowTime.Text;
                        cmd.Parameters.Add(":TICKET_PRICE", OracleDbType.Decimal).Value = Convert.ToDecimal(txtTicketPrice.Text);
                        cmd.Parameters.Add(":IS_HOLIDAY", OracleDbType.Int32).Value = chkIsHoliday.Checked ? 1 : 0;
                        cmd.Parameters.Add(":IS_NEW_RELEASE", OracleDbType.Int32).Value = chkIsNewRelease.Checked ? 1 : 0;
                        
                        conn.Open();
                        cmd.ExecuteNonQuery();
                        conn.Close();
                    }
                }
                
                lblMessage.Text = "Showtime saved successfully!";
                ClearForm();
                LoadShowtimes();
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error saving showtime: " + ex.Message;
            }
        }

        // Update existing showtime
        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtShowId.Text))
                {
                    lblMessage.Text = "Show ID is required for update!";
                    return;
                }

                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    string query = "UPDATE SHOW SET HALL_ID = :HALL_ID, MOVIE_ID = :MOVIE_ID, " +
                                  "SHOW_DATE = :SHOW_DATE, SHOW_TIME = :SHOW_TIME, TICKET_PRICE = :TICKET_PRICE, " +
                                  "IS_HOLIDAY = :IS_HOLIDAY, IS_NEW_RELEASE = :IS_NEW_RELEASE " +
                                  "WHERE SHOW_ID = :SHOW_ID";
                    
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        cmd.Parameters.Add(":HALL_ID", OracleDbType.Int32).Value = Convert.ToInt32(ddlHallId.SelectedValue);
                        cmd.Parameters.Add(":MOVIE_ID", OracleDbType.Int32).Value = Convert.ToInt32(ddlMovieId.SelectedValue);
                        cmd.Parameters.Add(":SHOW_DATE", OracleDbType.Date).Value = Convert.ToDateTime(txtShowDate.Text);
                        cmd.Parameters.Add(":SHOW_TIME", OracleDbType.Varchar2).Value = txtShowTime.Text;
                        cmd.Parameters.Add(":TICKET_PRICE", OracleDbType.Decimal).Value = Convert.ToDecimal(txtTicketPrice.Text);
                        cmd.Parameters.Add(":IS_HOLIDAY", OracleDbType.Int32).Value = chkIsHoliday.Checked ? 1 : 0;
                        cmd.Parameters.Add(":IS_NEW_RELEASE", OracleDbType.Int32).Value = chkIsNewRelease.Checked ? 1 : 0;
                        cmd.Parameters.Add(":SHOW_ID", OracleDbType.Int32).Value = Convert.ToInt32(txtShowId.Text);
                        
                        conn.Open();
                        int rowsAffected = cmd.ExecuteNonQuery();
                        conn.Close();
                        
                        if (rowsAffected > 0)
                        {
                            lblMessage.Text = "Showtime updated successfully!";
                            ClearForm();
                            LoadShowtimes();
                        }
                        else
                        {
                            lblMessage.Text = "Showtime not found!";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error updating showtime: " + ex.Message;
            }
        }

        // Delete showtime
        protected void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtShowId.Text))
                {
                    lblMessage.Text = "Show ID is required for deletion!";
                    return;
                }

                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    string query = "DELETE FROM SHOW WHERE SHOW_ID = :SHOW_ID";
                    
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        cmd.Parameters.Add(":SHOW_ID", OracleDbType.Int32).Value = Convert.ToInt32(txtShowId.Text);
                        
                        conn.Open();
                        int rowsAffected = cmd.ExecuteNonQuery();
                        conn.Close();
                        
                        if (rowsAffected > 0)
                        {
                            lblMessage.Text = "Showtime deleted successfully!";
                            ClearForm();
                            LoadShowtimes();
                        }
                        else
                        {
                            lblMessage.Text = "Showtime not found!";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error deleting showtime: " + ex.Message;
            }
        }

        // Clear form
        protected void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        // Select showtime from GridView
        protected void gvShowtimes_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                int showId = Convert.ToInt32(gvShowtimes.SelectedDataKey.Value);
                
                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    string query = "SELECT SHOW_ID, HALL_ID, MOVIE_ID, SHOW_DATE, SHOW_TIME, TICKET_PRICE, IS_HOLIDAY, IS_NEW_RELEASE " +
                                  "FROM SHOW WHERE SHOW_ID = :SHOW_ID";
                    
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        cmd.Parameters.Add(":SHOW_ID", OracleDbType.Int32).Value = showId;
                        
                        conn.Open();
                        using (OracleDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                txtShowId.Text = reader["SHOW_ID"].ToString();
                                ddlHallId.SelectedValue = reader["HALL_ID"].ToString();
                                ddlMovieId.SelectedValue = reader["MOVIE_ID"].ToString();
                                
                                if (reader["SHOW_DATE"] != DBNull.Value)
                                    txtShowDate.Text = Convert.ToDateTime(reader["SHOW_DATE"]).ToString("yyyy-MM-dd");
                                else
                                    txtShowDate.Text = "";
                                
                                txtShowTime.Text = reader["SHOW_TIME"].ToString();
                                
                                if (reader["TICKET_PRICE"] != DBNull.Value)
                                    txtTicketPrice.Text = reader["TICKET_PRICE"].ToString();
                                else
                                    txtTicketPrice.Text = "";
                                
                                chkIsHoliday.Checked = Convert.ToInt32(reader["IS_HOLIDAY"]) == 1;
                                chkIsNewRelease.Checked = Convert.ToInt32(reader["IS_NEW_RELEASE"]) == 1;
                            }
                        }
                        conn.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error loading showtime details: " + ex.Message;
            }
        }
    }
}
