<%@ Page Title="Admin Dashboard - Kumari Cinemas" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="AdminDashboard.aspx.cs" Inherits="kkcinema.AdminDashboard" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container-fluid mt-4">
        <div class="d-flex justify-content-between align-items-center mb-4">
            <h2 style="font-weight: bold; margin: 0;">Admin Dashboard</h2>
            <asp:Label ID="lblConnectionStatus" runat="server" CssClass="badge fs-6"></asp:Label>
        </div>

        <!-- Statistics Row -->
        <div class="row mb-4">
            <div class="col-md-3 mb-3">
                <div class="card shadow-sm" style="border-left: 5px solid #007bff;">
                    <div class="card-body">
                        <h6 class="text-muted">Total Users</h6>
                        <h3 class="text-primary"><asp:Label ID="lblUserCount" runat="server" Text="0"></asp:Label></h3>
                    </div>
                </div>
            </div>
            <div class="col-md-3 mb-3">
                <div class="card shadow-sm" style="border-left: 5px solid #28a745;">
                    <div class="card-body">
                        <h6 class="text-muted">Theater Halls</h6>
                        <h3 class="text-success"><asp:Label ID="lblHallCount" runat="server" Text="0"></asp:Label></h3>
                    </div>
                </div>
            </div>
            <div class="col-md-3 mb-3">
                <div class="card shadow-sm" style="border-left: 5px solid #dc3545;">
                    <div class="card-body">
                        <h6 class="text-muted">Active Movies</h6>
                        <h3 class="text-danger"><asp:Label ID="lblMovieCount" runat="server" Text="0"></asp:Label></h3>
                    </div>
                </div>
            </div>
            <div class="col-md-3 mb-3">
                <div class="card shadow-sm" style="border-left: 5px solid #ffc107;">
                    <div class="card-body">
                        <h6 class="text-muted">Bookings (This Month)</h6>
                        <h3 class="text-warning"><asp:Label ID="lblBookingCount" runat="server" Text="0"></asp:Label></h3>
                    </div>
                </div>
            </div>
        </div>

        <!-- System Info -->
        <div class="row mt-2">
            <div class="col-12">
                <div class="card" style="background:#1a1a1a;border:1px solid #333;">
                    <div class="card-body">
                        <h5 class="card-title">System Information</h5>
                        <div class="row mt-3">
                            <div class="col-md-6">
                                <p><strong>Database:</strong> Oracle ORCLPDB1</p>
                                <p><strong>Server:</strong> 192.168.18.244:1521</p>
                                <p><strong>User:</strong> kumaricinemas</p>
                            </div>
                            <div class="col-md-6">
                                <p><strong>Connection Status:</strong> <asp:Label ID="lblConnectionStatusDetail" runat="server" CssClass="badge bg-light text-dark"></asp:Label></p>
                                <p><strong>Last Refresh:</strong> <asp:Label ID="lblLastRefresh" runat="server"></asp:Label></p>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
