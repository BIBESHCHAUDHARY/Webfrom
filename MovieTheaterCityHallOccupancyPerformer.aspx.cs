using System;
using System.Configuration;
using System.Data;
using Oracle.ManagedDataAccess.Client;

namespace Hello_Webform
{
    public partial class MovieTheaterCityHallOccupancyPerformer : System.Web.UI.Page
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
                            
                            ddlMovie.DataSource = dt;
                            ddlMovie.DataTextField = "TITLE";
                            ddlMovie.DataValueField = "MOVIE_ID";
                            ddlMovie.DataBind();
                            
                            ddlMovie.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select Movie", ""));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error loading movies: " + ex.Message;
            }
        }

        // Load movie details
        private void LoadMovieDetails(int movieId)
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    string query = "SELECT MOVIE_ID, TITLE, GENRE, LANGUAGE, DURATION, RATING FROM MOVIE WHERE MOVIE_ID = :MOVIE_ID";
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        cmd.Parameters.Add(":MOVIE_ID", OracleDbType.Int32).Value = movieId;
                        
                        conn.Open();
                        using (OracleDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                lblMovieTitle.Text = reader["TITLE"].ToString();
                                lblGenre.Text = reader["GENRE"].ToString();
                                lblLanguage.Text = reader["LANGUAGE"].ToString();
                                lblDuration.Text = reader["DURATION"].ToString() + " minutes";
                                
                                if (reader["RATING"] != DBNull.Value)
                                    lblRating.Text = reader["RATING"].ToString();
                                else
                                    lblRating.Text = "N/A";
                                
                                pnlMovieInfo.Visible = true;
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

        // Load occupancy report for selected movie
        private void LoadOccupancyReport(int movieId)
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    string query = @"SELECT 
                                        c.CINEMA_NAME, 
                                        h.HALL_LABEL, 
                                        h.TOTAL_CAPACITY, 
                                        COUNT(bd.TICKET_ID) AS PAID_SEATS,
                                        ROUND((COUNT(bd.TICKET_ID) * 100.0 / h.TOTAL_CAPACITY), 2) AS OCCUPANCY_PERCENTAGE
                                    FROM 
                                        MOVIE m
                                        JOIN SHOW s ON m.MOVIE_ID = s.MOVIE_ID
                                        JOIN HALL h ON s.HALL_ID = h.HALL_ID
                                        JOIN CINEMA c ON h.CINEMA_ID = c.CINEMA_ID
                                        LEFT JOIN BOOKING_DETAILS bd ON s.SHOW_ID = bd.SHOW_ID
                                        LEFT JOIN BOOKING b ON bd.BOOKING_ID = b.BOOKING_ID
                                        LEFT JOIN PAYMENT p ON b.BOOKING_ID = p.BOOKING_ID
                                    WHERE 
                                        m.MOVIE_ID = :MOVIE_ID
                                        AND (p.PAYMENT_STATUS = 'Completed' OR p.PAYMENT_STATUS IS NULL)
                                        AND bd.TICKET_ID IS NOT NULL
                                    GROUP BY 
                                        c.CINEMA_NAME, 
                                        h.HALL_LABEL, 
                                        h.TOTAL_CAPACITY
                                    HAVING 
                                        COUNT(bd.TICKET_ID) > 0
                                    ORDER BY 
                                        OCCUPANCY_PERCENTAGE DESC
                                    FETCH FIRST 3 ROWS ONLY";
                    
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        cmd.Parameters.Add(":MOVIE_ID", OracleDbType.Int32).Value = movieId;
                        
                        using (OracleDataAdapter da = new OracleDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            da.Fill(dt);
                            gvOccupancyReport.DataSource = dt;
                            gvOccupancyReport.DataBind();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error loading occupancy report: " + ex.Message;
            }
        }

        // Alternative query if the above doesn't work (using different approach)
        private void LoadOccupancyReportAlternative(int movieId)
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    string query = @"SELECT 
                                        c.CINEMA_NAME, 
                                        h.HALL_LABEL, 
                                        h.TOTAL_CAPACITY, 
                                        NVL(paid_count.PAID_SEATS, 0) AS PAID_SEATS,
                                        ROUND((NVL(paid_count.PAID_SEATS, 0) * 100.0 / h.TOTAL_CAPACITY), 2) AS OCCUPANCY_PERCENTAGE
                                    FROM 
                                        HALL h
                                        JOIN CINEMA c ON h.CINEMA_ID = c.CINEMA_ID
                                        LEFT JOIN (
                                            SELECT 
                                                s.HALL_ID,
                                                COUNT(bd.TICKET_ID) AS PAID_SEATS
                                            FROM 
                                                SHOW s
                                                JOIN BOOKING_DETAILS bd ON s.SHOW_ID = bd.SHOW_ID
                                                JOIN BOOKING b ON bd.BOOKING_ID = b.BOOKING_ID
                                                LEFT JOIN PAYMENT p ON b.BOOKING_ID = p.BOOKING_ID
                                            WHERE 
                                                s.MOVIE_ID = :MOVIE_ID
                                                AND (p.PAYMENT_STATUS = 'Completed' OR p.PAYMENT_STATUS IS NULL)
                                            GROUP BY 
                                                s.HALL_ID
                                        ) paid_count ON h.HALL_ID = paid_count.HALL_ID
                                    WHERE 
                                        h.HALL_ID IN (
                                            SELECT DISTINCT s.HALL_ID 
                                            FROM SHOW s 
                                            WHERE s.MOVIE_ID = :MOVIE_ID
                                        )
                                    ORDER BY 
                                        OCCUPANCY_PERCENTAGE DESC
                                    FETCH FIRST 3 ROWS ONLY";
                    
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        cmd.Parameters.Add(":MOVIE_ID", OracleDbType.Int32).Value = movieId;
                        
                        using (OracleDataAdapter da = new OracleDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            da.Fill(dt);
                            gvOccupancyReport.DataSource = dt;
                            gvOccupancyReport.DataBind();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error loading occupancy report: " + ex.Message;
            }
        }

        // Search button click
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(ddlMovie.SelectedValue))
            {
                lblMessage.Text = "Please select a movie!";
                return;
            }

            int movieId = Convert.ToInt32(ddlMovie.SelectedValue);
            
            // Clear previous results
            lblMessage.Text = "";
            pnlMovieInfo.Visible = false;
            pnlReportInfo.Visible = false;
            gvOccupancyReport.DataSource = null;
            gvOccupancyReport.DataBind();
            
            // Load movie details and occupancy report
            LoadMovieDetails(movieId);
            
            try
            {
                LoadOccupancyReport(movieId);
            }
            catch
            {
                // Try alternative query if the first one fails
                LoadOccupancyReportAlternative(movieId);
            }
            
            pnlReportInfo.Visible = true;
        }
    }
}
