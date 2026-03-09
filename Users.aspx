<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Users.aspx.cs" Inherits="Hello_Webform.Users" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>User Management</title>
    <style>
        body { font-family: Arial, sans-serif; margin: 20px; }
        .container { max-width: 800px; margin: 0 auto; }
        .form-group { margin-bottom: 15px; }
        .form-group label { display: inline-block; width: 120px; font-weight: bold; }
        .form-group input { width: 250px; padding: 5px; }
        .button-group { margin: 20px 0; }
        .button-group button { margin-right: 10px; padding: 8px 15px; }
        .grid-view { margin-top: 20px; }
        .header { background-color: #f0f0f0; padding: 10px; text-align: center; margin-bottom: 20px; }
        .navigation { margin-bottom: 20px; }
        .navigation a { margin-right: 15px; text-decoration: none; color: #0066cc; }
        .navigation a:hover { text-decoration: underline; }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="container">
            <div class="header">
                <h1>User Management System</h1>
            </div>
            
            <div class="navigation">
                <a href="Default.aspx">Home</a>
                <a href="Users.aspx">Users</a>
                <a href="Movie.aspx">Movies</a>
                <a href="TheaterCityHall.aspx">Theater Halls</a>
                <a href="Ticket.aspx">Tickets</a>
                <a href="Showtimes.aspx">Showtimes</a>
                <a href="UserTicket.aspx">User Tickets</a>
                <a href="TheaterCityHallMovie.aspx">Theater Movies</a>
                <a href="MovieTheaterCityHallOccupancyPerformer.aspx">Occupancy Report</a>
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
                <asp:GridView ID="gvUsers" runat="server" AutoGenerateColumns="False" 
                    OnSelectedIndexChanged="gvUsers_SelectedIndexChanged" DataKeyNames="USER_NAME">
                    <Columns>
                        <asp:CommandField ShowSelectButton="True" />
                        <asp:BoundField DataField="USER_NAME" HeaderText="User Name" />
                        <asp:BoundField DataField="EMAIL" HeaderText="Email" />
                        <asp:BoundField DataField="ADDRESS" HeaderText="Address" />
                        <asp:BoundField DataField="PHONE_NUMBER" HeaderText="Phone Number" />
                    </Columns>
                </asp:GridView>
            </div>
            
            <asp:Label ID="lblMessage" runat="server" ForeColor="Red"></asp:Label>
        </div>
    </form>
</body>
</html>
