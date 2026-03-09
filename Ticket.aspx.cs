using System;
using System.Configuration;
using System.Data;
using Oracle.ManagedDataAccess.Client;

namespace Hello_Webform
{
    public partial class Ticket : System.Web.UI.Page
    {
        // Connection string from Web.config
        private string connectionString = ConfigurationManager.ConnectionStrings["OracleDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadBookings();
                LoadTickets();
            }
        }

        // Load bookings into dropdown
        private void LoadBookings()
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    string query = "SELECT BOOKING_ID, USER_NAME FROM BOOKING ORDER BY BOOKING_ID";
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        using (OracleDataAdapter da = new OracleDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            da.Fill(dt);
                            
                            ddlBookingId.DataSource = dt;
                            ddlBookingId.DataTextField = "BOOKING_ID";
                            ddlBookingId.DataValueField = "BOOKING_ID";
                            ddlBookingId.DataBind();
                            
                            ddlBookingId.Items.Insert(0, new System.Web.UI.WebControls.ListItem("Select Booking", ""));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error loading bookings: " + ex.Message;
            }
        }

        // Load all tickets into GridView
        private void LoadTickets()
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    string query = "SELECT TICKET_ID, BOOKING_ID, ISSUED_TIME, TICKET_STATUS FROM TICKET ORDER BY TICKET_ID";
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        using (OracleDataAdapter da = new OracleDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            da.Fill(dt);
                            gvTickets.DataSource = dt;
                            gvTickets.DataBind();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error loading tickets: " + ex.Message;
            }
        }

        // Clear form fields
        private void ClearForm()
        {
            txtTicketId.Text = "";
            ddlBookingId.SelectedIndex = 0;
            txtIssuedTime.Text = "";
            ddlTicketStatus.SelectedIndex = 0;
            lblMessage.Text = "";
        }

        // Get next ticket ID
        private int GetNextTicketId()
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    string query = "SELECT NVL(MAX(TICKET_ID), 0) + 1 FROM TICKET";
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

        // Save new ticket
        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(ddlBookingId.SelectedValue) || 
                    string.IsNullOrEmpty(txtIssuedTime.Text) || ddlTicketStatus.SelectedIndex == 0)
                {
                    lblMessage.Text = "Booking ID, Issued Time, and Ticket Status are required!";
                    return;
                }

                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    string query = "INSERT INTO TICKET (TICKET_ID, BOOKING_ID, ISSUED_TIME, TICKET_STATUS) " +
                                  "VALUES (:TICKET_ID, :BOOKING_ID, :ISSUED_TIME, :TICKET_STATUS)";
                    
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        int ticketId = GetNextTicketId();
                        cmd.Parameters.Add(":TICKET_ID", OracleDbType.Int32).Value = ticketId;
                        cmd.Parameters.Add(":BOOKING_ID", OracleDbType.Int32).Value = Convert.ToInt32(ddlBookingId.SelectedValue);
                        cmd.Parameters.Add(":ISSUED_TIME", OracleDbType.Date).Value = Convert.ToDateTime(txtIssuedTime.Text);
                        cmd.Parameters.Add(":TICKET_STATUS", OracleDbType.Varchar2).Value = ddlTicketStatus.SelectedValue;
                        
                        conn.Open();
                        cmd.ExecuteNonQuery();
                        conn.Close();
                    }
                }
                
                lblMessage.Text = "Ticket saved successfully!";
                ClearForm();
                LoadTickets();
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error saving ticket: " + ex.Message;
            }
        }

        // Update existing ticket
        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtTicketId.Text))
                {
                    lblMessage.Text = "Ticket ID is required for update!";
                    return;
                }

                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    string query = "UPDATE TICKET SET BOOKING_ID = :BOOKING_ID, ISSUED_TIME = :ISSUED_TIME, " +
                                  "TICKET_STATUS = :TICKET_STATUS WHERE TICKET_ID = :TICKET_ID";
                    
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        cmd.Parameters.Add(":BOOKING_ID", OracleDbType.Int32).Value = Convert.ToInt32(ddlBookingId.SelectedValue);
                        cmd.Parameters.Add(":ISSUED_TIME", OracleDbType.Date).Value = Convert.ToDateTime(txtIssuedTime.Text);
                        cmd.Parameters.Add(":TICKET_STATUS", OracleDbType.Varchar2).Value = ddlTicketStatus.SelectedValue;
                        cmd.Parameters.Add(":TICKET_ID", OracleDbType.Int32).Value = Convert.ToInt32(txtTicketId.Text);
                        
                        conn.Open();
                        int rowsAffected = cmd.ExecuteNonQuery();
                        conn.Close();
                        
                        if (rowsAffected > 0)
                        {
                            lblMessage.Text = "Ticket updated successfully!";
                            ClearForm();
                            LoadTickets();
                        }
                        else
                        {
                            lblMessage.Text = "Ticket not found!";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error updating ticket: " + ex.Message;
            }
        }

        // Delete ticket
        protected void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtTicketId.Text))
                {
                    lblMessage.Text = "Ticket ID is required for deletion!";
                    return;
                }

                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    string query = "DELETE FROM TICKET WHERE TICKET_ID = :TICKET_ID";
                    
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        cmd.Parameters.Add(":TICKET_ID", OracleDbType.Int32).Value = Convert.ToInt32(txtTicketId.Text);
                        
                        conn.Open();
                        int rowsAffected = cmd.ExecuteNonQuery();
                        conn.Close();
                        
                        if (rowsAffected > 0)
                        {
                            lblMessage.Text = "Ticket deleted successfully!";
                            ClearForm();
                            LoadTickets();
                        }
                        else
                        {
                            lblMessage.Text = "Ticket not found!";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error deleting ticket: " + ex.Message;
            }
        }

        // Clear form
        protected void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        // Select ticket from GridView
        protected void gvTickets_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                int ticketId = Convert.ToInt32(gvTickets.SelectedDataKey.Value);
                
                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    string query = "SELECT TICKET_ID, BOOKING_ID, ISSUED_TIME, TICKET_STATUS FROM TICKET WHERE TICKET_ID = :TICKET_ID";
                    
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        cmd.Parameters.Add(":TICKET_ID", OracleDbType.Int32).Value = ticketId;
                        
                        conn.Open();
                        using (OracleDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                txtTicketId.Text = reader["TICKET_ID"].ToString();
                                ddlBookingId.SelectedValue = reader["BOOKING_ID"].ToString();
                                
                                if (reader["ISSUED_TIME"] != DBNull.Value)
                                    txtIssuedTime.Text = Convert.ToDateTime(reader["ISSUED_TIME"]).ToString("yyyy-MM-ddTHH:mm");
                                else
                                    txtIssuedTime.Text = "";
                                
                                ddlTicketStatus.SelectedValue = reader["TICKET_STATUS"].ToString();
                            }
                        }
                        conn.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error loading ticket details: " + ex.Message;
            }
        }
    }
}
