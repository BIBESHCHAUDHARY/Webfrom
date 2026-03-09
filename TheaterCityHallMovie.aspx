<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="TheaterCityHallMovie.aspx.cs" Inherits="Hello_Webform.TheaterCityHallMovie" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Theater Movie Schedule</title>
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
        .dropdown { width: 310px; padding: 5px; }
        .hall-info { background-color: #e8f4f8; padding: 15px; margin-bottom: 20px; border-radius: 5px; }
        .hall-info h3 { margin-top: 0; color: #0066cc; }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="container">
            <div class="header">
                <h1>Theater Movie Schedule System</h1>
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

            <h2>Theater Movie Schedule</h2>
            
            <div class="form-group">
                <label for="ddlCinema">Select Cinema:</label>
                <asp:DropDownList ID="ddlCinema" runat="server" CssClass="dropdown" AutoPostBack="true" OnSelectedIndexChanged="ddlCinema_SelectedIndexChanged">
                </asp:DropDownList>
            </div>
            
            <div class="form-group">
                <label for="ddlHall">Select Hall:</label>
                <asp:DropDownList ID="ddlHall" runat="server" CssClass="dropdown">
                </asp:DropDownList>
                <asp:Button ID="btnSearch" runat="server" Text="Search" OnClick="btnSearch_Click" />
            </div>
            
            <asp:Panel ID="pnlHallInfo" runat="server" Visible="false" CssClass="hall-info">
                <h3>Hall Details</h3>
                <div class="form-group">
                    <label>Cinema:</label>
                    <asp:Label ID="lblCinemaName" runat="server" Font-Bold="true"></asp:Label>
                </div>
                <div class="form-group">
                    <label>Hall Label:</label>
                    <asp:Label ID="lblHallLabel" runat="server" Font-Bold="true"></asp:Label>
                </div>
                <div class="form-group">
                    <label>Total Capacity:</label>
                    <asp:Label ID="lblTotalCapacity" runat="server" Font-Bold="true"></asp:Label>
                </div>
                <div class="form-group">
                    <label>Hall Type:</label>
                    <asp:Label ID="lblHallType" runat="server" Font-Bold="true"></asp:Label>
                </div>
                <div class="form-group">
                    <label>Hall Price:</label>
                    <asp:Label ID="lblHallPrice" runat="server" Font-Bold="true"></asp:Label>
                </div>
                <div class="form-group">
                    <label>Hall Status:</label>
                    <asp:Label ID="lblHallStatus" runat="server" Font-Bold="true"></asp:Label>
                </div>
            </asp:Panel>
            
            <div class="grid-view">
                <h3>Movie Schedule</h3>
                <asp:GridView ID="gvMovieSchedule" runat="server" AutoGenerateColumns="False" 
                    EmptyDataText="No movies found for this hall.">
                    <Columns>
                        <asp:BoundField DataField="MOVIE_TITLE" HeaderText="Movie Title" />
                        <asp:BoundField DataField="GENRE" HeaderText="Genre" />
                        <asp:BoundField DataField="LANGUAGE" HeaderText="Language" />
                        <asp:BoundField DataField="DURATION" HeaderText="Duration (min)" />
                        <asp:BoundField DataField="RATING" HeaderText="Rating" />
                        <asp:BoundField DataField="SHOW_DATE" HeaderText="Show Date" DataFormatString="{0:yyyy-MM-dd}" />
                        <asp:BoundField DataField="SHOW_TIME" HeaderText="Show Time" DataFormatString="{0:HH:mm}" />
                        <asp:BoundField DataField="TICKET_PRICE" HeaderText="Ticket Price" DataFormatString="{0:C}" />
                        <asp:BoundField DataField="IS_HOLIDAY" HeaderText="Holiday" />
                        <asp:BoundField DataField="IS_NEW_RELEASE" HeaderText="New Release" />
                    </Columns>
                </asp:GridView>
            </div>
            
            <asp:Label ID="lblMessage" runat="server" ForeColor="Red"></asp:Label>
        </div>
    </form>
</body>
</html>
