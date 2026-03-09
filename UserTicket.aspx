<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="UserTicket.aspx.cs" Inherits="Hello_Webform.UserTicket" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>User Ticket History</title>
    <style>
        body { font-family: Arial, sans-serif; margin: 20px; }
        .container { max-width: 1200px; margin: 0 auto; }
        .form-group { margin-bottom: 15px; }
        .form-group label { display: inline-block; width: 150px; font-weight: bold; }
        .form-group select { width: 300px; padding: 5px; }
        .button-group { margin: 20px 0; }
        .button-group button { margin-right: 10px; padding: 8px 15px; }
        .grid-view { margin-top: 20px; }
        .header { background-color: #f0f0f0; padding: 10px; text-align: center; margin-bottom: 20px; }
        .navigation { margin-bottom: 20px; }
        .navigation a { margin-right: 15px; text-decoration: none; color: #0066cc; }
        .navigation a:hover { text-decoration: underline; }
        .user-info { background-color: #e8f4f8; padding: 15px; margin-bottom: 20px; border-radius: 5px; }
        .user-info h3 { margin-top: 0; color: #0066cc; }
        .dropdown { width: 310px; padding: 5px; }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="container">
            <div class="header">
                <h1>User Ticket History System</h1>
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

            <h2>User Ticket History (Last 6 Months)</h2>
            
            <div class="form-group">
                <label for="ddlUser">Select User:</label>
                <asp:DropDownList ID="ddlUser" runat="server" CssClass="dropdown">
                </asp:DropDownList>
                <asp:Button ID="btnSearch" runat="server" Text="Search" OnClick="btnSearch_Click" />
            </div>
            
            <asp:Panel ID="pnlUserInfo" runat="server" Visible="false" CssClass="user-info">
                <h3>User Details</h3>
                <div class="form-group">
                    <label>User Name:</label>
                    <asp:Label ID="lblUserName" runat="server" Font-Bold="true"></asp:Label>
                </div>
                <div class="form-group">
                    <label>Email:</label>
                    <asp:Label ID="lblEmail" runat="server" Font-Bold="true"></asp:Label>
                </div>
                <div class="form-group">
                    <label>Address:</label>
                    <asp:Label ID="lblAddress" runat="server" Font-Bold="true"></asp:Label>
                </div>
                <div class="form-group">
                    <label>Phone Number:</label>
                    <asp:Label ID="lblPhoneNumber" runat="server" Font-Bold="true"></asp:Label>
                </div>
            </asp:Panel>
            
            <div class="grid-view">
                <h3>Ticket History</h3>
                <asp:GridView ID="gvTicketHistory" runat="server" AutoGenerateColumns="False" 
                    EmptyDataText="No tickets found for this user in the last 6 months.">
                    <Columns>
                        <asp:BoundField DataField="BOOKING_ID" HeaderText="Booking ID" />
                        <asp:BoundField DataField="TICKET_ID" HeaderText="Ticket ID" />
                        <asp:BoundField DataField="MOVIE_TITLE" HeaderText="Movie Title" />
                        <asp:BoundField DataField="CINEMA_NAME" HeaderText="Cinema" />
                        <asp:BoundField DataField="HALL_LABEL" HeaderText="Hall" />
                        <asp:BoundField DataField="SHOW_DATE" HeaderText="Show Date" DataFormatString="{0:yyyy-MM-dd}" />
                        <asp:BoundField DataField="SHOW_TIME" HeaderText="Show Time" DataFormatString="{0:HH:mm}" />
                        <asp:BoundField DataField="TICKET_PRICE" HeaderText="Price" DataFormatString="{0:C}" />
                        <asp:BoundField DataField="ISSUED_TIME" HeaderText="Issued Time" DataFormatString="{0:yyyy-MM-dd HH:mm}" />
                        <asp:BoundField DataField="TICKET_STATUS" HeaderText="Status" />
                    </Columns>
                </asp:GridView>
            </div>
            
            <asp:Label ID="lblMessage" runat="server" ForeColor="Red"></asp:Label>
        </div>
    </form>
</body>
</html>
