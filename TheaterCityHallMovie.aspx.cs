using System;
using System.Configuration;
using System.Data;
using Oracle.ManagedDataAccess.Client;

namespace Hello_Webform
{
    public partial class TheaterCityHallMovie : System.Web.UI.Page
    {
        // Connection string from Web.config
        private string connectionString = ConfigurationManager.ConnectionStrings["OracleDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadCinemas();
            }
        }

        // Load cinemas into dropdown
        private void LoadCinemas()
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    string query = "SELECT CINEMA_ID, CINEMA_NAME FROM CINEMA ORDER BY CINEMA_NAME";
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        using (OracleDataAdapter da = new OracleDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            da.Fill(dt);
                            
                            ddlCinema.DataSource = dt;
                            ddlCinema.DataTextField = "CINEMA_NAME";
                            ddlCinema.DataValueField = "CINEMA_ID";
                            ddlCinema.DataBind();
                            
                            ddlCinema.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select Cinema", ""));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error loading cinemas: " + ex.Message;
            }
        }

        // Load halls based on selected cinema
        private void LoadHalls(int cinemaId)
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    string query = "SELECT HALL_ID, HALL_LABEL FROM HALL WHERE CINEMA_ID = :CINEMA_ID ORDER BY HALL_LABEL";
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        cmd.Parameters.Add(":CINEMA_ID", OracleDbType.Int32).Value = cinemaId;
                        
                        using (OracleDataAdapter da = new OracleDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            da.Fill(dt);
                            
                            ddlHall.DataSource = dt;
                            ddlHall.DataTextField = "HALL_LABEL";
                            ddlHall.DataValueField = "HALL_ID";
                            ddlHall.DataBind();
                            
                            ddlHall.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select Hall", ""));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error loading halls: " + ex.Message;
            }
        }

        // Load hall details
        private void LoadHallDetails(int hallId)
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    string query = @"SELECT h.HALL_ID, h.HALL_LABEL, h.TOTAL_CAPACITY, h.HALL_TYPE, 
                                    h.HALL_PRICE, h.HALL_STATUS, c.CINEMA_NAME
                                    FROM HALL h
                                    JOIN CINEMA c ON h.CINEMA_ID = c.CINEMA_ID
                                    WHERE h.HALL_ID = :HALL_ID";
                    
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        cmd.Parameters.Add(":HALL_ID", OracleDbType.Int32).Value = hallId;
                        
                        conn.Open();
                        using (OracleDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                lblCinemaName.Text = reader["CINEMA_NAME"].ToString();
                                lblHallLabel.Text = reader["HALL_LABEL"].ToString();
                                lblTotalCapacity.Text = reader["TOTAL_CAPACITY"].ToString();
                                lblHallType.Text = reader["HALL_TYPE"].ToString();
                                
                                if (reader["HALL_PRICE"] != DBNull.Value)
                                    lblHallPrice.Text = Convert.ToDecimal(reader["HALL_PRICE"]).ToString("C");
                                else
                                    lblHallPrice.Text = "N/A";
                                
                                lblHallStatus.Text = reader["HALL_STATUS"].ToString();
                                
                                pnlHallInfo.Visible = true;
                            }
                        }
                        conn.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error loading hall details: " + ex.Message;
            }
        }

        // Load movie schedule for selected hall
        private void LoadMovieSchedule(int hallId)
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    string query = @"SELECT m.TITLE AS MOVIE_TITLE, m.GENRE, m.LANGUAGE, m.DURATION, 
                                    m.RATING, s.SHOW_DATE, s.SHOW_TIME, s.TICKET_PRICE,
                                    CASE WHEN s.IS_HOLIDAY = 1 THEN 'Yes' ELSE 'No' END AS IS_HOLIDAY,
                                    CASE WHEN s.IS_NEW_RELEASE = 1 THEN 'Yes' ELSE 'No' END AS IS_NEW_RELEASE
                                    FROM SHOW s
                                    JOIN MOVIE m ON s.MOVIE_ID = m.MOVIE_ID
                                    WHERE s.HALL_ID = :HALL_ID
                                    AND s.SHOW_DATE >= SYSDATE
                                    ORDER BY s.SHOW_DATE, s.SHOW_TIME";
                    
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        cmd.Parameters.Add(":HALL_ID", OracleDbType.Int32).Value = hallId;
                        
                        using (OracleDataAdapter da = new OracleDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            da.Fill(dt);
                            gvMovieSchedule.DataSource = dt;
                            gvMovieSchedule.DataBind();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error loading movie schedule: " + ex.Message;
            }
        }

        // Cinema dropdown selection changed
        protected void ddlCinema_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(ddlCinema.SelectedValue))
            {
                ddlHall.Items.Clear();
                ddlHall.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select Hall", ""));
                pnlHallInfo.Visible = false;
                gvMovieSchedule.DataSource = null;
                gvMovieSchedule.DataBind();
                return;
            }

            int cinemaId = Convert.ToInt32(ddlCinema.SelectedValue);
            LoadHalls(cinemaId);
        }

        // Search button click
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(ddlCinema.SelectedValue) || string.IsNullOrEmpty(ddlHall.SelectedValue))
            {
                lblMessage.Text = "Please select both cinema and hall!";
                return;
            }

            int hallId = Convert.ToInt32(ddlHall.SelectedValue);
            
            // Clear previous results
            lblMessage.Text = "";
            pnlHallInfo.Visible = false;
            gvMovieSchedule.DataSource = null;
            gvMovieSchedule.DataBind();
            
            // Load hall details and movie schedule
            LoadHallDetails(hallId);
            LoadMovieSchedule(hallId);
        }
    }
}
