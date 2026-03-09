<%@ Page Language="C#" %>

<script runat="server">
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            LoadUsers();
        }
    }

    private void LoadUsers()
    {
        // For now, show sample data - will connect to Oracle when database is available
        // This is a placeholder implementation
    }
    
    protected void btnSave_Click(object sender, EventArgs e)
    {
        // Placeholder for save functionality
        Response.Write("Save functionality will be implemented with Oracle database connection");
    }
    
    protected void btnUpdate_Click(object sender, EventArgs e)
    {
        // Placeholder for update functionality
        Response.Write("Update functionality will be implemented with Oracle database connection");
    }
    
    protected void btnDelete_Click(object sender, EventArgs e)
    {
        // Placeholder for delete functionality
        Response.Write("Delete functionality will be implemented with Oracle database connection");
    }
    
    protected void btnClear_Click(object sender, EventArgs e)
    {
        txtUserName.Text = "";
        txtEmail.Text = "";
        txtPassword.Text = "";
        txtAddress.Text = "";
        txtPhoneNumber.Text = "";
    }
</script>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="UTF-8" />
    <title>User Management</title>
    <style>
        body { font-family: Arial, sans-serif; margin: 20px; }
        .container { max-width: 800px; margin: 0 auto; }
        .form-group { margin-bottom: 15px; }
        .form-group label { display: inline-block; width: 120px; font-weight: bold; }
        .form-group input { width: 250px; padding: 5px; border: 1px solid #ddd; border-radius: 4px; }
        .button-group { margin: 20px 0; }
        .button-group button { margin-right: 10px; padding: 8px 15px; background: #007bff; color: white; border: none; border-radius: 4px; cursor: pointer; }
        .button-group button:hover { background: #0056b3; }
        .grid-view { margin-top: 20px; }
        .header { background-color: #f0f0f0; padding: 10px; text-align: center; margin-bottom: 20px; }
        .navigation { margin-bottom: 20px; }
        .navigation a { margin-right: 15px; text-decoration: none; color: #0066cc; padding: 8px 12px; background: #e9ecef; border-radius: 4px; }
        .navigation a:hover { text-decoration: underline; background-color: #dee2e6; }
        table { border-collapse: collapse; width: 100%; }
        th, td { border: 1px solid #ddd; padding: 8px; text-align: left; }
        th { background-color: #f2f2f2; font-weight: bold; }
        tr:nth-child(even) { background-color: #f9f9f9; }
        tr:hover { background-color: #f5f5f5; }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="container">
            <div class="header">
                <h1>User Management System</h1>
            </div>
            
            <div class="navigation">
                <a href="Default_Final.aspx">Home</a>
                <a href="Users_Working.aspx">Users</a>
                <a href="Movie_Working.aspx">Movies</a>
                <a href="TheaterCityHall_Working.aspx">Theater Halls</a>
                <a href="Ticket_Working.aspx">Tickets</a>
                <a href="Showtimes_Working.aspx">Showtimes</a>
                <a href="UserTicket_Working.aspx">User Tickets</a>
                <a href="TheaterCityHallMovie_Working.aspx">Theater Movies</a>
                <a href="MovieTheaterCityHallOccupancyPerformer_Working.aspx">Occupancy Report</a>
            </div>

            <h2>User Details</h2>
            
            <div class="form-group">
                <label for="txtUserName">User Name:</label>
                <asp:TextBox ID="txtUserName" runat="server"></asp:TextBox>
            </div>
            
            <div class="form-group">
                <label for="txtEmail">Email:</label>
                <asp:TextBox ID="txtEmail" runat="server"></asp:TextBox>
            </div>
            
            <div class="form-group">
                <label for="txtPassword">Password:</label>
                <asp:TextBox ID="txtPassword" runat="server" TextMode="Password"></asp:TextBox>
            </div>
            
            <div class="form-group">
                <label for="txtAddress">Address:</label>
                <asp:TextBox ID="txtAddress" runat="server"></asp:TextBox>
            </div>
            
            <div class="form-group">
                <label for="txtPhoneNumber">Phone Number:</label>
                <asp:TextBox ID="txtPhoneNumber" runat="server"></asp:TextBox>
            </div>
            
            <div class="button-group">
                <asp:Button ID="btnSave" runat="server" Text="Save" OnClick="btnSave_Click" />
                <asp:Button ID="btnUpdate" runat="server" Text="Update" OnClick="btnUpdate_Click" />
                <asp:Button ID="btnDelete" runat="server" Text="Delete" OnClick="btnDelete_Click" />
                <asp:Button ID="btnClear" runat="server" Text="Clear" OnClick="btnClear_Click" />
            </div>
            
            <div class="grid-view">
                <h3>All Users</h3>
                <asp:GridView ID="gvUsers" runat="server" AutoGenerateColumns="False" GridLines="None">
                    <Columns>
                        <asp:BoundField DataField="USER_NAME" HeaderText="User Name" />
                        <asp:BoundField DataField="EMAIL" HeaderText="Email" />
                        <asp:BoundField DataField="ADDRESS" HeaderText="Address" />
                        <asp:BoundField DataField="PHONE_NUMBER" HeaderText="Phone Number" />
                    </Columns>
                </asp:GridView>
            </div>
        </div>
    </form>
</body>
</html>
