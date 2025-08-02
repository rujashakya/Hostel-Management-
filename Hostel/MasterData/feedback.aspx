<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="feedback.aspx.cs" Inherits="Hostel_MasterData_feedback" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<div class="col-lg-4">
    <asp:Label ID="lblStudentId" runat="server" Text="Student ID:"></asp:Label>
    <asp:TextBox ID="txtstudentId" runat="server"></asp:TextBox>
    

<br />
    <br />
        <asp:Label ID="LblFeedback" runat="server" Text="Feedbacks"></asp:Label>
    <textarea id="TAfeedback" cols="20" rows="2"></textarea>

    <br />
    <br />
    <asp:Button ID="btnSubmit" runat="server" Text="Submit" />

</div>


</asp:Content>

