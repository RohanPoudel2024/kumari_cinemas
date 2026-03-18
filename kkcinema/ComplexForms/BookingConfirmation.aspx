<%@ Page Title="Booking Confirmation" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="BookingConfirmation.aspx.cs" Inherits="kkcinema.BookingConfirmation" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container mt-4">
        <div class="row">
            <div class="col-md-8 mx-auto">
                <div class="card shadow-sm">
                    <div class="card-header text-center" style="background: linear-gradient(135deg, #28a745 0%, #20c997 100%); color: white;">
                        <h3 class="mb-0">✅ Booking Confirmed!</h3>
                    </div>
                    <div class="card-body">
                        <div class="alert alert-success mb-4">
                            <h5>Your booking has been successfully registered</h5>
                            <p>A confirmation email will be sent to you shortly.</p>
                        </div>

                        <!-- Booking Details -->
                        <h5 style="font-weight: bold; margin-bottom: 20px;">Booking Details</h5>
                        <div class="row mb-4">
                            <div class="col-md-6 mb-3">
                                <div class="card bg-light">
                                    <div class="card-body">
                                        <p><strong>Booking ID:</strong> <asp:Label ID="lblBookingId" runat="server"></asp:Label></p>
                                        <p><strong>User:</strong> <asp:Label ID="lblUser" runat="server"></asp:Label></p>
                                        <p><strong>Booking Date:</strong> <asp:Label ID="lblBookingDate" runat="server"></asp:Label></p>
                                        <p><strong>Status:</strong> <span class="badge bg-warning"><asp:Label ID="lblStatus" runat="server"></asp:Label></span></p>
                                    </div>
                                </div>
                            </div>
                            <div class="col-md-6 mb-3">
                                <div class="card bg-light">
                                    <div class="card-body">
                                        <p><strong>Movie:</strong> <asp:Label ID="lblMovie" runat="server"></asp:Label></p>
                                        <p><strong>Theater:</strong> <asp:Label ID="lblTheater" runat="server"></asp:Label></p>
                                        <p><strong>Hall:</strong> <asp:Label ID="lblHall" runat="server"></asp:Label></p>
                                        <p><strong>Show Date & Time:</strong> <asp:Label ID="lblShowDateTime" runat="server"></asp:Label></p>
                                    </div>
                                </div>
                            </div>
                        </div>

                        <!-- Tickets -->
                        <h5 style="font-weight: bold; margin-bottom: 15px;">Tickets Summary</h5>
                        <div class="card mb-4">
                            <div class="card-body">
                                <div style="overflow-x: auto;">
                                    <asp:GridView ID="gvTickets" runat="server" CssClass="table table-sm"
                                        AutoGenerateColumns="false" GridLines="None">
                                        <Columns>
                                            <asp:BoundField DataField="ticket_id" HeaderText="Ticket ID" />
                                            <asp:BoundField DataField="seat_no" HeaderText="Seat" />
                                            <asp:BoundField DataField="total_amount" HeaderText="Amount" DataFormatString="{0:C2}" />
                                        </Columns>
                                    </asp:GridView>
                                </div>
                                <hr>
                                <div class="text-end">
                                    <h5><strong>Total Amount: <asp:Label ID="lblTotalAmount" runat="server" style="color: #28a745;"></asp:Label></strong></h5>
                                </div>
                            </div>
                        </div>

                        <!-- Important Info -->
                        <div class="alert alert-warning" role="alert">
                            <h6 class="alert-heading">⏰ Important Information</h6>
                            <ul class="mb-0 small">
                                <li>Your booking status is currently <strong>BOOKED</strong></li>
                                <li>To confirm your booking, please proceed to payment within <strong>1 hour</strong></li>
                                <li>If payment is not completed within 1 hour, your reservation will be automatically cancelled</li>
                                <li>Your booking ID is: <strong><asp:Label ID="lblBookingIdWarning" runat="server"></asp:Label></strong></li>
                            </ul>
                        </div>

                        <!-- Action Buttons -->
                        <div class="row mt-4">
                            <div class="col-md-6 mb-2">
                                <a href="BrowseMovies.aspx" class="btn btn-secondary w-100">Browse More Movies</a>
                            </div>
                            <div class="col-md-6 mb-2">
                                <a href="AdminDashboard.aspx" class="btn btn-primary w-100">View Dashboard</a>
                            </div>
                        </div>
                    </div>
                </div>

                <!-- Print Option -->
                <div class="text-center mt-3">
                    <button onclick="window.print()" class="btn btn-outline-secondary">
                        🖨️ Print Confirmation
                    </button>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
