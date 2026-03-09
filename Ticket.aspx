<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Ticket.aspx.cs" Inherits="Hello_Webform.Ticket" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Ticket Management</title>
    <style>
        body { font-family: Arial, sans-serif; margin: 20px; }
        .container { max-width: 900px; margin: 0 auto; }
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
                <h1>Ticket Management System</h1>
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

            <h2>Ticket Details</h2>
            
            <div class="form-group">
                <label for="txtTicketId">Ticket ID:</label>
                <asp:TextBox ID="txtTicketId" runat="server" ReadOnly="true"></asp:TextBox>
            </div>
            
            <div class="form-group">
                <label for="ddlBookingId">Booking ID:</label>
                <asp:DropDownList ID="ddlBookingId" runat="server" CssClass="dropdown">
                </asp:DropDownList>
            </div>
            
            <div class="form-group">
                <label for="txtIssuedTime">Issued Time:</label>
                <asp:TextBox ID="txtIssuedTime" runat="server" TextMode="DateTimeLocal"></asp:TextBox>
            </div>
            
            <div class="form-group">
                <label for="ddlTicketStatus">Ticket Status:</label>
                <asp:DropDownList ID="ddlTicketStatus" runat="server" CssClass="dropdown">
                    <asp:ListItem Value="">Select Status</asp:ListItem>
                    <asp:ListItem Value="Issued">Issued</asp:ListItem>
                    <asp:ListItem Value="Used">Used</asp:ListItem>
                    <asp:ListItem Value="Cancelled">Cancelled</asp:ListItem>
                    <asp:ListItem Value="Expired">Expired</asp:ListItem>
                </asp:DropDownList>
            </div>
            
            <div class="button-group">
                <asp:Button ID="btnSave" runat="server" Text="Save" OnClick="btnSave_Click" />
                <asp:Button ID="btnUpdate" runat="server" Text="Update" OnClick="btnUpdate_Click" />
                <asp:Button ID="btnDelete" runat="server" Text="Delete" OnClick="btnDelete_Click" />
                <asp:Button ID="btnClear" runat="server" Text="Clear" OnClick="btnClear_Click" />
            </div>
            
            <div class="grid-view">
                <h3>All Tickets</h3>
                <asp:GridView ID="gvTickets" runat="server" AutoGenerateColumns="False" 
                    OnSelectedIndexChanged="gvTickets_SelectedIndexChanged" DataKeyNames="TICKET_ID">
                    <Columns>
                        <asp:CommandField ShowSelectButton="True" />
                        <asp:BoundField DataField="TICKET_ID" HeaderText="Ticket ID" />
                        <asp:BoundField DataField="BOOKING_ID" HeaderText="Booking ID" />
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
