<%@ Page Title="Booking Management" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="BookingDetails.aspx.cs" Inherits="kkcinema.BookingDetails" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container mt-4">
        <h2>Booking Management</h2>
        <hr />

        <div class="card mb-4">
            <div class="card-header">
                <h4>Booking Information</h4>
            </div>
            <div class="card-body">
                <div class="row">
                    <div class="col-md-3">
                        <div class="mb-3">
                            <label class="form-label">Booking ID:</label>
                            <asp:TextBox ID="txtBookingId" runat="server" CssClass="form-control" ReadOnly="true"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-3">
                        <div class="mb-3">
                            <label class="form-label">User: <span class="text-danger">*</span></label>
                            <asp:DropDownList ID="ddlUser" runat="server" CssClass="form-select"></asp:DropDownList>
                            <asp:RequiredFieldValidator ID="rfvUser" runat="server"
                                ControlToValidate="ddlUser"
                                InitialValue="0"
                                ErrorMessage="User is required"
                                CssClass="text-danger"
                                Display="Dynamic"></asp:RequiredFieldValidator>
                        </div>
                    </div>
                    <div class="col-md-3">
                        <div class="mb-3">
                            <label class="form-label">Booking Date: <span class="text-danger">*</span></label>
                            <asp:TextBox ID="txtBookingDate" runat="server" CssClass="form-control" TextMode="Date"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvBookingDate" runat="server"
                                ControlToValidate="txtBookingDate"
                                ErrorMessage="Booking date is required"
                                CssClass="text-danger"
                                Display="Dynamic"></asp:RequiredFieldValidator>
                        </div>
                    </div>
                    <div class="col-md-3">
                        <div class="mb-3">
                            <label class="form-label">Status: <span class="text-danger">*</span></label>
                            <asp:DropDownList ID="ddlBookingStatus" runat="server" CssClass="form-select">
                                <asp:ListItem Text="BOOKED" Value="BOOKED"></asp:ListItem>
                                <asp:ListItem Text="CANCELLED" Value="CANCELLED"></asp:ListItem>
                                <asp:ListItem Text="EXPIRED" Value="EXPIRED"></asp:ListItem>
                                <asp:ListItem Text="PAID" Value="PAID"></asp:ListItem>
                            </asp:DropDownList>
                        </div>
                    </div>
                </div>

                <div class="row">
                    <div class="col-md-4">
                        <div class="mb-3">
                            <label class="form-label">No. of Tickets: <span class="text-danger">*</span></label>
                            <asp:TextBox ID="txtNoOfTickets" runat="server" CssClass="form-control" TextMode="Number"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvNoOfTickets" runat="server"
                                ControlToValidate="txtNoOfTickets"
                                ErrorMessage="No. of tickets is required"
                                CssClass="text-danger"
                                Display="Dynamic"></asp:RequiredFieldValidator>
                        </div>
                    </div>
                    <div class="col-md-4">
                        <div class="mb-3">
                            <label class="form-label">Total Price: <span class="text-danger">*</span></label>
                            <asp:TextBox ID="txtTotalPrices" runat="server" CssClass="form-control" TextMode="Number"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvTotalPrices" runat="server"
                                ControlToValidate="txtTotalPrices"
                                ErrorMessage="Total price is required"
                                CssClass="text-danger"
                                Display="Dynamic"></asp:RequiredFieldValidator>
                        </div>
                    </div>
                    <div class="col-md-4">
                        <div class="mb-3">
                            <label class="form-label">Payment (Optional):</label>
                            <asp:DropDownList ID="ddlPayment" runat="server" CssClass="form-select"></asp:DropDownList>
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

        <div class="card">
            <div class="card-header">
                <h4>Booking List</h4>
            </div>
            <div class="card-body">
                <asp:GridView ID="gvBookings" runat="server"
                    CssClass="table table-striped table-bordered"
                    AutoGenerateColumns="False"
                    OnRowCommand="gvBookings_RowCommand"
                    OnPageIndexChanging="gvBookings_PageIndexChanging"
                    DataKeyNames="BOOKING_ID"
                    AllowPaging="True"
                    PageSize="10">
                    <Columns>
                        <asp:BoundField DataField="BOOKING_ID" HeaderText="ID" ReadOnly="True" />
                        <asp:BoundField DataField="USERNAME" HeaderText="User" />
                        <asp:BoundField DataField="BOOKING_DATE" HeaderText="Date" DataFormatString="{0:dd-MMM-yyyy}" />
                        <asp:BoundField DataField="BOOKING_STATUS" HeaderText="Status" />
                        <asp:BoundField DataField="NO_OF_TICKETS" HeaderText="Tickets" />
                        <asp:BoundField DataField="TOTAL_PRICES" HeaderText="Total" DataFormatString="{0:C}" />
                        <asp:BoundField DataField="PAYMENT_ID" HeaderText="Payment ID" NullDisplayText="-" />
                        <asp:TemplateField HeaderText="Actions">
                            <ItemTemplate>
                                <asp:Button ID="btnEdit" runat="server"
                                    Text="Edit"
                                    CommandName="EditBooking"
                                    CommandArgument='<%# Eval("BOOKING_ID") %>'
                                    CssClass="btn btn-sm btn-info"
                                    CausesValidation="false" />
                                <asp:Button ID="btnDelete" runat="server"
                                    Text="Delete"
                                    CommandName="DeleteBooking"
                                    CommandArgument='<%# Eval("BOOKING_ID") %>'
                                    CssClass="btn btn-sm btn-danger"
                                    OnClientClick="return confirm('Are you sure you want to delete this booking?');"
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
