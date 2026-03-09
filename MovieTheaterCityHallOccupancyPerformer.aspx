<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="MovieTheaterCityHallOccupancyPerformer.aspx.cs" Inherits="Hello_Webform.MovieTheaterCityHallOccupancyPerformer" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Theater Occupancy Report</title>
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
        .movie-info { background-color: #e8f4f8; padding: 15px; margin-bottom: 20px; border-radius: 5px; }
        .movie-info h3 { margin-top: 0; color: #0066cc; }
        .report-info { background-color: #fff3cd; padding: 15px; margin-bottom: 20px; border-radius: 5px; border: 1px solid #ffeaa7; }
        .report-info h3 { margin-top: 0; color: #856404; }
        .grid-view table { border-collapse: collapse; width: 100%; }
        .grid-view th, .grid-view td { border: 1px solid #ddd; padding: 8px; text-align: left; }
        .grid-view th { background-color: #f2f2f2; font-weight: bold; }
        .grid-view tr:nth-child(even) { background-color: #f9f9f9; }
        .grid-view tr:hover { background-color: #f5f5f5; }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="container">
            <div class="header">
                <h1>Theater Occupancy Report System</h1>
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

            <h2>Top 3 Theater Halls by Occupancy for Selected Movie</h2>
            
            <div class="form-group">
                <label for="ddlMovie">Select Movie:</label>
                <asp:DropDownList ID="ddlMovie" runat="server" CssClass="dropdown">
                </asp:DropDownList>
                <asp:Button ID="btnSearch" runat="server" Text="Generate Report" OnClick="btnSearch_Click" />
            </div>
            
            <asp:Panel ID="pnlMovieInfo" runat="server" Visible="false" CssClass="movie-info">
                <h3>Movie Details</h3>
                <div class="form-group">
                    <label>Movie Title:</label>
                    <asp:Label ID="lblMovieTitle" runat="server" Font-Bold="true"></asp:Label>
                </div>
                <div class="form-group">
                    <label>Genre:</label>
                    <asp:Label ID="lblGenre" runat="server" Font-Bold="true"></asp:Label>
                </div>
                <div class="form-group">
                    <label>Language:</label>
                    <asp:Label ID="lblLanguage" runat="server" Font-Bold="true"></asp:Label>
                </div>
                <div class="form-group">
                    <label>Duration:</label>
                    <asp:Label ID="lblDuration" runat="server" Font-Bold="true"></asp:Label>
                </div>
                <div class="form-group">
                    <label>Rating:</label>
                    <asp:Label ID="lblRating" runat="server" Font-Bold="true"></asp:Label>
                </div>
            </asp:Panel>
            
            <asp:Panel ID="pnlReportInfo" runat="server" Visible="false" CssClass="report-info">
                <h3>Report Information</h3>
                <p><strong>Note:</strong> This report shows the top 3 theater halls with the highest seat occupancy percentage for the selected movie. Only paid tickets are counted as seat occupancy.</p>
            </asp:Panel>
            
            <div class="grid-view">
                <h3>Occupancy Report</h3>
                <asp:GridView ID="gvOccupancyReport" runat="server" AutoGenerateColumns="False" 
                    EmptyDataText="No occupancy data found for this movie.">
                    <Columns>
                        <asp:BoundField DataField="CINEMA_NAME" HeaderText="Cinema Name" />
                        <asp:BoundField DataField="HALL_LABEL" HeaderText="Hall Label" />
                        <asp:BoundField DataField="TOTAL_CAPACITY" HeaderText="Total Capacity" />
                        <asp:BoundField DataField="PAID_SEATS" HeaderText="Paid Seats" />
                        <asp:BoundField DataField="OCCUPANCY_PERCENTAGE" HeaderText="Occupancy %" DataFormatString="{0:F2}%" />
                    </Columns>
                </asp:GridView>
            </div>
            
            <asp:Label ID="lblMessage" runat="server" ForeColor="Red"></asp:Label>
        </div>
    </form>
</body>
</html>
