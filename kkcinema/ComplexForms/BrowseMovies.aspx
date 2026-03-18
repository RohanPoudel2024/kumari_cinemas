<%@ Page Title="Browse Movies & Book Tickets" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="BrowseMovies.aspx.cs" Inherits="kkcinema.BrowseMovies" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container mt-4">
        <h2 style="font-weight: bold; margin-bottom: 30px;"><i class="bi bi-film me-2"></i>Browse All Movies</h2>

        <!-- Search & Filter Section -->
        <div class="card mb-4">
            <div class="card-header" style="background: linear-gradient(135deg, #667eea 0%, #764ba2 100%); color: white;">
                <h5 class="mb-0">Search & Filter Movies</h5>
            </div>
            <div class="card-body">
                <div class="row">
                    <div class="col-md-4 mb-3">
                        <label class="form-label">Select Theater City:</label>
                        <asp:DropDownList ID="ddlCity" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="ddlCity_SelectedIndexChanged">
                            <asp:ListItem Text="-- All Cities --" Value="0"></asp:ListItem>
                        </asp:DropDownList>
                    </div>
                    <div class="col-md-4 mb-3">
                        <label class="form-label">Genre:</label>
                        <asp:DropDownList ID="ddlGenre" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="ddlGenre_SelectedIndexChanged">
                            <asp:ListItem Text="-- All Genres --" Value=""></asp:ListItem>
                        </asp:DropDownList>
                    </div>
                    <div class="col-md-4 mb-3">
                        <label class="form-label">&nbsp;</label>
                        <asp:Button ID="btnClearFilters" runat="server" Text="Clear Filters" CssClass="btn btn-secondary w-100" OnClick="btnClearFilters_Click" />
                    </div>
                </div>
            </div>
        </div>

        <!-- Movies Grid -->
        <div class="row" id="moviesGrid">
            <asp:Repeater ID="rptMovies" runat="server">
                <ItemTemplate>
                    <div class="col-md-3 col-sm-6 mb-4">
                        <div class="card h-100 shadow-sm movie-card" style="border: none; border-radius: 10px; overflow: hidden; transition: transform 0.3s;">
                            <div style="background: linear-gradient(135deg, #667eea 0%, #764ba2 100%); height: 200px; display: flex; align-items: center; justify-content: center; color: white; font-size: 3rem;">
                                <i class="bi bi-film"></i>
                            </div>
                            <div class="card-body">
                                <h5 class="card-title" style="font-weight: bold;"><%# Eval("title") %></h5>
                                <p class="card-text text-muted small mb-2">
                                    <strong>Genre:</strong> <%# Eval("genre") %><br />
                                    <strong>Language:</strong> <%# Eval("language") %><br />
                                    <strong>Duration:</strong> <%# Eval("duration") %> mins<br />
                                    <strong>Released:</strong> <%# String.Format("{0:MMM d, yyyy}", Eval("release_date")) %>
                                </p>
                                <p class="card-text" style="font-size: 0.9rem;">
                                    <%# (Eval("description") != null && Eval("description").ToString().Length > 100) 
                                        ? Eval("description").ToString().Substring(0, 100) + "..." 
                                        : Eval("description") %>
                                </p>
                            </div>
                            <div class="card-footer bg-light border-0">
                                <a href="MovieDetail.aspx?id=<%# Eval("movie_id") %>" class="btn btn-primary w-100 btn-sm">
                                    View & Book
                                </a>
                            </div>
                        </div>
                    </div>
                </ItemTemplate>
            </asp:Repeater>

            <asp:Panel ID="pnlNoResults" runat="server" Visible="false" CssClass="col-12">
                <div class="text-center py-5" style="color:#888;">
                    <i class="bi bi-film" style="font-size:4rem;color:var(--gold);margin-bottom:16px;display:block;"></i>
                    <h5 style="color:#ccc;">No movies found matching your criteria</h5>
                    <p>Try adjusting your filters or check back later for more movies.</p>
                    <asp:Button ID="btnResetFilters" runat="server" Text="Reset Filters" CssClass="btn btn-outline-gold mt-2" OnClick="btnClearFilters_Click" />
                </div>
            </asp:Panel>
        </div>
    </div>

    <style>
        .movie-card:hover {
            transform: translateY(-5px);
            box-shadow: 0 10px 30px rgba(0,0,0,0.2) !important;
        }
    </style>
</asp:Content>
