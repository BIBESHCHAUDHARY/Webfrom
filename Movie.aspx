<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Movie.aspx.cs" Inherits="Hello_Webform.Movie" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Movie Management</title>
    <style>
        body { font-family: Arial, sans-serif; margin: 20px; }
        .container { max-width: 900px; margin: 0 auto; }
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
        .dropdown { width: 260px; padding: 5px; }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="container">
            <div class="header">
                <h1>Movie Management System</h1>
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

            <h2>Movie Details</h2>
            
            <div class="form-group">
                <label for="txtMovieId">Movie ID:</label>
                <asp:TextBox ID="txtMovieId" runat="server" ReadOnly="true"></asp:TextBox>
            </div>
            
            <div class="form-group">
                <label for="txtTitle">Title:</label>
                <asp:TextBox ID="txtTitle" runat="server"></asp:TextBox>
            </div>
            
            <div class="form-group">
                <label for="txtDuration">Duration (min):</label>
                <asp:TextBox ID="txtDuration" runat="server"></asp:TextBox>
            </div>
            
            <div class="form-group">
                <label for="ddlLanguage">Language:</label>
                <asp:DropDownList ID="ddlLanguage" runat="server" CssClass="dropdown">
                    <asp:ListItem Value="">Select Language</asp:ListItem>
                    <asp:ListItem Value="English">English</asp:ListItem>
                    <asp:ListItem Value="Hindi">Hindi</asp:ListItem>
                    <asp:ListItem Value="Tamil">Tamil</asp:ListItem>
                    <asp:ListItem Value="Telugu">Telugu</asp:ListItem>
                    <asp:ListItem Value="Malayalam">Malayalam</asp:ListItem>
                    <asp:ListItem Value="Kannada">Kannada</asp:ListItem>
                    <asp:ListItem Value="Other">Other</asp:ListItem>
                </asp:DropDownList>
            </div>
            
            <div class="form-group">
                <label for="ddlGenre">Genre:</label>
                <asp:DropDownList ID="ddlGenre" runat="server" CssClass="dropdown">
                    <asp:ListItem Value="">Select Genre</asp:ListItem>
                    <asp:ListItem Value="Action">Action</asp:ListItem>
                    <asp:ListItem Value="Comedy">Comedy</asp:ListItem>
                    <asp:ListItem Value="Drama">Drama</asp:ListItem>
                    <asp:ListItem Value="Horror">Horror</asp:ListItem>
                    <asp:ListItem Value="Romance">Romance</asp:ListItem>
                    <asp:ListItem Value="Thriller">Thriller</asp:ListItem>
                    <asp:ListItem Value="Sci-Fi">Sci-Fi</asp:ListItem>
                    <asp:ListItem Value="Animation">Animation</asp:ListItem>
                    <asp:ListItem Value="Documentary">Documentary</asp:ListItem>
                </asp:DropDownList>
            </div>
            
            <div class="form-group">
                <label for="txtReleaseDate">Release Date:</label>
                <asp:TextBox ID="txtReleaseDate" runat="server" TextMode="Date"></asp:TextBox>
            </div>
            
            <div class="form-group">
                <label for="txtRating">Rating:</label>
                <asp:TextBox ID="txtRating" runat="server"></asp:TextBox>
            </div>
            
            <div class="form-group">
                <label for="ddlMovieStatus">Movie Status:</label>
                <asp:DropDownList ID="ddlMovieStatus" runat="server" CssClass="dropdown">
                    <asp:ListItem Value="">Select Status</asp:ListItem>
                    <asp:ListItem Value="Now Showing">Now Showing</asp:ListItem>
                    <asp:ListItem Value="Coming Soon">Coming Soon</asp:ListItem>
                    <asp:ListItem Value="Ended">Ended</asp:ListItem>
                </asp:DropDownList>
            </div>
            
            <div class="button-group">
                <asp:Button ID="btnSave" runat="server" Text="Save" OnClick="btnSave_Click" />
                <asp:Button ID="btnUpdate" runat="server" Text="Update" OnClick="btnUpdate_Click" />
                <asp:Button ID="btnDelete" runat="server" Text="Delete" OnClick="btnDelete_Click" />
                <asp:Button ID="btnClear" runat="server" Text="Clear" OnClick="btnClear_Click" />
            </div>
            
            <div class="grid-view">
                <h3>All Movies</h3>
                <asp:GridView ID="gvMovies" runat="server" AutoGenerateColumns="False" 
                    OnSelectedIndexChanged="gvMovies_SelectedIndexChanged" DataKeyNames="MOVIE_ID">
                    <Columns>
                        <asp:CommandField ShowSelectButton="True" />
                        <asp:BoundField DataField="MOVIE_ID" HeaderText="Movie ID" />
                        <asp:BoundField DataField="TITLE" HeaderText="Title" />
                        <asp:BoundField DataField="DURATION" HeaderText="Duration" />
                        <asp:BoundField DataField="LANGUAGE" HeaderText="Language" />
                        <asp:BoundField DataField="GENRE" HeaderText="Genre" />
                        <asp:BoundField DataField="RELEASE_DATE" HeaderText="Release Date" DataFormatString="{0:yyyy-MM-dd}" />
                        <asp:BoundField DataField="RATING" HeaderText="Rating" />
                        <asp:BoundField DataField="MOVIE_STATUS" HeaderText="Status" />
                    </Columns>
                </asp:GridView>
            </div>
            
            <asp:Label ID="lblMessage" runat="server" ForeColor="Red"></asp:Label>
        </div>
    </form>
</body>
</html>
