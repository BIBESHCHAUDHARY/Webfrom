<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Showtimes.aspx.cs" Inherits="Hello_Webform.Showtimes" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Showtime Management</title>
    <style>
        body { font-family: Arial, sans-serif; margin: 20px; }
        .container { max-width: 1100px; margin: 0 auto; }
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
        .checkbox-group { margin-top: 5px; }
        .checkbox-group label { font-weight: normal; }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="container">
            <div class="header">
                <h1>Showtime Management System</h1>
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

            <h2>Showtime Details</h2>
            
            <div class="form-group">
                <label for="txtShowId">Show ID:</label>
                <asp:TextBox ID="txtShowId" runat="server" ReadOnly="true"></asp:TextBox>
            </div>
            
            <div class="form-group">
                <label for="ddlHallId">Hall:</label>
                <asp:DropDownList ID="ddlHallId" runat="server" CssClass="dropdown">
                </asp:DropDownList>
            </div>
            
            <div class="form-group">
                <label for="ddlMovieId">Movie:</label>
                <asp:DropDownList ID="ddlMovieId" runat="server" CssClass="dropdown">
                </asp:DropDownList>
            </div>
            
            <div class="form-group">
                <label for="txtShowDate">Show Date:</label>
                <asp:TextBox ID="txtShowDate" runat="server" TextMode="Date"></asp:TextBox>
            </div>
            
            <div class="form-group">
                <label for="txtShowTime">Show Time:</label>
                <asp:TextBox ID="txtShowTime" runat="server" TextMode="Time"></asp:TextBox>
            </div>
            
            <div class="form-group">
                <label for="txtTicketPrice">Ticket Price:</label>
                <asp:TextBox ID="txtTicketPrice" runat="server"></asp:TextBox>
            </div>
            
            <div class="form-group">
                <label for="chkIsHoliday">Holiday:</label>
                <div class="checkbox-group">
                    <asp:CheckBox ID="chkIsHoliday" runat="server" Text="Is Holiday" />
                </div>
            </div>
            
            <div class="form-group">
                <label for="chkIsNewRelease">New Release:</label>
                <div class="checkbox-group">
                    <asp:CheckBox ID="chkIsNewRelease" runat="server" Text="Is New Release" />
                </div>
            </div>
            
            <div class="button-group">
                <asp:Button ID="btnSave" runat="server" Text="Save" OnClick="btnSave_Click" />
                <asp:Button ID="btnUpdate" runat="server" Text="Update" OnClick="btnUpdate_Click" />
                <asp:Button ID="btnDelete" runat="server" Text="Delete" OnClick="btnDelete_Click" />
                <asp:Button ID="btnClear" runat="server" Text="Clear" OnClick="btnClear_Click" />
            </div>
            
            <div class="grid-view">
                <h3>All Showtimes</h3>
                <asp:GridView ID="gvShowtimes" runat="server" AutoGenerateColumns="False" 
                    OnSelectedIndexChanged="gvShowtimes_SelectedIndexChanged" DataKeyNames="SHOW_ID">
                    <Columns>
                        <asp:CommandField ShowSelectButton="True" />
                        <asp:BoundField DataField="SHOW_ID" HeaderText="Show ID" />
                        <asp:BoundField DataField="HALL_INFO" HeaderText="Hall" />
                        <asp:BoundField DataField="MOVIE_TITLE" HeaderText="Movie" />
                        <asp:BoundField DataField="SHOW_DATE" HeaderText="Date" DataFormatString="{0:yyyy-MM-dd}" />
                        <asp:BoundField DataField="SHOW_TIME" HeaderText="Time" DataFormatString="{0:HH:mm}" />
                        <asp:BoundField DataField="TICKET_PRICE" HeaderText="Price" DataFormatString="{0:C}" />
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
