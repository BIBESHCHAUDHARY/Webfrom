using System;
using System.Configuration;
using System.Data;
using Oracle.ManagedDataAccess.Client;

namespace Hello_Webform
{
    public partial class TheaterCityHall : System.Web.UI.Page
    {
        // Connection string from Web.config
        private string connectionString = ConfigurationManager.ConnectionStrings["OracleDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadCinemas();
                LoadHalls();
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

        // Load all halls into GridView
        private void LoadHalls()
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    string query = "SELECT h.HALL_ID, c.CINEMA_NAME, h.HALL_LABEL, h.TOTAL_CAPACITY, " +
                                  "h.HALL_TYPE, h.HALL_PRICE, h.HALL_STATUS " +
                                  "FROM HALL h " +
                                  "JOIN CINEMA c ON h.CINEMA_ID = c.CINEMA_ID " +
                                  "ORDER BY c.CINEMA_NAME, h.HALL_LABEL";
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        using (OracleDataAdapter da = new OracleDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            da.Fill(dt);
                            gvHalls.DataSource = dt;
                            gvHalls.DataBind();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error loading halls: " + ex.Message;
            }
        }

        // Clear form fields
        private void ClearForm()
        {
            txtHallId.Text = "";
            ddlCinema.SelectedIndex = 0;
            txtHallLabel.Text = "";
            txtTotalCapacity.Text = "";
            ddlHallType.SelectedIndex = 0;
            txtHallPrice.Text = "";
            ddlHallStatus.SelectedIndex = 0;
            lblMessage.Text = "";
        }

        // Get next hall ID
        private int GetNextHallId()
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    string query = "SELECT NVL(MAX(HALL_ID), 0) + 1 FROM HALL";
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

        // Save new hall
        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(ddlCinema.SelectedValue) || string.IsNullOrEmpty(txtHallLabel.Text) ||
                    string.IsNullOrEmpty(txtTotalCapacity.Text) || ddlHallType.SelectedIndex == 0)
                {
                    lblMessage.Text = "Cinema, Hall Label, Capacity, and Hall Type are required!";
                    return;
                }

                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    string query = "INSERT INTO HALL (HALL_ID, CINEMA_ID, HALL_LABEL, TOTAL_CAPACITY, HALL_TYPE, HALL_PRICE, HALL_STATUS) " +
                                  "VALUES (:HALL_ID, :CINEMA_ID, :HALL_LABEL, :TOTAL_CAPACITY, :HALL_TYPE, :HALL_PRICE, :HALL_STATUS)";
                    
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        int hallId = GetNextHallId();
                        cmd.Parameters.Add(":HALL_ID", OracleDbType.Int32).Value = hallId;
                        cmd.Parameters.Add(":CINEMA_ID", OracleDbType.Int32).Value = Convert.ToInt32(ddlCinema.SelectedValue);
                        cmd.Parameters.Add(":HALL_LABEL", OracleDbType.Varchar2).Value = txtHallLabel.Text;
                        cmd.Parameters.Add(":TOTAL_CAPACITY", OracleDbType.Int32).Value = Convert.ToInt32(txtTotalCapacity.Text);
                        cmd.Parameters.Add(":HALL_TYPE", OracleDbType.Varchar2).Value = ddlHallType.SelectedValue;
                        
                        if (!string.IsNullOrEmpty(txtHallPrice.Text))
                            cmd.Parameters.Add(":HALL_PRICE", OracleDbType.Decimal).Value = Convert.ToDecimal(txtHallPrice.Text);
                        else
                            cmd.Parameters.Add(":HALL_PRICE", OracleDbType.Decimal).Value = 0;
                        
                        cmd.Parameters.Add(":HALL_STATUS", OracleDbType.Varchar2).Value = ddlHallStatus.SelectedValue;
                        
                        conn.Open();
                        cmd.ExecuteNonQuery();
                        conn.Close();
                    }
                }
                
                lblMessage.Text = "Hall saved successfully!";
                ClearForm();
                LoadHalls();
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error saving hall: " + ex.Message;
            }
        }

        // Update existing hall
        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtHallId.Text))
                {
                    lblMessage.Text = "Hall ID is required for update!";
                    return;
                }

                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    string query = "UPDATE HALL SET CINEMA_ID = :CINEMA_ID, HALL_LABEL = :HALL_LABEL, " +
                                  "TOTAL_CAPACITY = :TOTAL_CAPACITY, HALL_TYPE = :HALL_TYPE, " +
                                  "HALL_PRICE = :HALL_PRICE, HALL_STATUS = :HALL_STATUS " +
                                  "WHERE HALL_ID = :HALL_ID";
                    
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        cmd.Parameters.Add(":CINEMA_ID", OracleDbType.Int32).Value = Convert.ToInt32(ddlCinema.SelectedValue);
                        cmd.Parameters.Add(":HALL_LABEL", OracleDbType.Varchar2).Value = txtHallLabel.Text;
                        cmd.Parameters.Add(":TOTAL_CAPACITY", OracleDbType.Int32).Value = Convert.ToInt32(txtTotalCapacity.Text);
                        cmd.Parameters.Add(":HALL_TYPE", OracleDbType.Varchar2).Value = ddlHallType.SelectedValue;
                        
                        if (!string.IsNullOrEmpty(txtHallPrice.Text))
                            cmd.Parameters.Add(":HALL_PRICE", OracleDbType.Decimal).Value = Convert.ToDecimal(txtHallPrice.Text);
                        else
                            cmd.Parameters.Add(":HALL_PRICE", OracleDbType.Decimal).Value = 0;
                        
                        cmd.Parameters.Add(":HALL_STATUS", OracleDbType.Varchar2).Value = ddlHallStatus.SelectedValue;
                        cmd.Parameters.Add(":HALL_ID", OracleDbType.Int32).Value = Convert.ToInt32(txtHallId.Text);
                        
                        conn.Open();
                        int rowsAffected = cmd.ExecuteNonQuery();
                        conn.Close();
                        
                        if (rowsAffected > 0)
                        {
                            lblMessage.Text = "Hall updated successfully!";
                            ClearForm();
                            LoadHalls();
                        }
                        else
                        {
                            lblMessage.Text = "Hall not found!";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error updating hall: " + ex.Message;
            }
        }

        // Delete hall
        protected void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtHallId.Text))
                {
                    lblMessage.Text = "Hall ID is required for deletion!";
                    return;
                }

                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    string query = "DELETE FROM HALL WHERE HALL_ID = :HALL_ID";
                    
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        cmd.Parameters.Add(":HALL_ID", OracleDbType.Int32).Value = Convert.ToInt32(txtHallId.Text);
                        
                        conn.Open();
                        int rowsAffected = cmd.ExecuteNonQuery();
                        conn.Close();
                        
                        if (rowsAffected > 0)
                        {
                            lblMessage.Text = "Hall deleted successfully!";
                            ClearForm();
                            LoadHalls();
                        }
                        else
                        {
                            lblMessage.Text = "Hall not found!";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error deleting hall: " + ex.Message;
            }
        }

        // Clear form
        protected void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        // Select hall from GridView
        protected void gvHalls_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                int hallId = Convert.ToInt32(gvHalls.SelectedDataKey.Value);
                
                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    string query = "SELECT HALL_ID, CINEMA_ID, HALL_LABEL, TOTAL_CAPACITY, HALL_TYPE, HALL_PRICE, HALL_STATUS " +
                                  "FROM HALL WHERE HALL_ID = :HALL_ID";
                    
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        cmd.Parameters.Add(":HALL_ID", OracleDbType.Int32).Value = hallId;
                        
                        conn.Open();
                        using (OracleDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                txtHallId.Text = reader["HALL_ID"].ToString();
                                ddlCinema.SelectedValue = reader["CINEMA_ID"].ToString();
                                txtHallLabel.Text = reader["HALL_LABEL"].ToString();
                                txtTotalCapacity.Text = reader["TOTAL_CAPACITY"].ToString();
                                ddlHallType.SelectedValue = reader["HALL_TYPE"].ToString();
                                
                                if (reader["HALL_PRICE"] != DBNull.Value)
                                    txtHallPrice.Text = reader["HALL_PRICE"].ToString();
                                else
                                    txtHallPrice.Text = "";
                                
                                ddlHallStatus.SelectedValue = reader["HALL_STATUS"].ToString();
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
    }
}
