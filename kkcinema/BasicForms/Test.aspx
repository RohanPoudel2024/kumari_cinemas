<%@ Page Title="Test - All Users" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Test.aspx.cs" Inherits="kkcinema.Test" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <main>
        <h2><%: Title %></h2>
        <hr />
        
        <div class="row">
            <div class="col-md-12">
                <asp:Label ID="lblMessage" runat="server" CssClass="text-info" />
                
                <asp:GridView ID="gvUsers" runat="server" 
                    CssClass="table table-striped table-bordered" 
                    AutoGenerateColumns="true"
                    EmptyDataText="No users found in the database.">
                </asp:GridView>
            </div>
        </div>
    </main>
</asp:Content>
