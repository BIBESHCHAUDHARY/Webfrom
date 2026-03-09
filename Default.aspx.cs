using System;
using System.Configuration;
using System.Data;
using Oracle.ManagedDataAccess.Client;

namespace Hello_Webform
{
    public partial class _Default : System.Web.UI.Page
    {
        // Connection string from Web.config
        private string connectionString = ConfigurationManager.ConnectionStrings["OracleDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadDashboardStats();
            }
        }

        // Load dashboard statistics
        private void LoadDashboardStats()
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    conn.Open();
                    
                    // Get Cinema Count
                    lblCinemaCount.Text = GetTableCount(conn, "CINEMA");
                    
                    // Get Hall Count
                    lblHallCount.Text = GetTableCount(conn, "HALL");
                    
                    // Get Movie Count
                    lblMovieCount.Text = GetTableCount(conn, "MOVIE");
                    
                    // Get User Count
                    lblUserCount.Text = GetTableCount(conn, "USERS");
                    
                    // Get Booking Count
                    lblBookingCount.Text = GetTableCount(conn, "BOOKING");
                    
                    // Get Payment Count
                    lblPaymentCount.Text = GetTableCount(conn, "PAYMENT");
                    
                    conn.Close();
                }
            }
            catch (Exception ex)
            {
                // If there's an error loading stats, show 0 for all counts
                lblCinemaCount.Text = "0";
                lblHallCount.Text = "0";
                lblMovieCount.Text = "0";
                lblUserCount.Text = "0";
                lblBookingCount.Text = "0";
                lblPaymentCount.Text = "0";
            }
        }

        // Get count from a specific table
        private string GetTableCount(OracleConnection conn, string tableName)
        {
            try
            {
                string query = string.Format("SELECT COUNT(*) FROM {0}", tableName);
                using (OracleCommand cmd = new OracleCommand(query, conn))
                {
                    object result = cmd.ExecuteScalar();
                    return result != null ? result.ToString() : "0";
                }
            }
            catch (Exception)
            {
                // If table doesn't exist or there's an error, return 0
                return "0";
            }
        }
    }
}
