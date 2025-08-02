<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="foodmenu.aspx.cs" Inherits="Hostel_MasterData_foodmenu" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

    <div class="col-lg-3"> 
        <asp:Label ID="lblfoodmenu" runat="server" Text="Menu Day :"></asp:Label>
        <asp:TextBox ID="txtMenuDay" runat="server"></asp:TextBox>

        <br /> <br />

        <asp:Label ID="lblMenuDetails" runat="server" Text="Menu Details :"></asp:Label>
        <textarea id="TextArea1" cols="20" rows="2"></textarea>

        <br /> <br />

        <asp:Label ID="lblStatus" runat="server" Text="Status:"></asp:Label>
        

        <br />
    </div>


</asp:Content>

