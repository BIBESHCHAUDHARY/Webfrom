<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="TheaterCityHall.aspx.cs" Inherits="Hello_Webform.TheaterCityHall" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Theater Hall Management</title>
    <style>
        body { font-family: Arial, sans-serif; margin: 20px; }
        .container { max-width: 1000px; margin: 0 auto; }
        .form-group { margin-bottom: 15px; }
        .form-group label { display: inline-block; width: 150px; font-weight: bold; }
        .form-group input, .form-group select { width: 250px; padding: 5px; }
        .button-group { margin: 20px 0; }
        .button-group button { margin-right: 10px; padding: 8px 15px; }
        .grid-view { margin-top: 20px; }
        .header { background-color: #f0f0f0; padding: 10px; text-align: center; margin-bottom: 20px; }
        .navigation { margin-bottom: 20px; }
        .navigation a { margin-right: 15px; text-decoration: none; color: #0066cc; }
        .navigation a:hover { text-decoration: underline; }
        .dropdown { width: 260px; padding: 5px; }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="container">
            <div class="header">
                <h1>Theater Hall Management System</h1>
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

            <h2>Hall Details</h2>
            
            <div class="form-group">
                <label for="txtHallId">Hall ID:</label>
                <asp:TextBox ID="txtHallId" runat="server" ReadOnly="true"></asp:TextBox>
            </div>
            
            <div class="form-group">
                <label for="ddlCinema">Cinema:</label>
                <asp:DropDownList ID="ddlCinema" runat="server" CssClass="dropdown">
                </asp:DropDownList>
            </div>
            
            <div class="form-group">
                <label for="txtHallLabel">Hall Label:</label>
                <asp:TextBox ID="txtHallLabel" runat="server"></asp:TextBox>
            </div>
            
            <div class="form-group">
                <label for="txtTotalCapacity">Total Capacity:</label>
                <asp:TextBox ID="txtTotalCapacity" runat="server"></asp:TextBox>
            </div>
            
            <div class="form-group">
                <label for="ddlHallType">Hall Type:</label>
                <asp:DropDownList ID="ddlHallType" runat="server" CssClass="dropdown">
                    <asp:ListItem Value="">Select Hall Type</asp:ListItem>
                    <asp:ListItem Value="2D">2D</asp:ListItem>
                    <asp:ListItem Value="3D">3D</asp:ListItem>
                    <asp:ListItem Value="IMAX">IMAX</asp:ListItem>
                    <asp:ListItem Value="4DX">4DX</asp:ListItem>
                    <asp:ListItem Value="Premium">Premium</asp:ListItem>
                </asp:DropDownList>
            </div>
            
            <div class="form-group">
                <label for="txtHallPrice">Hall Price:</label>
                <asp:TextBox ID="txtHallPrice" runat="server"></asp:TextBox>
            </div>
            
            <div class="form-group">
                <label for="ddlHallStatus">Hall Status:</label>
                <asp:DropDownList ID="ddlHallStatus" runat="server" CssClass="dropdown">
                    <asp:ListItem Value="">Select Status</asp:ListItem>
                    <asp:ListItem Value="Active">Active</asp:ListItem>
                    <asp:ListItem Value="Inactive">Inactive</asp:ListItem>
                    <asp:ListItem Value="Maintenance">Maintenance</asp:ListItem>
                </asp:DropDownList>
            </div>
            
            <div class="button-group">
                <asp:Button ID="btnSave" runat="server" Text="Save" OnClick="btnSave_Click" />
                <asp:Button ID="btnUpdate" runat="server" Text="Update" OnClick="btnUpdate_Click" />
                <asp:Button ID="btnDelete" runat="server" Text="Delete" OnClick="btnDelete_Click" />
                <asp:Button ID="btnClear" runat="server" Text="Clear" OnClick="btnClear_Click" />
            </div>
            
            <div class="grid-view">
                <h3>All Halls</h3>
                <asp:GridView ID="gvHalls" runat="server" AutoGenerateColumns="False" 
                    OnSelectedIndexChanged="gvHalls_SelectedIndexChanged" DataKeyNames="HALL_ID">
                    <Columns>
                        <asp:CommandField ShowSelectButton="True" />
                        <asp:BoundField DataField="HALL_ID" HeaderText="Hall ID" />
                        <asp:BoundField DataField="CINEMA_NAME" HeaderText="Cinema Name" />
                        <asp:BoundField DataField="HALL_LABEL" HeaderText="Hall Label" />
                        <asp:BoundField DataField="TOTAL_CAPACITY" HeaderText="Capacity" />
                        <asp:BoundField DataField="HALL_TYPE" HeaderText="Type" />
                        <asp:BoundField DataField="HALL_PRICE" HeaderText="Price" DataFormatString="{0:C}" />
                        <asp:BoundField DataField="HALL_STATUS" HeaderText="Status" />
                    </Columns>
                </asp:GridView>
            </div>
            
            <asp:Label ID="lblMessage" runat="server" ForeColor="Red"></asp:Label>
        </div>
    </form>
</body>
</html>
