<%@ Page Title="Kumari Cinema - Management Portal" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="SimpleWebForm.aspx.cs" Inherits="kkcinema.SimpleWebForm" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container mt-5">
        <div class="jumbotron text-center py-5 bg-light rounded">
            <h1 class="display-4">🎬 Kumari Cinema Management Portal</h1>
            <p class="lead">Comprehensive CRUD Operations for Cinema Management System</p>
            <hr class="my-4">
            <p>Access all administrative forms to manage users, theaters, movies, showtimes, and tickets.</p>
        </div>

        <div class="row mt-5">
            <!-- User Management Card -->
            <div class="col-md-6 col-lg-4 mb-4">
                <div class="card h-100 shadow-sm">
                    <div class="card-body">
                        <div class="d-flex align-items-center mb-3">
                            <div class="flex-shrink-0">
                                <span style="font-size: 2.5rem;">👥</span>
                            </div>
                            <div class="flex-grow-1 ms-3">
                                <h5 class="card-title mb-0">User Management</h5>
                            </div>
                        </div>
                        <p class="card-text">Manage user accounts, roles, and permissions. Create, update, and delete user profiles.</p>
                        <ul class="list-unstyled small text-muted">
                            <li>✓ User registration</li>
                            <li>✓ Role assignment (Admin/Staff/User)</li>
                            <li>✓ Password management</li>
                        </ul>
                    </div>
                    <div class="card-footer bg-transparent">
                        <a href="UserDetails.aspx" class="btn btn-primary w-100">
                            <i class="bi bi-person-gear"></i> Manage Users
                        </a>
                    </div>
                </div>
            </div>

            <!-- Theater & Hall Management Card -->
            <div class="col-md-6 col-lg-4 mb-4">
                <div class="card h-100 shadow-sm">
                    <div class="card-body">
                        <div class="d-flex align-items-center mb-3">
                            <div class="flex-shrink-0">
                                <span style="font-size: 2.5rem;">🏢</span>
                            </div>
                            <div class="flex-grow-1 ms-3">
                                <h5 class="card-title mb-0">Theater & Halls</h5>
                            </div>
                        </div>
                        <p class="card-text">Manage theater locations and hall configurations. Set up venues and screening rooms.</p>
                        <ul class="list-unstyled small text-muted">
                            <li>✓ Theater locations</li>
                            <li>✓ Hall capacity & type</li>
                            <li>✓ Hall status (Active/Inactive/Maintenance)</li>
                        </ul>
                    </div>
                    <div class="card-footer bg-transparent">
                        <a href="TheaterHallDetails.aspx" class="btn btn-success w-100">
                            <i class="bi bi-building"></i> Manage Theaters
                        </a>
                    </div>
                </div>
            </div>

            <!-- Movie Management Card -->
            <div class="col-md-6 col-lg-4 mb-4">
                <div class="card h-100 shadow-sm">
                    <div class="card-body">
                        <div class="d-flex align-items-center mb-3">
                            <div class="flex-shrink-0">
                                <span style="font-size: 2.5rem;">🎥</span>
                            </div>
                            <div class="flex-grow-1 ms-3">
                                <h5 class="card-title mb-0">Movie Management</h5>
                            </div>
                        </div>
                        <p class="card-text">Manage movie catalog with details, images, and metadata. Add new releases and updates.</p>
                        <ul class="list-unstyled small text-muted">
                            <li>✓ Movie information & images</li>
                            <li>✓ Genre & language</li>
                            <li>✓ Release dates & duration</li>
                        </ul>
                    </div>
                    <div class="card-footer bg-transparent">
                        <a href="MovieDetails.aspx" class="btn btn-danger w-100">
                            <i class="bi bi-film"></i> Manage Movies
                        </a>
                    </div>
                </div>
            </div>

            <!-- Showtime Management Card -->
            <div class="col-md-6 col-lg-4 mb-4">
                <div class="card h-100 shadow-sm">
                    <div class="card-body">
                        <div class="d-flex align-items-center mb-3">
                            <div class="flex-shrink-0">
                                <span style="font-size: 2.5rem;">🕐</span>
                            </div>
                            <div class="flex-grow-1 ms-3">
                                <h5 class="card-title mb-0">Showtime Schedule</h5>
                            </div>
                        </div>
                        <p class="card-text">Schedule movie showtimes and manage screening schedules. Set pricing and availability.</p>
                        <ul class="list-unstyled small text-muted">
                            <li>✓ Show scheduling</li>
                            <li>✓ Dynamic pricing</li>
                            <li>✓ Holiday pricing</li>
                        </ul>
                    </div>
                    <div class="card-footer bg-transparent">
                        <a href="ShowtimeDetails.aspx" class="btn btn-warning w-100">
                            <i class="bi bi-clock-history"></i> Manage Showtimes
                        </a>
                    </div>
                </div>
            </div>

            <!-- Ticket Management Card -->
            <div class="col-md-6 col-lg-4 mb-4">
                <div class="card h-100 shadow-sm">
                    <div class="card-body">
                        <div class="d-flex align-items-center mb-3">
                            <div class="flex-shrink-0">
                                <span style="font-size: 2.5rem;">🎫</span>
                            </div>
                            <div class="flex-grow-1 ms-3">
                                <h5 class="card-title mb-0">Ticket Management</h5>
                            </div>
                        </div>
                        <p class="card-text">Process ticket bookings, manage seat assignments, and track sales. View booking history.</p>
                        <ul class="list-unstyled small text-muted">
                            <li>✓ Ticket booking</li>
                            <li>✓ Seat assignment</li>
                            <li>✓ Booking history</li>
                        </ul>
                    </div>
                    <div class="card-footer bg-transparent">
                        <a href="TicketDetails.aspx" class="btn btn-info w-100">
                            <i class="bi bi-ticket-perforated"></i> Manage Tickets
                        </a>
                    </div>
                </div>
            </div>

            <!-- User Ticket Report Card -->
            <div class="col-md-6 col-lg-4 mb-4">
                <div class="card h-100 shadow-sm border-success">
                    <div class="card-body">
                        <div class="d-flex align-items-center mb-3">
                            <div class="flex-shrink-0">
                                <span style="font-size: 2.5rem;">📋</span>
                            </div>
                            <div class="flex-grow-1 ms-3">
                                <h5 class="card-title mb-0">User Ticket Report</h5>
                            </div>
                        </div>
                        <p class="card-text">View all tickets purchased by a user in the last 6 months with complete details.</p>
                        <ul class="list-unstyled small text-muted">
                            <li>✓ User-based filtering</li>
                            <li>✓ 6-month history</li>
                            <li>✓ Paid bookings only</li>
                        </ul>
                    </div>
                    <div class="card-footer bg-transparent">
                        <a href="../ComplexForms/UserTicketReport.aspx" class="btn btn-success w-100">
                            <i class="bi bi-file-earmark-text"></i> View Report
                        </a>
                    </div>
                </div>
            </div>

            <!-- Theater City Hall Movie Report Card -->
            <div class="col-md-6 col-lg-4 mb-4">
                <div class="card h-100 shadow-sm border-info">
                    <div class="card-body">
                        <div class="d-flex align-items-center mb-3">
                            <div class="flex-shrink-0">
                                <span style="font-size: 2.5rem;">🎬</span>
                            </div>
                            <div class="flex-grow-1 ms-3">
                                <h5 class="card-title mb-0">Hall Movie Report</h5>
                            </div>
                        </div>
                        <p class="card-text">View all movies and showtimes scheduled in a specific theater hall.</p>
                        <ul class="list-unstyled small text-muted">
                            <li>✓ Hall-based filtering</li>
                            <li>✓ Complete showtime details</li>
                            <li>✓ Pricing information</li>
                        </ul>
                    </div>
                    <div class="card-footer bg-transparent">
                        <a href="../ComplexForms/TheaterCityHallMovieReport.aspx" class="btn btn-info w-100">
                            <i class="bi bi-file-earmark-text"></i> View Report
                        </a>
                    </div>
                </div>
            </div>

            <!-- Movie Occupancy Report Card -->
            <div class="col-md-6 col-lg-4 mb-4">
                <div class="card h-100 shadow-sm border-warning">
                    <div class="card-body">
                        <div class="d-flex align-items-center mb-3">
                            <div class="flex-shrink-0">
                                <span style="font-size: 2.5rem;">📊</span>
                            </div>
                            <div class="flex-grow-1 ms-3">
                                <h5 class="card-title mb-0">Occupancy Report</h5>
                            </div>
                        </div>
                        <p class="card-text">View top 3 halls with highest seat occupancy percentage for a selected movie.</p>
                        <ul class="list-unstyled small text-muted">
                            <li>✓ Movie-based filtering</li>
                            <li>✓ Occupancy percentage</li>
                            <li>✓ Top 3 halls ranking</li>
                        </ul>
                    </div>
                    <div class="card-footer bg-transparent">
                        <a href="../ComplexForms/MovieOccupancyReport.aspx" class="btn btn-warning w-100">
                            <i class="bi bi-file-earmark-text"></i> View Report
                        </a>
                    </div>
                </div>
            </div>

            <!-- Database Connection Status Card -->
            <div class="col-md-6 col-lg-4 mb-4">
                <div class="card h-100 shadow-sm border-secondary">
                    <div class="card-body">
                        <div class="d-flex align-items-center mb-3">
                            <div class="flex-shrink-0">
                                <span style="font-size: 2.5rem;">💾</span>
                            </div>
                            <div class="flex-grow-1 ms-3">
                                <h5 class="card-title mb-0">System Status</h5>
                            </div>
                        </div>
                        <p class="card-text">Oracle Database Connection Status</p>
                        <asp:Label ID="lblConnectionStatus" runat="server" CssClass="badge fs-6"></asp:Label>
                        <div class="mt-3 small text-muted">
                            <strong>Server:</strong> 10.211.55.2:1521<br />
                            <strong>Database:</strong> ORCLPDB1<br />
                            <strong>User:</strong> kumaricinemas
                        </div>
                    </div>
                </div>
            </div>
        </div>

        <!-- Quick Stats Section -->
        <div class="row mt-4">
            <div class="col-12">
                <div class="card shadow-sm">
                    <div class="card-header bg-dark text-white">
                        <h5 class="mb-0">📊 Quick Statistics</h5>
                    </div>
                    <div class="card-body">
                        <div class="row text-center">
                            <div class="col-md-2 col-6 mb-3">
                                <h3 class="text-primary"><asp:Label ID="lblUserCount" runat="server" Text="0"></asp:Label></h3>
                                <small class="text-muted">Total Users</small>
                            </div>
                            <div class="col-md-2 col-6 mb-3">
                                <h3 class="text-success"><asp:Label ID="lblTheaterCount" runat="server" Text="0"></asp:Label></h3>
                                <small class="text-muted">Theaters</small>
                            </div>
                            <div class="col-md-2 col-6 mb-3">
                                <h3 class="text-info"><asp:Label ID="lblHallCount" runat="server" Text="0"></asp:Label></h3>
                                <small class="text-muted">Halls</small>
                            </div>
                            <div class="col-md-2 col-6 mb-3">
                                <h3 class="text-danger"><asp:Label ID="lblMovieCount" runat="server" Text="0"></asp:Label></h3>
                                <small class="text-muted">Movies</small>
                            </div>
                            <div class="col-md-2 col-6 mb-3">
                                <h3 class="text-warning"><asp:Label ID="lblShowtimeCount" runat="server" Text="0"></asp:Label></h3>
                                <small class="text-muted">Showtimes</small>
                            </div>
                            <div class="col-md-2 col-6 mb-3">
                                <h3 class="text-secondary"><asp:Label ID="lblTicketCount" runat="server" Text="0"></asp:Label></h3>
                                <small class="text-muted">Tickets</small>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>

        <!-- Footer Info -->
        <div class="row mt-5 mb-4">
            <div class="col-12 text-center text-muted">
                <hr />
                <p class="small">
                    <strong>Kumari Cinema Management System</strong> | Version 1.0.0<br />
                    Built with ASP.NET Web Forms & Oracle Database
                </p>
            </div>
        </div>
    </div>
</asp:Content>
