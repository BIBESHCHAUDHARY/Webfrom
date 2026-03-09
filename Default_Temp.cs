using System;
using System.Configuration;
using System.Data;

namespace Hello_Webform
{
    public partial class _Default : System.Web.UI.Page
    {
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
                // For now, set placeholder values
                lblCinemaCount.Text = "5";
                lblHallCount.Text = "12";
                lblMovieCount.Text = "8";
                lblUserCount.Text = "150";
                lblBookingCount.Text = "45";
                lblPaymentCount.Text = "42";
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
    }
}
