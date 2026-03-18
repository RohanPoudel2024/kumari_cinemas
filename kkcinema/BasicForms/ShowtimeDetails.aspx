<%@ Page Title="Showtime Management" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ShowtimeDetails.aspx.cs" Inherits="kkcinema.ShowtimeDetails" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container mt-4">
        <h2>Showtime Management</h2>
        <hr />

        <!-- Input Form -->
        <div class="card mb-4">
            <div class="card-header">
                <h4>Showtime Information</h4>
            </div>
            <div class="card-body">
                <div class="row">
                    <div class="col-md-3">
                        <div class="mb-3">
                            <label class="form-label">Showtime ID:</label>
                            <asp:TextBox ID="txtShowtimeId" runat="server" CssClass="form-control" ReadOnly="true"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-3">
                        <div class="mb-3">
                            <label class="form-label">Show Date: <span class="text-danger">*</span></label>
                            <asp:TextBox ID="txtShowDate" runat="server" CssClass="form-control" TextMode="Date"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvShowDate" runat="server" 
                                ControlToValidate="txtShowDate" 
                                ErrorMessage="Show Date is required" 
                                CssClass="text-danger" 
                                Display="Dynamic"></asp:RequiredFieldValidator>
                        </div>
                    </div>
                    <div class="col-md-3">
                        <div class="mb-3">
                            <label class="form-label">Show Time: <span class="text-danger">*</span></label>
                            <asp:TextBox ID="txtShowTime" runat="server" CssClass="form-control" TextMode="Time"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvShowTime" runat="server" 
                                ControlToValidate="txtShowTime" 
                                ErrorMessage="Show Time is required" 
                                CssClass="text-danger" 
                                Display="Dynamic"></asp:RequiredFieldValidator>
                        </div>
                    </div>
                    <div class="col-md-3">
                        <div class="mb-3">
                            <label class="form-label">Ticket Price: <span class="text-danger">*</span></label>
                            <asp:TextBox ID="txtTicketPrice" runat="server" CssClass="form-control" TextMode="Number" step="0.01"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvTicketPrice" runat="server" 
                                ControlToValidate="txtTicketPrice" 
                                ErrorMessage="Ticket Price is required" 
                                CssClass="text-danger" 
                                Display="Dynamic"></asp:RequiredFieldValidator>
                        </div>
                    </div>
                </div>
                
                <div class="row">
                    <div class="col-md-4">
                        <div class="mb-3">
                            <label class="form-label">Movie: <span class="text-danger">*</span></label>
                            <asp:DropDownList ID="ddlMovie" runat="server" CssClass="form-select">
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="rfvMovie" runat="server" 
                                ControlToValidate="ddlMovie" 
                                InitialValue="0"
                                ErrorMessage="Movie is required" 
                                CssClass="text-danger" 
                                Display="Dynamic"></asp:RequiredFieldValidator>
                        </div>
                    </div>
                    <div class="col-md-4">
                        <div class="mb-3">
                            <label class="form-label">Hall: <span class="text-danger">*</span></label>
                            <asp:DropDownList ID="ddlHall" runat="server" CssClass="form-select">
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="rfvHall" runat="server" 
                                ControlToValidate="ddlHall" 
                                InitialValue="0"
                                ErrorMessage="Hall is required" 
                                CssClass="text-danger" 
                                Display="Dynamic"></asp:RequiredFieldValidator>
                        </div>
                    </div>
                    <div class="col-md-2">
                        <div class="mb-3">
                            <label class="form-label">Status: <span class="text-danger">*</span></label>
                            <asp:DropDownList ID="ddlShowStatus" runat="server" CssClass="form-select">
                                <asp:ListItem Value="SCHEDULED">SCHEDULED</asp:ListItem>
                                <asp:ListItem Value="CANCELLED">CANCELLED</asp:ListItem>
                                <asp:ListItem Value="COMPLETED">COMPLETED</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                    </div>
                    <div class="col-md-2">
                        <div class="mb-3">
                            <label class="form-label">Holiday Pricing:</label>
                            <asp:DropDownList ID="ddlHolidayPricing" runat="server" CssClass="form-select">
                            </asp:DropDownList>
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
                <h4>Showtime List</h4>
            </div>
            <div class="card-body">
                <div class="row g-2 align-items-end mb-3">
                    <div class="col-md-4">
                        <label class="form-label">Filter by Hall:</label>
                        <asp:DropDownList ID="ddlHallFilter" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="ddlHallFilter_SelectedIndexChanged"></asp:DropDownList>
                    </div>
                    <div class="col-md-2">
                        <asp:Button ID="btnResetHallFilter" runat="server" Text="Reset Filter" CssClass="btn btn-outline-light w-100" OnClick="btnResetHallFilter_Click" CausesValidation="false" />
                    </div>
                </div>

                <asp:GridView ID="gvShowtimes" runat="server" 
                    CssClass="table table-striped table-bordered" 
                    AutoGenerateColumns="False" 
                    OnRowCommand="gvShowtimes_RowCommand"
                    DataKeyNames="SHOWTIME_ID"
                    AllowPaging="True"
                    PageSize="10"
                    OnPageIndexChanging="gvShowtimes_PageIndexChanging">
                    <Columns>
                        <asp:BoundField DataField="SHOWTIME_ID" HeaderText="ID" ReadOnly="True" />
                        <asp:BoundField DataField="MOVIE_TITLE" HeaderText="Movie" />
                        <asp:BoundField DataField="HALL_INFO" HeaderText="Hall" />
                        <asp:BoundField DataField="SHOW_DATE" HeaderText="Date" DataFormatString="{0:dd-MMM-yyyy}" />
                        <asp:BoundField DataField="SHOW_TIME" HeaderText="Time" />
                        <asp:BoundField DataField="TICKET_PRICE" HeaderText="Price" DataFormatString="{0:C}" />
                        <asp:BoundField DataField="SHOW_STATUS" HeaderText="Status" />
                        <asp:TemplateField HeaderText="Actions">
                            <ItemTemplate>
                                <asp:Button ID="btnEdit" runat="server" 
                                    Text="Edit" 
                                    CommandName="EditShowtime" 
                                    CommandArgument='<%# Eval("SHOWTIME_ID") %>' 
                                    CssClass="btn btn-sm btn-info" 
                                    CausesValidation="false" />
                                <asp:Button ID="btnDelete" runat="server" 
                                    Text="Delete" 
                                    CommandName="DeleteShowtime" 
                                    CommandArgument='<%# Eval("SHOWTIME_ID") %>' 
                                    CssClass="btn btn-sm btn-danger" 
                                    OnClientClick="return confirm('Are you sure you want to delete this showtime?');" 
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
