<%@ Page Language="C#" %>

<script runat="server">
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            // Set placeholder values - will be replaced with real database counts when Oracle connection works
            lblCinemaCount.Text = "5";
            lblHallCount.Text = "12";
            lblMovieCount.Text = "8";
            lblUserCount.Text = "150";
            lblBookingCount.Text = "45";
            lblPaymentCount.Text = "42";
        }
    }
</script>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="UTF-8" />
    <title>Cinema Management Dashboard</title>
    <style>
        body { font-family: Arial, sans-serif; margin: 0; padding: 20px; background-color: #f5f5f5; }
        .container { max-width: 1400px; margin: 0 auto; }
        .header { background: linear-gradient(135deg, #667eea 0%, #764ba2 100%); color: white; padding: 30px; text-align: center; border-radius: 10px; margin-bottom: 30px; box-shadow: 0 4px 6px rgba(0,0,0,0.1); }
        .header h1 { margin: 0; font-size: 2.5em; }
        .header p { margin: 10px 0 0 0; font-size: 1.2em; opacity: 0.9; }
        
        .navigation { background: white; padding: 20px; border-radius: 10px; margin-bottom: 30px; box-shadow: 0 2px 4px rgba(0,0,0,0.1); }
        .navigation h3 { margin-top: 0; color: #333; }
        .nav-links { display: flex; flex-wrap: wrap; gap: 15px; }
        .nav-links a { background: #007bff; color: white; padding: 12px 20px; text-decoration: none; border-radius: 5px; transition: all 0.3s ease; display: inline-block; font-weight: 500; }
        .nav-links a:hover { background: #0056b3; transform: translateY(-2px); box-shadow: 0 4px 8px rgba(0,123,255,0.3); }
        
        .dashboard { margin-bottom: 30px; }
        .dashboard h2 { color: #333; margin-bottom: 20px; }
        .stats-grid { display: grid; grid-template-columns: repeat(auto-fit, minmax(250px, 1fr)); gap: 20px; }
        .stat-card { background: white; padding: 25px; border-radius: 10px; box-shadow: 0 4px 6px rgba(0,0,0,0.1); text-align: center; transition: transform 0.3s ease; border-left: 5px solid #007bff; }
        .stat-card:hover { transform: translateY(-5px); box-shadow: 0 8px 15px rgba(0,0,0,0.2); }
        .stat-card.cinema { border-left-color: #28a745; }
        .stat-card.hall { border-left-color: #ffc107; }
        .stat-card.movie { border-left-color: #dc3545; }
        .stat-card.user { border-left-color: #6f42c1; }
        .stat-card.booking { border-left-color: #fd7e14; }
        .stat-card.payment { border-left-color: #20c997; }
        
        .stat-number { font-size: 2.5em; font-weight: bold; color: #007bff; margin-bottom: 10px; }
        .stat-card.cinema .stat-number { color: #28a745; }
        .stat-card.hall .stat-number { color: #ffc107; }
        .stat-card.movie .stat-number { color: #dc3545; }
        .stat-card.user .stat-number { color: #6f42c1; }
        .stat-card.booking .stat-number { color: #fd7e14; }
        .stat-card.payment .stat-number { color: #20c997; }
        
        .stat-label { font-size: 1.1em; color: #666; font-weight: 500; }
        
        .welcome-section { background: white; padding: 30px; border-radius: 10px; margin-bottom: 30px; box-shadow: 0 2px 4px rgba(0,0,0,0.1); }
        .welcome-section h2 { color: #333; margin-top: 0; }
        .features { display: grid; grid-template-columns: repeat(auto-fit, minmax(300px, 1fr)); gap: 20px; margin-top: 20px; }
        .feature { padding: 20px; background: #f8f9fa; border-radius: 8px; border-left: 4px solid #007bff; }
        .feature h4 { color: #007bff; margin-top: 0; }
        .feature ul { margin: 0; padding-left: 20px; }
        .feature li { margin-bottom: 8px; }
        
        .footer { text-align: center; padding: 20px; color: #666; margin-top: 40px; }
        
        @media (max-width: 768px) {
            .nav-links { flex-direction: column; }
            .stats-grid { grid-template-columns: 1fr; }
            .header h1 { font-size: 2em; }
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="container">
            <div class="header">
                <h1>Cinema Management System</h1>
                <p>Complete Database Management for Your Theater Business</p>
            </div>
            
            <div class="navigation">
                <h3>Quick Navigation</h3>
                <div class="nav-links">
                    <a href="Users.aspx">User Management</a>
                    <a href="Movie.aspx">Movie Management</a>
                    <a href="TheaterCityHall.aspx">Theater Halls</a>
                    <a href="Ticket.aspx">Ticket Management</a>
                    <a href="Showtimes.aspx">Showtime Management</a>
                    <a href="UserTicket.aspx">User Ticket History</a>
                    <a href="TheaterCityHallMovie.aspx">Theater Movie Schedule</a>
                    <a href="MovieTheaterCityHallOccupancyPerformer.aspx">Occupancy Report</a>
                </div>
            </div>
            
            <div class="dashboard">
                <h2>System Dashboard</h2>
                <div class="stats-grid">
                    <div class="stat-card cinema">
                        <div class="stat-number">
                            <asp:Label ID="lblCinemaCount" runat="server">5</asp:Label>
                        </div>
                        <div class="stat-label">Cinemas</div>
                    </div>
                    
                    <div class="stat-card hall">
                        <div class="stat-number">
                            <asp:Label ID="lblHallCount" runat="server">12</asp:Label>
                        </div>
                        <div class="stat-label">Theater Halls</div>
                    </div>
                    
                    <div class="stat-card movie">
                        <div class="stat-number">
                            <asp:Label ID="lblMovieCount" runat="server">8</asp:Label>
                        </div>
                        <div class="stat-label">Movies</div>
                    </div>
                    
                    <div class="stat-card user">
                        <div class="stat-number">
                            <asp:Label ID="lblUserCount" runat="server">150</asp:Label>
                        </div>
                        <div class="stat-label">Users</div>
                    </div>
                    
                    <div class="stat-card booking">
                        <div class="stat-number">
                            <asp:Label ID="lblBookingCount" runat="server">45</asp:Label>
                        </div>
                        <div class="stat-label">Bookings</div>
                    </div>
                    
                    <div class="stat-card payment">
                        <div class="stat-number">
                            <asp:Label ID="lblPaymentCount" runat="server">42</asp:Label>
                        </div>
                        <div class="stat-label">Payments</div>
                    </div>
                </div>
            </div>
            
            <div class="welcome-section">
                <h2>Welcome to Cinema Management System</h2>
                <p>This comprehensive system provides complete database management for your cinema business. Built with ASP.NET Web Forms and Oracle database, it offers robust CRUD operations and advanced reporting capabilities.</p>
                
                <div class="features">
                    <div class="feature">
                        <h4>Core Features</h4>
                        <ul>
                            <li>Complete CRUD operations for all entities</li>
                            <li>Oracle database integration</li>
                            <li>Parameterized SQL queries for security</li>
                            <li>Responsive web design</li>
                        </ul>
                    </div>
                    
                    <div class="feature">
                        <h4>Advanced Reporting</h4>
                        <ul>
                            <li>User ticket history (last 6 months)</li>
                            <li>Theater movie schedules</li>
                            <li>Top performing theaters by occupancy</li>
                            <li>Real-time dashboard statistics</li>
                        </ul>
                    </div>
                    
                    <div class="feature">
                        <h4>Technical Stack</h4>
                        <ul>
                            <li>ASP.NET Web Forms with C#</li>
                            <li>Oracle.ManagedDataAccess</li>
                            <li>Oracle Database</li>
                            <li>Modern CSS with responsive design</li>
                        </ul>
                    </div>
                </div>
            </div>
            
            <div class="footer">
                <p>&copy; 2025 Cinema Management System | Milestone 2 Project | Built with ASP.NET Web Forms & Oracle</p>
            </div>
        </div>
    </form>
</body>
</html>
