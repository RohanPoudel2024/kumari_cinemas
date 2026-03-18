<%@ Page Title="Complete Your Booking" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="BookingTicket.aspx.cs" Inherits="kkcinema.BookingTicket" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container mt-4">
        <div class="row">
            <div class="col-md-8 mx-auto">
                <div class="card shadow-sm">
                    <div class="card-header" style="background: linear-gradient(135deg, #667eea 0%, #764ba2 100%); color: white;">
                        <h4 class="mb-0">🎫 Complete Your Ticket Booking</h4>
                    </div>
                    <div class="card-body">
                        <!-- Showtime Info -->
                        <div class="alert alert-info mb-4">
                            <h5>Booking Details</h5>
                            <div class="row">
                                <div class="col-md-6">
                                    <p><strong>Movie:</strong> <asp:Label ID="lblMovie" runat="server"></asp:Label></p>
                                    <p><strong>Theater:</strong> <asp:Label ID="lblTheater" runat="server"></asp:Label></p>
                                    <p><strong>Hall:</strong> <asp:Label ID="lblHall" runat="server"></asp:Label></p>
                                </div>
                                <div class="col-md-6">
                                    <p><strong>Show Date:</strong> <asp:Label ID="lblShowDate" runat="server"></asp:Label></p>
                                    <p><strong>Show Time:</strong> <asp:Label ID="lblShowTime" runat="server"></asp:Label></p>
                                    <p><strong>Price per Ticket:</strong> <asp:Label ID="lblPrice" runat="server"></asp:Label></p>
                                </div>
                            </div>
                        </div>

                        <!-- Booking Form -->
                        <div class="row mb-4">
                            <div class="col-md-6 mb-3">
                                <label class="form-label"><strong>Select User:</strong> <span class="text-danger">*</span></label>
                                <asp:DropDownList ID="ddlUser" runat="server" CssClass="form-select">
                                    <asp:ListItem Text="-- Select User --" Value="0"></asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="col-md-6 mb-3">
                                <label class="form-label"><strong>Number of Tickets:</strong> <span class="text-danger">*</span></label>
                                <asp:TextBox ID="txtNoOfTickets" runat="server" CssClass="form-control" TextMode="Number" Min="1" Max="10" Text="1" OnTextChanged="txtNoOfTickets_TextChanged" AutoPostBack="true"></asp:TextBox>
                            </div>
                        </div>

                        <!-- Seats Section -->
                        <div class="mb-4">
                            <label class="form-label"><strong>Select Seats:</strong> <span class="text-danger">*</span></label>
                            <asp:Panel ID="pnlSeats" runat="server">
                                <p class="text-muted small">Seat availability will be shown here</p>
                            </asp:Panel>
                        </div>

                        <!-- Total Cost -->
                        <div class="card bg-light mb-4">
                            <div class="card-body">
                                <div class="row">
                                    <div class="col-md-6">
                                        <p><strong>Subtotal:</strong> <asp:Label ID="lblSubtotal" runat="server" Text="0.00"></asp:Label></p>
                                        <p><strong>Tax (13%):</strong> <asp:Label ID="lblTax" runat="server" Text="0.00"></asp:Label></p>
                                    </div>
                                    <div class="col-md-6">
                                        <h5><strong>Total Amount:</strong> <asp:Label ID="lblTotal" runat="server" Text="0.00" style="color: #28a745;"></asp:Label></h5>
                                    </div>
                                </div>
                            </div>
                        </div>

                        <!-- Buttons -->
                        <div class="row">
                            <div class="col-md-6">
                                <a href="BrowseMovies.aspx" class="btn btn-secondary w-100">Cancel</a>
                            </div>
                            <div class="col-md-6">
                                <asp:Button ID="btnConfirmBooking" runat="server" Text="Proceed to Payment" CssClass="btn btn-primary w-100" OnClick="btnConfirmBooking_Click" />
                            </div>
                        </div>
                    </div>
                </div>

                <div class="alert alert-warning mt-4 small">
                    <strong>Note:</strong> If payment is not completed within 1 hour, the reservation will be automatically cancelled and the seat will be released.
                </div>
            </div>
        </div>
    </div>
</asp:Content>
