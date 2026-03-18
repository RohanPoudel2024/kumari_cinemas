<%@ Page Title="User Ticket Report (Last 6 Months)" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="UserTicketReport.aspx.cs" Inherits="kkcinema.UserTicketReport" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container mt-4">
        <h2>User Ticket Report (Last 6 Months)</h2>
        <hr />

        <!-- Filter Section -->
        <div class="card mb-4">
            <div class="card-header">
                <h5>Filter Options</h5>
            </div>
            <div class="card-body">
                <div class="row">
                    <div class="col-md-8">
                        <div class="mb-3">
                            <label class="form-label">Select User: <span class="text-danger">*</span></label>
                            <asp:DropDownList ID="ddlUser" runat="server" CssClass="form-select">
                                <asp:ListItem Text="-- Select User --" Value="0"></asp:ListItem>
                            </asp:DropDownList>
                        </div>
                    </div>
                    <div class="col-md-4">
                        <div class="mb-3">
                            <label class="form-label">&nbsp;</label>
                            <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="btn btn-primary w-100" OnClick="btnSearch_Click" />
                        </div>
                    </div>
                </div>
            </div>
        </div>

        <!-- Results Section -->
        <asp:Panel ID="pnlResults" runat="server" Visible="false">
            <div class="card">
                <div class="card-header">
                    <h5>Report Results</h5>
                </div>
                <div class="card-body">
                    <asp:Label ID="lblResultCount" runat="server" CssClass="mb-3 d-block text-muted"></asp:Label>
                    <div style="overflow-x: auto;">
                        <asp:GridView ID="gvUserTickets" runat="server" CssClass="table table-striped table-hover"
                            AutoGenerateColumns="false" GridLines="None">
                            <Columns>
                                <asp:BoundField DataField="user_id" HeaderText="User ID" ItemStyle-Width="80px" />
                                <asp:BoundField DataField="username" HeaderText="Username" ItemStyle-Width="120px" />
                                <asp:BoundField DataField="email" HeaderText="Email" ItemStyle-Width="180px" />
                                <asp:BoundField DataField="phone" HeaderText="Phone" ItemStyle-Width="120px" />
                                <asp:BoundField DataField="booking_id" HeaderText="Booking ID" ItemStyle-Width="100px" />
                                <asp:BoundField DataField="booking_date" HeaderText="Booking Date" DataFormatString="{0:yyyy-MM-dd}" ItemStyle-Width="100px" />
                                <asp:BoundField DataField="booking_status" HeaderText="Status" ItemStyle-Width="80px" />
                                <asp:BoundField DataField="ticket_id" HeaderText="Ticket ID" ItemStyle-Width="80px" />
                                <asp:BoundField DataField="seat_no" HeaderText="Seat No" ItemStyle-Width="80px" />
                                <asp:BoundField DataField="booking_time" HeaderText="Booking Time" DataFormatString="{0:yyyy-MM-dd HH:mm}" ItemStyle-Width="140px" />
                                <asp:BoundField DataField="total_amount" HeaderText="Amount" DataFormatString="{0:C2}" ItemStyle-Width="100px" />
                                <asp:BoundField DataField="show_date" HeaderText="Show Date" DataFormatString="{0:yyyy-MM-dd}" ItemStyle-Width="100px" />
                                <asp:BoundField DataField="show_time" HeaderText="Show Time" ItemStyle-Width="80px" />
                                <asp:BoundField DataField="ticket_price" HeaderText="Ticket Price" DataFormatString="{0:C2}" ItemStyle-Width="100px" />
                                <asp:BoundField DataField="movie_title" HeaderText="Movie Title" ItemStyle-Width="180px" />
                                <asp:BoundField DataField="hall_name" HeaderText="Hall Name" ItemStyle-Width="120px" />
                                <asp:BoundField DataField="theater_city" HeaderText="Theater City" ItemStyle-Width="120px" />
                            </Columns>
                            <EmptyDataTemplate>
                                <div class="alert alert-info">No tickets found for the selected user in the last 6 months.</div>
                            </EmptyDataTemplate>
                        </asp:GridView>
                    </div>
                </div>
            </div>
        </asp:Panel>

        <!-- No Selection Message -->
        <asp:Panel ID="pnlNoSelection" runat="server" Visible="true">
            <div class="alert alert-info" role="alert">
                <strong>Select a user and click Search</strong> to view their tickets purchased in the last 6 months.
            </div>
        </asp:Panel>

        <!-- Error Message -->
        <asp:Label ID="lblError" runat="server" CssClass="alert alert-danger d-block" Visible="false"></asp:Label>
    </div>
</asp:Content>
