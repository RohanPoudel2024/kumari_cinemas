<%@ Page Title="Theater & Hall Management" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="TheaterHallDetails.aspx.cs" Inherits="kkcinema.TheaterHallDetails" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="container mt-4">
        <h2>Theater & Hall Management</h2>
        <hr />

        <!-- Theater Management Section -->
        <div class="card mb-4">
            <div class="card-header bg-primary text-white">
                <h4>Theater Information</h4>
            </div>
            <div class="card-body">
                <div class="row">
                    <div class="col-md-4">
                        <div class="mb-3">
                            <label class="form-label">Theater ID:</label>
                            <asp:TextBox ID="txtTheaterId" runat="server" CssClass="form-control" ReadOnly="true"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-4">
                        <div class="mb-3">
                            <label class="form-label">Theater Name: <span class="text-danger">*</span></label>
                            <asp:TextBox ID="txtTheaterName" runat="server" CssClass="form-control"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvTheaterName" runat="server" 
                                ControlToValidate="txtTheaterName" 
                                ErrorMessage="Theater Name is required" 
                                CssClass="text-danger" 
                                Display="Dynamic"
                                ValidationGroup="Theater"></asp:RequiredFieldValidator>
                        </div>
                    </div>
                    <div class="col-md-4">
                        <div class="mb-3">
                            <label class="form-label">City Location: <span class="text-danger">*</span></label>
                            <asp:TextBox ID="txtCityLocation" runat="server" CssClass="form-control"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvCityLocation" runat="server" 
                                ControlToValidate="txtCityLocation" 
                                ErrorMessage="City Location is required" 
                                CssClass="text-danger" 
                                Display="Dynamic"
                                ValidationGroup="Theater"></asp:RequiredFieldValidator>
                        </div>
                    </div>
                </div>
                <div class="row">
                    <div class="col-md-4">
                        <div class="mb-3">
                            <label class="form-label">Contact No:</label>
                            <asp:TextBox ID="txtTheaterContact" runat="server" CssClass="form-control"></asp:TextBox>
                        </div>
                    </div>
                </div>
                
                <div class="mt-3">
                    <asp:Button ID="btnTheaterInsert" runat="server" Text="Insert Theater" CssClass="btn btn-primary" OnClick="btnTheaterInsert_Click" ValidationGroup="Theater" />
                    <asp:Button ID="btnTheaterUpdate" runat="server" Text="Update Theater" CssClass="btn btn-warning" OnClick="btnTheaterUpdate_Click" ValidationGroup="Theater" />
                    <asp:Button ID="btnTheaterClear" runat="server" Text="Clear" CssClass="btn btn-secondary" OnClick="btnTheaterClear_Click" CausesValidation="false" />
                </div>
                
                <asp:Label ID="lblTheaterMessage" runat="server" CssClass="mt-3 d-block"></asp:Label>
            </div>
        </div>

        <!-- Theater GridView -->
        <div class="card mb-4">
            <div class="card-header">
                <h4>Theater List</h4>
            </div>
            <div class="card-body">
                <asp:GridView ID="gvTheaters" runat="server" 
                    CssClass="table table-striped table-bordered" 
                    AutoGenerateColumns="False" 
                    OnRowCommand="gvTheaters_RowCommand"
                    DataKeyNames="THEATER_ID">
                    <Columns>
                        <asp:BoundField DataField="THEATER_ID" HeaderText="ID" ReadOnly="True" />
                        <asp:BoundField DataField="THEATER_NAME" HeaderText="Theater Name" />
                        <asp:BoundField DataField="CITY_LOCATION" HeaderText="City" />
                        <asp:BoundField DataField="CONTACT_NO" HeaderText="Contact" />
                        <asp:TemplateField HeaderText="Actions">
                            <ItemTemplate>
                                <asp:Button ID="btnTheaterEdit" runat="server" 
                                    Text="Edit" 
                                    CommandName="EditTheater" 
                                    CommandArgument='<%# Eval("THEATER_ID") %>' 
                                    CssClass="btn btn-sm btn-info" 
                                    CausesValidation="false" />
                                <asp:Button ID="btnTheaterDelete" runat="server" 
                                    Text="Delete" 
                                    CommandName="DeleteTheater" 
                                    CommandArgument='<%# Eval("THEATER_ID") %>' 
                                    CssClass="btn btn-sm btn-danger" 
                                    OnClientClick="return confirm('Are you sure you want to delete this theater?');" 
                                    CausesValidation="false" />
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>
        </div>

        <hr />

        <!-- Hall Management Section -->
        <div class="card mb-4">
            <div class="card-header bg-success text-white">
                <h4>Hall Information</h4>
            </div>
            <div class="card-body">
                <div class="row">
                    <div class="col-md-4">
                        <div class="mb-3">
                            <label class="form-label">Hall ID:</label>
                            <asp:TextBox ID="txtHallId" runat="server" CssClass="form-control" ReadOnly="true"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-4">
                        <div class="mb-3">
                            <label class="form-label">Hall Name: <span class="text-danger">*</span></label>
                            <asp:TextBox ID="txtHallName" runat="server" CssClass="form-control"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvHallName" runat="server" 
                                ControlToValidate="txtHallName" 
                                ErrorMessage="Hall Name is required" 
                                CssClass="text-danger" 
                                Display="Dynamic"
                                ValidationGroup="Hall"></asp:RequiredFieldValidator>
                        </div>
                    </div>
                    <div class="col-md-4">
                        <div class="mb-3">
                            <label class="form-label">Theater: <span class="text-danger">*</span></label>
                            <asp:DropDownList ID="ddlTheater" runat="server" CssClass="form-select">
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="rfvTheater" runat="server" 
                                ControlToValidate="ddlTheater" 
                                InitialValue="0"
                                ErrorMessage="Theater is required" 
                                CssClass="text-danger" 
                                Display="Dynamic"
                                ValidationGroup="Hall"></asp:RequiredFieldValidator>
                        </div>
                    </div>
                </div>
                <div class="row">
                    <div class="col-md-3">
                        <div class="mb-3">
                            <label class="form-label">Capacity: <span class="text-danger">*</span></label>
                            <asp:TextBox ID="txtHallCapacity" runat="server" CssClass="form-control" TextMode="Number"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfvCapacity" runat="server" 
                                ControlToValidate="txtHallCapacity" 
                                ErrorMessage="Capacity is required" 
                                CssClass="text-danger" 
                                Display="Dynamic"
                                ValidationGroup="Hall"></asp:RequiredFieldValidator>
                        </div>
                    </div>
                    <div class="col-md-3">
                        <div class="mb-3">
                            <label class="form-label">Hall Type:</label>
                            <asp:TextBox ID="txtHallType" runat="server" CssClass="form-control" placeholder="e.g., IMAX, 3D"></asp:TextBox>
                        </div>
                    </div>
                    <div class="col-md-3">
                        <div class="mb-3">
                            <label class="form-label">Status: <span class="text-danger">*</span></label>
                            <asp:DropDownList ID="ddlHallStatus" runat="server" CssClass="form-select">
                                <asp:ListItem Value="ACTIVE">ACTIVE</asp:ListItem>
                                <asp:ListItem Value="INACTIVE">INACTIVE</asp:ListItem>
                                <asp:ListItem Value="MAINTENANCE">MAINTENANCE</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                    </div>
                </div>
                
                <div class="mt-3">
                    <asp:Button ID="btnHallInsert" runat="server" Text="Insert Hall" CssClass="btn btn-success" OnClick="btnHallInsert_Click" ValidationGroup="Hall" />
                    <asp:Button ID="btnHallUpdate" runat="server" Text="Update Hall" CssClass="btn btn-warning" OnClick="btnHallUpdate_Click" ValidationGroup="Hall" />
                    <asp:Button ID="btnHallClear" runat="server" Text="Clear" CssClass="btn btn-secondary" OnClick="btnHallClear_Click" CausesValidation="false" />
                </div>
                
                <asp:Label ID="lblHallMessage" runat="server" CssClass="mt-3 d-block"></asp:Label>
            </div>
        </div>

        <!-- Hall GridView -->
        <div class="card mb-4">
            <div class="card-header">
                <h4>Hall List</h4>
            </div>
            <div class="card-body">
                <div class="row g-2 align-items-end mb-3">
                    <div class="col-md-4">
                        <label class="form-label">Filter by Theater:</label>
                        <asp:DropDownList ID="ddlHallTheaterFilter" runat="server" CssClass="form-select" AutoPostBack="true" OnSelectedIndexChanged="ddlHallTheaterFilter_SelectedIndexChanged"></asp:DropDownList>
                    </div>
                    <div class="col-md-2">
                        <asp:Button ID="btnHallResetFilter" runat="server" Text="Reset Filter" CssClass="btn btn-outline-light w-100" OnClick="btnHallResetFilter_Click" CausesValidation="false" />
                    </div>
                </div>

                <asp:GridView ID="gvHalls" runat="server" 
                    CssClass="table table-striped table-bordered" 
                    AutoGenerateColumns="False" 
                    OnRowCommand="gvHalls_RowCommand"
                    DataKeyNames="HALL_ID">
                    <Columns>
                        <asp:BoundField DataField="HALL_ID" HeaderText="ID" ReadOnly="True" />
                        <asp:BoundField DataField="HALL_NAME" HeaderText="Hall Name" />
                        <asp:BoundField DataField="THEATER_NAME" HeaderText="Theater" />
                        <asp:BoundField DataField="HALL_CAPACITY" HeaderText="Capacity" />
                        <asp:BoundField DataField="HALL_TYPE" HeaderText="Type" />
                        <asp:BoundField DataField="HALL_STATUS" HeaderText="Status" />
                        <asp:TemplateField HeaderText="Actions">
                            <ItemTemplate>
                                <asp:Button ID="btnHallEdit" runat="server" 
                                    Text="Edit" 
                                    CommandName="EditHall" 
                                    CommandArgument='<%# Eval("HALL_ID") %>' 
                                    CssClass="btn btn-sm btn-info" 
                                    CausesValidation="false" />
                                <asp:Button ID="btnHallDelete" runat="server" 
                                    Text="Delete" 
                                    CommandName="DeleteHall" 
                                    CommandArgument='<%# Eval("HALL_ID") %>' 
                                    CssClass="btn btn-sm btn-danger" 
                                    OnClientClick="return confirm('Are you sure you want to delete this hall?');" 
                                    CausesValidation="false" />
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>
        </div>
    </div>
</asp:Content>
