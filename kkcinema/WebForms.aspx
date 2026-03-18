<%@ Page Title="Web Forms Index - Kumari Cinemas" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="WebForms.aspx.cs" Inherits="kkcinema.WebForms" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
<div class="container py-5">

    <div class="text-center mb-5">
        <h1 class="section-title"><i class="bi bi-layout-text-window-reverse me-2"></i>Web <span>Forms</span></h1>
        <div class="divider-gold mx-auto"></div>
        <p class="section-sub">All application forms organised by complexity level</p>
    </div>

    <!-- ── BASIC FORMS ── -->
    <section class="mb-5">
        <div class="d-flex align-items-center mb-3">
            <i class="bi bi-arrow-right-circle-fill me-2" style="font-size:1.4rem;color:var(--gold);"></i>
            <h2 style="font-size:1.4rem;font-weight:700;color:#fff;margin:0;">
                Basic <span style="color:var(--gold);">CRUD Forms</span>
            </h2>
            <span class="badge badge-gold ms-3" style="font-size:.75rem;">BasicForms/</span>
        </div>
        <p style="color:#888;margin-bottom:20px;">Simple data-management forms for each database entity.</p>

        <div class="row g-3">

            <div class="col-sm-6 col-md-4">
                <div class="ck-card p-4 h-100 d-flex flex-column">
                    <i class="bi bi-people-fill mb-3" style="font-size:2rem;color:var(--gold);"></i>
                    <h5 style="color:#fff;font-weight:700;">User Management</h5>
                    <p style="color:#888;font-size:.88rem;">Create, update and delete user accounts. Manage roles and contact details.</p>
                    <a href="~/BasicForms/UserDetails.aspx" runat="server" class="btn btn-gold btn-sm mt-auto">Open Form</a>
                </div>
            </div>

            <div class="col-sm-6 col-md-4">
                <div class="ck-card p-4 h-100 d-flex flex-column">
                    <i class="bi bi-building mb-3" style="font-size:2rem;color:var(--gold);"></i>
                    <h5 style="color:#fff;font-weight:700;">Theater &amp; Hall Management</h5>
                    <p style="color:#888;font-size:.88rem;">Manage theater locations and cinema hall configurations including seating capacity.</p>
                    <a href="~/BasicForms/TheaterHallDetails.aspx" runat="server" class="btn btn-gold btn-sm mt-auto">Open Form</a>
                </div>
            </div>

            <div class="col-sm-6 col-md-4">
                <div class="ck-card p-4 h-100 d-flex flex-column">
                    <i class="bi bi-film mb-3" style="font-size:2rem;color:var(--gold);"></i>
                    <h5 style="color:#fff;font-weight:700;">Movie Management</h5>
                    <p style="color:#888;font-size:.88rem;">Add, edit and remove movies from the catalog with title, genre, duration and description.</p>
                    <a href="~/BasicForms/MovieDetails.aspx" runat="server" class="btn btn-gold btn-sm mt-auto">Open Form</a>
                </div>
            </div>

            <div class="col-sm-6 col-md-4">
                <div class="ck-card p-4 h-100 d-flex flex-column">
                    <i class="bi bi-clock-fill mb-3" style="font-size:2rem;color:var(--gold);"></i>
                    <h5 style="color:#fff;font-weight:700;">Showtime Management</h5>
                    <p style="color:#888;font-size:.88rem;">Schedule movie showtimes per hall and manage screening availability and pricing.</p>
                    <a href="~/BasicForms/ShowtimeDetails.aspx" runat="server" class="btn btn-gold btn-sm mt-auto">Open Form</a>
                </div>
            </div>

            <div class="col-sm-6 col-md-4">
                <div class="ck-card p-4 h-100 d-flex flex-column">
                    <i class="bi bi-journal-text mb-3" style="font-size:2rem;color:var(--gold);"></i>
                    <h5 style="color:#fff;font-weight:700;">Booking Management</h5>
                    <p style="color:#888;font-size:.88rem;">View and manage all customer bookings, payment status and booking metadata.</p>
                    <a href="~/BasicForms/BookingDetails.aspx" runat="server" class="btn btn-gold btn-sm mt-auto">Open Form</a>
                </div>
            </div>

            <div class="col-sm-6 col-md-4">
                <div class="ck-card p-4 h-100 d-flex flex-column">
                    <i class="bi bi-ticket-perforated-fill mb-3" style="font-size:2rem;color:var(--gold);"></i>
                    <h5 style="color:#fff;font-weight:700;">Ticket Management</h5>
                    <p style="color:#888;font-size:.88rem;">Process and manage issued tickets linked to bookings, including seat and type details.</p>
                    <a href="~/BasicForms/TicketDetails.aspx" runat="server" class="btn btn-gold btn-sm mt-auto">Open Form</a>
                </div>
            </div>

        </div>
    </section>

    <!-- ── COMPLEX FORMS ── -->
    <section class="mb-5">
        <div class="d-flex align-items-center mb-3">
            <i class="bi bi-star-fill me-2" style="font-size:1.4rem;color:var(--gold);"></i>
            <h2 style="font-size:1.4rem;font-weight:700;color:#fff;margin:0;">
                Complex <span style="color:var(--gold);">Feature Forms</span>
            </h2>
            <span class="badge badge-gold ms-3" style="font-size:.75rem;">ComplexForms/</span>
        </div>
        <p style="color:#888;margin-bottom:20px;">Multi-step workflows, reports and feature-rich pages with business logic.</p>

        <div class="row g-3">

            <div class="col-sm-6 col-md-4">
                <div class="ck-card p-4 h-100 d-flex flex-column" style="border-left: 3px solid var(--gold);">
                    <i class="bi bi-bar-chart-fill mb-3" style="font-size:2rem;color:var(--gold);"></i>
                    <h5 style="color:#fff;font-weight:700;">User Ticket Report</h5>
                    <p style="color:#888;font-size:.88rem;">6-month ticket history per user via a complex 7-table JOIN with paid-booking filter.</p>
                    <a href="~/ComplexForms/UserTicketReport.aspx" runat="server" class="btn btn-outline-gold btn-sm mt-auto">View Report</a>
                </div>
            </div>

            <div class="col-sm-6 col-md-4">
                <div class="ck-card p-4 h-100 d-flex flex-column" style="border-left: 3px solid var(--gold);">
                    <i class="bi bi-camera-video-fill mb-3" style="font-size:2rem;color:var(--gold);"></i>
                    <h5 style="color:#fff;font-weight:700;">Hall Movie Report</h5>
                    <p style="color:#888;font-size:.88rem;">All movies and showtimes scheduled in a specific hall, with city and pricing data.</p>
                    <a href="~/ComplexForms/TheaterCityHallMovieReport.aspx" runat="server" class="btn btn-outline-gold btn-sm mt-auto">View Report</a>
                </div>
            </div>

            <div class="col-sm-6 col-md-4">
                <div class="ck-card p-4 h-100 d-flex flex-column" style="border-left: 3px solid var(--gold);">
                    <i class="bi bi-graph-up-arrow mb-3" style="font-size:2rem;color:var(--gold);"></i>
                    <h5 style="color:#fff;font-weight:700;">Hall Occupancy Report</h5>
                    <p style="color:#888;font-size:.88rem;">Top 3 halls by seat occupancy % for a chosen movie — ranked aggregate query.</p>
                    <a href="~/ComplexForms/MovieOccupancyReport.aspx" runat="server" class="btn btn-outline-gold btn-sm mt-auto">View Report</a>
                </div>
            </div>

        </div>
    </section>

</div>
</asp:Content>
