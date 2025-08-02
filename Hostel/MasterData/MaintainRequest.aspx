<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="MaintainRequest.aspx.cs" Inherits="Hostel_MasterData_MaintainRequest" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<h4>Maintenance Request</h4>

    <div class="col-lg-4">
        <asp:Label ID="LabelStudentId" runat="server" Text="Student ID"></asp:Label>
    <asp:TextBox ID="TxtStudentId_Maint" runat="server"></asp:TextBox><br />

    <asp:Label ID="LabelIssueDesc" runat="server" Text="Issue Description"></asp:Label><br />
    <asp:TextBox ID="TxtIssueDesc" runat="server" TextMode="MultiLine" Rows="4" Columns="50"></asp:TextBox><br />

    <asp:Label ID="LabelReqDate" runat="server" Text="Request Date"></asp:Label>
    <asp:Calendar ID="CalendarRequestDate" runat="server"></asp:Calendar>

    </div>
    
</asp:Content>

