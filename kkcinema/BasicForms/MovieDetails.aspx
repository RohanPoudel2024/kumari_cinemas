<%@ Page Title="Movie Management" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="MovieDetails.aspx.cs" Inherits="kkcinema.MovieDetails" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container mt-4">
        <h2>Movie Management</h2>
        <hr />

        <!-- Input Form -->
        <div class="card mb-4">
            <div class="card-header">
                <h4>Movie Information</h4>
            </div>
            <div class="card-body">
                <div class="row">
                    <div class="col-md-6">
                        <div class="mb-3">
                            <label class="form-label">Movie ID:</label>
                            <asp:TextBox ID="txtMovieId" runat="server" CssClass="form-control" ReadOnly="true"></asp:TextBox>
                        </div>
                        <div class="mb-3">
                            <label class="form-label">Title: <span class="text-danger">*</span></label>
                            <asp:TextBox ID="txtTitle" runat="server" CssClass="form-control"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvTitle" runat="server" 
                                ControlToValidate="txtTitle" 
                                ErrorMessage="Title is required" 
                                CssClass="text-danger" 
                                Display="Dynamic"></asp:RequiredFieldValidator>
                        </div>
                        <div class="mb-3">
                            <label class="form-label">Duration (minutes):</label>
                            <asp:TextBox ID="txtDuration" runat="server" CssClass="form-control" TextMode="Number"></asp:TextBox>
                        </div>
                        <div class="mb-3">
                            <label class="form-label">Language:</label>
                            <asp:TextBox ID="txtLanguage" runat="server" CssClass="form-control"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-6">
                        <div class="mb-3">
                            <label class="form-label">Genre:</label>
                            <asp:TextBox ID="txtGenre" runat="server" CssClass="form-control" placeholder="e.g., Action, Comedy, Drama"></asp:TextBox>
                        </div>
                        <div class="mb-3">
                            <label class="form-label">Release Date:</label>
                            <asp:TextBox ID="txtReleaseDate" runat="server" CssClass="form-control" TextMode="Date"></asp:TextBox>
                        </div>
                        <div class="mb-3">
                            <label class="form-label">Description:</label>
                            <asp:TextBox ID="txtDescription" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="3"></asp:TextBox>
                        </div>
                        <div class="mb-3">
                            <label class="form-label">Movie Image:</label>
                            <asp:FileUpload ID="fileUploadImage" runat="server" CssClass="form-control" />
                            <small class="form-text text-muted">Upload image (max 5MB)</small>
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
                <h4>Movie List</h4>
            </div>
            <div class="card-body">
                <div class="row g-2 align-items-end mb-3">
                    <div class="col-md-4">
                        <label class="form-label">Filter by Genre:</label>
                        <asp:DropDownList ID="ddlGenreFilter" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="ddlGenreFilter_SelectedIndexChanged"></asp:DropDownList>
                    </div>
                    <div class="col-md-2">
                        <asp:Button ID="btnResetGenreFilter" runat="server" Text="Reset Filter" CssClass="btn btn-outline-light w-100" OnClick="btnResetGenreFilter_Click" CausesValidation="false" />
                    </div>
                </div>

                <asp:GridView ID="gvMovies" runat="server" 
                    CssClass="table table-striped table-bordered" 
                    AutoGenerateColumns="False" 
                    OnRowCommand="gvMovies_RowCommand"
                    DataKeyNames="MOVIE_ID"
                    AllowPaging="True"
                    PageSize="10"
                    OnPageIndexChanging="gvMovies_PageIndexChanging">
                    <Columns>
                        <asp:BoundField DataField="MOVIE_ID" HeaderText="ID" ReadOnly="True" />
                        <asp:BoundField DataField="TITLE" HeaderText="Title" />
                        <asp:BoundField DataField="GENRE" HeaderText="Genre" />
                        <asp:BoundField DataField="LANGUAGE" HeaderText="Language" />
                        <asp:BoundField DataField="DURATION" HeaderText="Duration (min)" />
                        <asp:BoundField DataField="RELEASE_DATE" HeaderText="Release Date" DataFormatString="{0:dd-MMM-yyyy}" />
                        <asp:TemplateField HeaderText="Has Image">
                            <ItemTemplate>
                                <%# Eval("HAS_IMAGE").ToString() == "1" ? "Yes" : "No" %>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Actions">
                            <ItemTemplate>
                                <asp:Button ID="btnEdit" runat="server" 
                                    Text="Edit" 
                                    CommandName="EditMovie" 
                                    CommandArgument='<%# Eval("MOVIE_ID") %>' 
                                    CssClass="btn btn-sm btn-info" 
                                    CausesValidation="false" />
                                <asp:Button ID="btnDelete" runat="server" 
                                    Text="Delete" 
                                    CommandName="DeleteMovie" 
                                    CommandArgument='<%# Eval("MOVIE_ID") %>' 
                                    CssClass="btn btn-sm btn-danger" 
                                    OnClientClick="return confirm('Are you sure you want to delete this movie?');" 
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
