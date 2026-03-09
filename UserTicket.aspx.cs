using System;
using System.Configuration;
using System.Data;
using Oracle.ManagedDataAccess.Client;

namespace Hello_Webform
{
    public partial class UserTicket : System.Web.UI.Page
    {
        // Connection string from Web.config
        private string connectionString = ConfigurationManager.ConnectionStrings["OracleDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadUsers();
            }
        }

        // Load users into dropdown
        private void LoadUsers()
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    string query = "SELECT USER_NAME, EMAIL FROM USERS ORDER BY USER_NAME";
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        using (OracleDataAdapter da = new OracleDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            da.Fill(dt);
                            
                            ddlUser.DataSource = dt;
                            ddlUser.DataTextField = "USER_NAME";
                            ddlUser.DataValueField = "USER_NAME";
                            ddlUser.DataBind();
                            
                            ddlUser.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select User", ""));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error loading users: " + ex.Message;
            }
        }

        // Load user details
        private void LoadUserDetails(string userName)
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    string query = "SELECT USER_NAME, EMAIL, ADDRESS, PHONE_NUMBER FROM USERS WHERE USER_NAME = :USER_NAME";
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        cmd.Parameters.Add(":USER_NAME", OracleDbType.Varchar2).Value = userName;
                        
                        conn.Open();
                        using (OracleDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                lblUserName.Text = reader["USER_NAME"].ToString();
                                lblEmail.Text = reader["EMAIL"].ToString();
                                lblAddress.Text = reader["ADDRESS"].ToString();
                                lblPhoneNumber.Text = reader["PHONE_NUMBER"].ToString();
                                
                                pnlUserInfo.Visible = true;
                            }
                        }
                        conn.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error loading user details: " + ex.Message;
            }
        }

        // Load ticket history for selected user
        private void LoadTicketHistory(string userName)
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    string query = @"SELECT b.BOOKING_ID, t.TICKET_ID, m.TITLE AS MOVIE_TITLE, 
                                    c.CINEMA_NAME, h.HALL_LABEL, s.SHOW_DATE, s.SHOW_TIME, 
                                    s.TICKET_PRICE, t.ISSUED_TIME, t.TICKET_STATUS
                                    FROM USERS u
                                    JOIN BOOKING b ON u.USER_NAME = b.USER_NAME
                                    JOIN BOOKING_DETAILS bd ON b.BOOKING_ID = bd.BOOKING_ID
                                    JOIN TICKET t ON bd.TICKET_ID = t.TICKET_ID
                                    JOIN SHOW s ON bd.SHOW_ID = s.SHOW_ID
                                    JOIN MOVIE m ON s.MOVIE_ID = m.MOVIE_ID
                                    JOIN HALL h ON s.HALL_ID = h.HALL_ID
                                    JOIN CINEMA c ON h.CINEMA_ID = c.CINEMA_ID
                                    WHERE u.USER_NAME = :USER_NAME 
                                    AND t.ISSUED_TIME >= ADD_MONTHS(SYSDATE, -6)
                                    ORDER BY t.ISSUED_TIME DESC";
                    
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        cmd.Parameters.Add(":USER_NAME", OracleDbType.Varchar2).Value = userName;
                        
                        using (OracleDataAdapter da = new OracleDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            da.Fill(dt);
                            gvTicketHistory.DataSource = dt;
                            gvTicketHistory.DataBind();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error loading ticket history: " + ex.Message;
            }
        }

        // Search button click
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(ddlUser.SelectedValue))
            {
                lblMessage.Text = "Please select a user!";
                return;
            }

            string userName = ddlUser.SelectedValue;
            
            // Clear previous results
            lblMessage.Text = "";
            pnlUserInfo.Visible = false;
            gvTicketHistory.DataSource = null;
            gvTicketHistory.DataBind();
            
            // Load user details and ticket history
            LoadUserDetails(userName);
            LoadTicketHistory(userName);
        }
    }
}
