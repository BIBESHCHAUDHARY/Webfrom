using System;
using System.Configuration;
using System.Data;
using Oracle.ManagedDataAccess.Client;

namespace Hello_Webform
{
    public partial class Users : System.Web.UI.Page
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

        // Load all users into GridView
        private void LoadUsers()
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    string query = "SELECT USER_NAME, EMAIL, ADDRESS, PHONE_NUMBER FROM USERS ORDER BY USER_NAME";
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        using (OracleDataAdapter da = new OracleDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            da.Fill(dt);
                            gvUsers.DataSource = dt;
                            gvUsers.DataBind();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error loading users: " + ex.Message;
            }
        }

        // Clear form fields
        private void ClearForm()
        {
            txtUserName.Text = "";
            txtEmail.Text = "";
            txtPassword.Text = "";
            txtAddress.Text = "";
            txtPhoneNumber.Text = "";
            lblMessage.Text = "";
        }

        // Save new user
        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtUserName.Text) || string.IsNullOrEmpty(txtEmail.Text) || 
                    string.IsNullOrEmpty(txtPassword.Text))
                {
                    lblMessage.Text = "User Name, Email, and Password are required!";
                    return;
                }

                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    string query = "INSERT INTO USERS (USER_NAME, EMAIL, PASSWORD, ADDRESS, PHONE_NUMBER) " +
                                  "VALUES (:USER_NAME, :EMAIL, :PASSWORD, :ADDRESS, :PHONE_NUMBER)";
                    
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        cmd.Parameters.Add(":USER_NAME", OracleDbType.Varchar2).Value = txtUserName.Text;
                        cmd.Parameters.Add(":EMAIL", OracleDbType.Varchar2).Value = txtEmail.Text;
                        cmd.Parameters.Add(":PASSWORD", OracleDbType.Varchar2).Value = txtPassword.Text;
                        cmd.Parameters.Add(":ADDRESS", OracleDbType.Varchar2).Value = txtAddress.Text;
                        cmd.Parameters.Add(":PHONE_NUMBER", OracleDbType.Varchar2).Value = txtPhoneNumber.Text;
                        
                        conn.Open();
                        cmd.ExecuteNonQuery();
                        conn.Close();
                    }
                }
                
                lblMessage.Text = "User saved successfully!";
                ClearForm();
                LoadUsers();
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error saving user: " + ex.Message;
            }
        }

        // Update existing user
        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtUserName.Text))
                {
                    lblMessage.Text = "User Name is required for update!";
                    return;
                }

                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    string query = "UPDATE USERS SET EMAIL = :EMAIL, PASSWORD = :PASSWORD, " +
                                  "ADDRESS = :ADDRESS, PHONE_NUMBER = :PHONE_NUMBER WHERE USER_NAME = :USER_NAME";
                    
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        cmd.Parameters.Add(":EMAIL", OracleDbType.Varchar2).Value = txtEmail.Text;
                        cmd.Parameters.Add(":PASSWORD", OracleDbType.Varchar2).Value = txtPassword.Text;
                        cmd.Parameters.Add(":ADDRESS", OracleDbType.Varchar2).Value = txtAddress.Text;
                        cmd.Parameters.Add(":PHONE_NUMBER", OracleDbType.Varchar2).Value = txtPhoneNumber.Text;
                        cmd.Parameters.Add(":USER_NAME", OracleDbType.Varchar2).Value = txtUserName.Text;
                        
                        conn.Open();
                        int rowsAffected = cmd.ExecuteNonQuery();
                        conn.Close();
                        
                        if (rowsAffected > 0)
                        {
                            lblMessage.Text = "User updated successfully!";
                            ClearForm();
                            LoadUsers();
                        }
                        else
                        {
                            lblMessage.Text = "User not found!";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error updating user: " + ex.Message;
            }
        }

        // Delete user
        protected void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtUserName.Text))
                {
                    lblMessage.Text = "User Name is required for deletion!";
                    return;
                }

                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    string query = "DELETE FROM USERS WHERE USER_NAME = :USER_NAME";
                    
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        cmd.Parameters.Add(":USER_NAME", OracleDbType.Varchar2).Value = txtUserName.Text;
                        
                        conn.Open();
                        int rowsAffected = cmd.ExecuteNonQuery();
                        conn.Close();
                        
                        if (rowsAffected > 0)
                        {
                            lblMessage.Text = "User deleted successfully!";
                            ClearForm();
                            LoadUsers();
                        }
                        else
                        {
                            lblMessage.Text = "User not found!";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error deleting user: " + ex.Message;
            }
        }

        // Clear form
        protected void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        // Select user from GridView
        protected void gvUsers_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                string userName = gvUsers.SelectedDataKey.Value.ToString();
                
                using (OracleConnection conn = new OracleConnection(connectionString))
                {
                    string query = "SELECT USER_NAME, EMAIL, PASSWORD, ADDRESS, PHONE_NUMBER FROM USERS WHERE USER_NAME = :USER_NAME";
                    
                    using (OracleCommand cmd = new OracleCommand(query, conn))
                    {
                        cmd.Parameters.Add(":USER_NAME", OracleDbType.Varchar2).Value = userName;
                        
                        conn.Open();
                        using (OracleDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                txtUserName.Text = reader["USER_NAME"].ToString();
                                txtEmail.Text = reader["EMAIL"].ToString();
                                txtPassword.Text = reader["PASSWORD"].ToString();
                                txtAddress.Text = reader["ADDRESS"].ToString();
                                txtPhoneNumber.Text = reader["PHONE_NUMBER"].ToString();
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
    }
}
