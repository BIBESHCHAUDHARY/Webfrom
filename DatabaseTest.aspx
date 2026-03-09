<%@ Page Language="C#" %>

<script runat="server">
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            TestDatabaseConnection();
        }
    }

    private void TestDatabaseConnection()
    {
        try
        {
            string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["OracleDB"].ConnectionString;
            
            // Use Oracle.ManagedDataAccess.Client instead of deprecated System.Data.OracleClient
            using (Oracle.ManagedDataAccess.Client.OracleConnection conn = new Oracle.ManagedDataAccess.Client.OracleConnection(connectionString))
            {
                conn.Open();
                lblStatus.Text = "✅ Oracle connection successful!";
                lblStatus.ForeColor = System.Drawing.Color.Green;
                conn.Close();
            }
        }
        catch (Oracle.ManagedDataAccess.Client.OracleException ex)
        {
            lblStatus.Text = "❌ Oracle Error: " + ex.Message;
            lblStatus.ForeColor = System.Drawing.Color.Red;
        }
        catch (Exception ex)
        {
            lblStatus.Text = "❌ General Error: " + ex.Message;
            lblStatus.ForeColor = System.Drawing.Color.Red;
        }
    }
</script>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="UTF-8" />
    <title>Database Connection Test</title>
    <style>
        body { font-family: Arial, sans-serif; margin: 20px; }
        .container { max-width: 600px; margin: 0 auto; }
        .test-section { background: #f8f9fa; padding: 30px; border-radius: 10px; border: 1px solid #ddd; }
        .connection-info { background: #e9ecef; padding: 15px; margin-bottom: 20px; border-radius: 5px; }
        .connection-info h3 { margin-top: 0; color: #333; }
        .connection-info p { margin: 5px 0; font-family: monospace; background: #f8f9fa; padding: 10px; border-radius: 3px; }
        .test-button { background: #007bff; color: white; padding: 10px 20px; border: none; border-radius: 5px; cursor: pointer; font-size: 16px; }
        .test-button:hover { background: #0056b3; }
        .status { font-size: 18px; font-weight: bold; margin: 20px 0; padding: 20px; border-radius: 5px; }
        .navigation { margin: 20px 0; }
        .navigation a { margin-right: 15px; text-decoration: none; color: #0066cc; padding: 8px 12px; background: #e9ecef; border-radius: 4px; }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="container">
            <div class="test-section">
                <h2>🔍 Oracle Database Connection Test</h2>
                
                <div class="connection-info">
                    <h3>Connection String:</h3>
                    <p><%= System.Configuration.ConfigurationManager.ConnectionStrings["OracleDB"].ConnectionString %></p>
                    
                    <h3>Test Results:</h3>
                    <asp:Label ID="lblStatus" runat="server" CssClass="status"></asp:Label>
                </div>
                
                <asp:Button ID="btnTest" runat="server" Text="Test Connection" OnClick="btnTest_Click" CssClass="test-button" />
            </div>
            
            <div class="navigation">
                <a href="Default_Final.aspx">← Back to Dashboard</a>
            </div>
        </div>
    </form>
</body>
</html>
