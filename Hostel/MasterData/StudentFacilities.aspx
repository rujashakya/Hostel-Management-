<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="RoomAssign.aspx.cs" Inherits="Hostel_MasterData_RoomAssign" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <div class="container">
        Student ID:
        <asp:TextBox ID="txtStudentID" runat="server" CssClass="form-control"></asp:TextBox>
        <asp:Button ID="btnView" runat="server" Text="View" OnClick="btnView_Click" />
        <br />
        <br />


        Student Name :
        <asp:TextBox ID="txtStudentName" runat="server" CssClass="form-control"></asp:TextBox>
        <br />
        <br />

        Program:
        <asp:TextBox ID="txtProgram" runat="server" CssClass="form-control"></asp:TextBox>
        <br />
        <br />

        <asp:GridView ID="gridStudentFacilities" CssClass="gridtable" Width="50%" runat="server"
            AutoGenerateColumns="False" OnRowCommand="gridStudentFacilities_RowCommand">
            <Columns>

                <asp:TemplateField HeaderText="Facility">
                    <ItemTemplate>
                        <asp:Label ID="lblPkidG" runat="server" Text='<%# Bind("PK_ID") %>'></asp:Label>
                        <asp:Label ID="lblFacilityG" runat="server" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Status">
                    <ItemTemplate>
                        <asp:Label ID="lblSnG" runat="server" Text='<%# Bind("BED_Id") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Save">
                    <ItemTemplate>
                        <asp:Button ID="btnSave" runat="server" Text="Edit" CommandName="view" />
                    </ItemTemplate>
                </asp:TemplateField>

            </Columns>
        </asp:GridView>

    </div>
</asp:Content>

