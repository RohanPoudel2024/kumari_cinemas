<%@ Page Title="Movie Occupancy Report - Top 3 Halls" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="MovieOccupancyReport.aspx.cs" Inherits="kkcinema.MovieOccupancyReport" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container mt-4">
        <h2>Movie Theater City Hall Occupancy Report</h2>
        <p class="text-muted">Top 3 halls with maximum seat occupancy percentage (PAID tickets only)</p>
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
                            <label class="form-label">Select Movie: <span class="text-danger">*</span></label>
                            <asp:DropDownList ID="ddlMovie" runat="server" CssClass="form-select">
                                <asp:ListItem Text="-- Select Movie --" Value="0"></asp:ListItem>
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
                    <h5>Top 3 Halls by Occupancy Percentage</h5>
                </div>
                <div class="card-body">
                    <asp:Label ID="lblResultCount" runat="server" CssClass="mb-3 d-block text-muted"></asp:Label>
                    <div style="overflow-x: auto;">
                        <asp:GridView ID="gvOccupancy" runat="server" CssClass="table table-striped table-hover"
                            AutoGenerateColumns="false" GridLines="None">
                            <Columns>
                                <asp:BoundField DataField="city_location" HeaderText="City" ItemStyle-Width="120px" />
                                <asp:BoundField DataField="theater_name" HeaderText="Theater Name" ItemStyle-Width="180px" />
                                <asp:BoundField DataField="hall_id" HeaderText="Hall ID" ItemStyle-Width="80px" />
                                <asp:BoundField DataField="hall_name" HeaderText="Hall Name" ItemStyle-Width="120px" />
                                <asp:BoundField DataField="hall_capacity" HeaderText="Hall Capacity" ItemStyle-Width="120px" />
                                <asp:BoundField DataField="paid_tickets" HeaderText="Paid Tickets" ItemStyle-Width="120px" />
                                <asp:BoundField DataField="occupancy_percent" HeaderText="Occupancy %" DataFormatString="{0:F2}%" ItemStyle-Width="120px" />
                            </Columns>
                            <EmptyDataTemplate>
                                <div class="alert alert-info">No occupancy data found for the selected movie.</div>
                            </EmptyDataTemplate>
                        </asp:GridView>
                    </div>
                </div>
            </div>

            <!-- Summary Section -->
            <div class="row mt-4">
                <div class="col-md-12">
                    <div class="card">
                        <div class="card-header bg-light">
                            <h6>Occupancy Summary</h6>
                        </div>
                        <div class="card-body">
                            <div class="row">
                                <div class="col-md-4">
                                    <div class="card text-center">
                                        <div class="card-body">
                                            <h6 class="card-title">Average Occupancy</h6>
                                            <h4><asp:Label ID="lblAvgOccupancy" runat="server" Text="0.00%"></asp:Label></h4>
                                        </div>
                                    </div>
                                </div>
                                <div class="col-md-4">
                                    <div class="card text-center">
                                        <div class="card-body">
                                            <h6 class="card-title">Total Paid Tickets (Top 3)</h6>
                                            <h4><asp:Label ID="lblTotalTickets" runat="server" Text="0"></asp:Label></h4>
                                        </div>
                                    </div>
                                </div>
                                <div class="col-md-4">
                                    <div class="card text-center">
                                        <div class="card-body">
                                            <h6 class="card-title">Total Capacity (Top 3)</h6>
                                            <h4><asp:Label ID="lblTotalCapacity" runat="server" Text="0"></asp:Label></h4>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </asp:Panel>

        <!-- No Selection Message -->
        <asp:Panel ID="pnlNoSelection" runat="server" Visible="true">
            <div class="alert alert-info" role="alert">
                <strong>Select a movie and click Search</strong> to view the top 3 halls with the highest seat occupancy percentage.
            </div>
        </asp:Panel>

        <!-- Error Message -->
        <asp:Label ID="lblError" runat="server" CssClass="alert alert-danger d-block" Visible="false"></asp:Label>
    </div>
</asp:Content>
