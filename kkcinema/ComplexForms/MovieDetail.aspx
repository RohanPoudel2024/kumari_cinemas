<%@ Page Title="Book Movie Tickets" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="MovieDetail.aspx.cs" Inherits="kkcinema.MovieDetail" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container mt-4">
        <asp:Panel ID="pnlMovieDetail" runat="server" Visible="false">
            <div class="row">
                <!-- Movie Info -->
                <div class="col-md-4 mb-4">
                    <div class="card shadow-sm" style="border: none; border-radius: 10px; overflow: hidden;">
                        <div style="background: linear-gradient(135deg, #667eea 0%, #764ba2 100%); height: 280px; display: flex; align-items: center; justify-content: center; color: white; font-size: 4rem;">
                            <i class="bi bi-film"></i>
                        </div>
                        <div class="card-body">
                            <h3 class="card-title" style="font-weight: bold;">
                                <asp:Label ID="lblMovieTitle" runat="server"></asp:Label>
                            </h3>
                            <p class="card-text text-muted">
                                <strong>Genre:</strong> <asp:Label ID="lblGenre" runat="server"></asp:Label><br />
                                <strong>Language:</strong> <asp:Label ID="lblLanguage" runat="server"></asp:Label><br />
                                <strong>Duration:</strong> <asp:Label ID="lblDuration" runat="server"></asp:Label> mins<br />
                                <strong>Released:</strong> <asp:Label ID="lblReleaseDate" runat="server"></asp:Label>
                            </p>
                            <div class="alert alert-info small">
                                <strong>Description:</strong><br />
                                <asp:Label ID="lblDescription" runat="server" Text="No description available"></asp:Label>
                            </div>
                        </div>
                    </div>
                </div>

                <!-- Showtimes & Booking -->
                <div class="col-md-8">
                    <h3 style="font-weight: bold; margin-bottom: 20px;">Select a Showtime to Book</h3>

                    <div class="row mb-4">
                        <div class="col-md-6 mb-3">
                            <label class="form-label"><strong>Select Theater:</strong></label>
                            <asp:DropDownList ID="ddlTheater" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="ddlTheater_SelectedIndexChanged">
                                <asp:ListItem Text="-- Select Theater --" Value="0"></asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        <div class="col-md-6 mb-3">
                            <label class="form-label"><strong>Select Hall:</strong></label>
                            <asp:DropDownList ID="ddlHall" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="ddlHall_SelectedIndexChanged">
                                <asp:ListItem Text="-- Select Hall --" Value="0"></asp:ListItem>
                            </asp:DropDownList>
                        </div>
                    </div>

                    <!-- Showtimes Table -->
                    <div class="card mb-4">
                        <div class="card-header" style="background: linear-gradient(135deg, #667eea 0%, #764ba2 100%); color: white;">
                            <h5 class="mb-0">Available Showtimes</h5>
                        </div>
                        <div class="card-body">
                            <div style="overflow-x: auto;">
                                <asp:GridView ID="gvShowtimes" runat="server" CssClass="table table-striped table-hover"
                                    AutoGenerateColumns="false" GridLines="None">
                                    <Columns>
                                        <asp:BoundField DataField="show_date" HeaderText="Date" DataFormatString="{0:MMM dd, yyyy}" ItemStyle-Width="120px" />
                                        <asp:BoundField DataField="show_time" HeaderText="Time" ItemStyle-Width="100px" />
                                        <asp:BoundField DataField="ticket_price" HeaderText="Price" DataFormatString="{0:C2}" ItemStyle-Width="100px" />
                                        <asp:BoundField DataField="show_status" HeaderText="Status" ItemStyle-Width="100px" />
                                        <asp:TemplateField HeaderText="Action" ItemStyle-Width="120px">
                                            <ItemTemplate>
                                                <asp:Button ID="btnBook" runat="server" Text="Book" CssClass="btn btn-primary btn-sm"
                                                    CommandArgument='<%# Eval("showtime_id") %>' OnClick="btnBook_Click" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                    <EmptyDataTemplate>
                                        <div class="alert alert-warning">No showtimes available. Please select a different hall or date.</div>
                                    </EmptyDataTemplate>
                                </asp:GridView>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </asp:Panel>

        <!-- Movie Not Found -->
        <asp:Panel ID="pnlNotFound" runat="server" Visible="false">
            <div class="alert alert-warning text-center py-5">
                <h3>Movie Not Found</h3>
                <p>The movie you're looking for is not available.</p>
                <a href="BrowseMovies.aspx" class="btn btn-primary mt-3">Back to Browse Movies</a>
            </div>
        </asp:Panel>
    </div>
</asp:Content>
