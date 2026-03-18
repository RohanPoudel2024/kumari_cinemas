<%@ Page Title="Ticket Management" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="TicketDetails.aspx.cs" Inherits="kkcinema.TicketDetails" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container mt-4">
        <h2>Ticket Management</h2>
        <p class="text-muted">Create a booking first if it does not appear in the booking dropdown. <a href="BookingDetails.aspx">Go to Booking Management</a>.</p>
        <hr />

        <!-- Input Form -->
        <div class="card mb-4">
            <div class="card-header">
                <h4>Ticket Information</h4>
            </div>
            <div class="card-body">
                <div class="row">
                    <div class="col-md-3">
                        <div class="mb-3">
                            <label class="form-label">Ticket ID:</label>
                            <asp:TextBox ID="txtTicketId" runat="server" CssClass="form-control" ReadOnly="true"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-3">
                        <div class="mb-3">
                            <label class="form-label">Booking: <span class="text-danger">*</span></label>
                            <asp:DropDownList ID="ddlBooking" runat="server" CssClass="form-select">
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="rfvBooking" runat="server" 
                                ControlToValidate="ddlBooking" 
                                InitialValue="0"
                                ErrorMessage="Booking is required" 
                                CssClass="text-danger" 
                                Display="Dynamic"></asp:RequiredFieldValidator>
                        </div>
                    </div>
                    <div class="col-md-3">
                        <div class="mb-3">
                            <label class="form-label">Showtime: <span class="text-danger">*</span></label>
                            <asp:DropDownList ID="ddlShowtime" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="ddlShowtime_SelectedIndexChanged">
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="rfvShowtime" runat="server" 
                                ControlToValidate="ddlShowtime" 
                                InitialValue="0"
                                ErrorMessage="Showtime is required" 
                                CssClass="text-danger" 
                                Display="Dynamic"></asp:RequiredFieldValidator>
                        </div>
                    </div>
                    <div class="col-md-3">
                        <div class="mb-3">
                            <label class="form-label">Seat Number: <span class="text-danger">*</span></label>
                            <asp:TextBox ID="txtSeatNo" runat="server" CssClass="form-control" placeholder="e.g., A1, B5"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvSeatNo" runat="server" 
                                ControlToValidate="txtSeatNo" 
                                ErrorMessage="Seat Number is required" 
                                CssClass="text-danger" 
                                Display="Dynamic"></asp:RequiredFieldValidator>
                        </div>
                    </div>
                </div>
                
                <div class="row">
                    <div class="col-md-4">
                        <div class="mb-3">
                            <label class="form-label">Booking Time: <span class="text-danger">*</span></label>
                            <asp:TextBox ID="txtBookingTime" runat="server" CssClass="form-control" TextMode="DateTimeLocal"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvBookingTime" runat="server" 
                                ControlToValidate="txtBookingTime" 
                                ErrorMessage="Booking Time is required" 
                                CssClass="text-danger" 
                                Display="Dynamic"></asp:RequiredFieldValidator>
                        </div>
                    </div>
                    <div class="col-md-4">
                        <div class="mb-3">
                            <label class="form-label">Total Amount: <span class="text-danger">*</span></label>
                            <asp:TextBox ID="txtTotalAmount" runat="server" CssClass="form-control" TextMode="Number" step="0.01"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvTotalAmount" runat="server" 
                                ControlToValidate="txtTotalAmount" 
                                ErrorMessage="Total Amount is required" 
                                CssClass="text-danger" 
                                Display="Dynamic"></asp:RequiredFieldValidator>
                        </div>
                    </div>
                </div>
                
                <div class="mt-3">
                    <asp:Button ID="btnInsert" runat="server" Text="Insert" CssClass="btn btn-primary" OnClick="btnInsert_Click" />
                    <asp:Button ID="btnUpdate" runat="server" Text="Update" CssClass="btn btn-warning" OnClick="btnUpdate_Click" />
                    <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="btn btn-secondary" OnClick="btnClear_Click" CausesValidation="false" />
                </div>
                
                <asp:Label ID="lblMessage" runat="server" CssClass="mt-3 d-block"></asp:Label>
            </div>
        </div>

        <!-- GridView -->
        <div class="card">
            <div class="card-header">
                <h4>Ticket List</h4>
            </div>
            <div class="card-body">
                <div class="row g-2 align-items-end mb-3">
                    <div class="col-md-5">
                        <label class="form-label">Filter by Showtime:</label>
                        <asp:DropDownList ID="ddlShowtimeFilter" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="ddlShowtimeFilter_SelectedIndexChanged"></asp:DropDownList>
                    </div>
                    <div class="col-md-2">
                        <asp:Button ID="btnResetShowtimeFilter" runat="server" Text="Reset Filter" CssClass="btn btn-outline-light w-100" OnClick="btnResetShowtimeFilter_Click" CausesValidation="false" />
                    </div>
                </div>

                <asp:GridView ID="gvTickets" runat="server" 
                    CssClass="table table-striped table-bordered" 
                    AutoGenerateColumns="False" 
                    OnRowCommand="gvTickets_RowCommand"
                    DataKeyNames="TICKET_ID"
                    AllowPaging="True"
                    PageSize="10"
                    OnPageIndexChanging="gvTickets_PageIndexChanging">
                    <Columns>
                        <asp:BoundField DataField="TICKET_ID" HeaderText="ID" ReadOnly="True" />
                        <asp:BoundField DataField="BOOKING_ID" HeaderText="Booking ID" />
                        <asp:BoundField DataField="USERNAME" HeaderText="User" />
                        <asp:BoundField DataField="MOVIE_TITLE" HeaderText="Movie" />
                        <asp:BoundField DataField="HALL_INFO" HeaderText="Hall" />
                        <asp:BoundField DataField="SHOW_DATE" HeaderText="Show Date" DataFormatString="{0:dd-MMM-yyyy}" />
                        <asp:BoundField DataField="SHOW_TIME" HeaderText="Show Time" />
                        <asp:BoundField DataField="SEAT_NO" HeaderText="Seat" />
                        <asp:BoundField DataField="BOOKING_TIME" HeaderText="Booked At" DataFormatString="{0:dd-MMM-yyyy HH:mm}" />
                        <asp:BoundField DataField="TOTAL_AMOUNT" HeaderText="Amount" DataFormatString="{0:C}" />
                        <asp:TemplateField HeaderText="Actions">
                            <ItemTemplate>
                                <asp:Button ID="btnEdit" runat="server" 
                                    Text="Edit" 
                                    CommandName="EditTicket" 
                                    CommandArgument='<%# Eval("TICKET_ID") %>' 
                                    CssClass="btn btn-sm btn-info" 
                                    CausesValidation="false" />
                                <asp:Button ID="btnDelete" runat="server" 
                                    Text="Delete" 
                                    CommandName="DeleteTicket" 
                                    CommandArgument='<%# Eval("TICKET_ID") %>' 
                                    CssClass="btn btn-sm btn-danger" 
                                    OnClientClick="return confirm('Are you sure you want to delete this ticket?');" 
                                    CausesValidation="false" />
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                    <PagerStyle CssClass="pagination-ys" />
                </asp:GridView>
            </div>
        </div>
    </div>
</asp:Content>
