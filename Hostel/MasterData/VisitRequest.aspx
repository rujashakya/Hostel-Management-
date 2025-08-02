<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="VisitRequest.aspx.cs" Inherits="Hostel_MasterData_VisitRequest" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <div class="col-lg-4">
        <h4>Visit Request</h4>

        <asp:Label ID="LabelVisitStudent" runat="server" Text="Student ID"></asp:Label>
        <asp:TextBox ID="TxtStudentId_Visit" runat="server"></asp:TextBox><br />
        <br />
        <asp:Label ID="LabelVisitorName" runat="server" Text="Visitor Name"></asp:Label>
        <asp:TextBox ID="TxtVisitorName" runat="server"></asp:TextBox><br />
        <br />
        <asp:Label ID="LabelPurpose" runat="server" Text="Visit Purpose"></asp:Label><br />
        <asp:TextBox ID="TxtVisitPurpose" runat="server" TextMode="MultiLine" Rows="3" Columns="50"></asp:TextBox>
    </div>

</asp:Content>

