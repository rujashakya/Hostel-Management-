<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="RoomAssign.aspx.cs" Inherits="Hostel_MasterData_RoomAssign" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <div class="container">
        Bed Id:
        <asp:Label ID="lblPkid" runat="server" Visible="false"></asp:Label>
        <asp:DropDownList ID="DdBedId" runat="server"></asp:DropDownList>
        <br />
        <br />

        Room Id :
        <asp:DropDownList ID="ddlRoomId" runat="server">
        </asp:DropDownList>
        <br />
        <br />

        Student ID:
        <asp:TextBox ID="txtStudentID" runat="server"></asp:TextBox>

        <br />
        <br />

        <div class=" row">
            <div class="col-md-4">
                Assigned date :
                <asp:TextBox ID="txtassigndate" runat="server"></asp:TextBox>

                <cc1:CalendarExtender ID="ccADate" runat="server" TargetControlID="txtassigndate"
                    Enabled="True" Format="dd/MM/yyyy">
                </cc1:CalendarExtender>
            </div>

            <br />

            <div class="col-md-4">
                Checkout Date :
                <asp:TextBox ID="txtcheckoutdate" runat="server"></asp:TextBox>

                <cc1:CalendarExtender ID="ccFDate" runat="server" TargetControlID="txtcheckoutdate"
                    Enabled="True" Format="dd/MM/yyyy">
                </cc1:CalendarExtender>
            </div>
        </div>
        <br />
        <asp:Button ID="btnSaveRoomType" runat="server" Text="Save Room Type" OnClick="btnSaveRoomType_Click" />

        <asp:GridView ID="gridroomassign" CssClass="gridtable" Width="50%" runat="server" AutoGenerateColumns="False" OnRowCommand="gridroomassign_RowCommand" >
            <Columns>


                <asp:TemplateField HeaderText="Sn">
                    <ItemTemplate>
                        <asp:Label ID="lblPkidG" runat="server" Text='<%# Bind("PK_ID") %>'></asp:Label>
                        <asp:Label ID="lblSnG" runat="server" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Bed Id">
                    <ItemTemplate>
                        <asp:Label ID="lblSnG" runat="server" Text='<%# Bind("BED_Id") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Room Id">
                    <ItemTemplate>
                        <asp:Label ID="lblSnG" runat="server" Text='<%# Bind("ROOM_ID") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Student Id">
                    <ItemTemplate>
                        <asp:Label ID="lblSnG" runat="server" Text='<%# Bind("STUDENT_Id") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Assigned Date">
                    <ItemTemplate>
                        <asp:Label ID="lblSnG" runat="server" Text='<%# Bind("ASSIGNED_DATE") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Checkout Date">
                    <ItemTemplate>
                        <asp:Label ID="lblSnG" runat="server" Text='<%# Bind("CHECKOUT_DATE") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Edit">
                    <ItemTemplate>
                        <asp:Button ID="btnEdit" runat="server" Text="Edit" CommandName="view" />
                        
                    </ItemTemplate>
                </asp:TemplateField>

            </Columns>
        </asp:GridView>

    </div>
</asp:Content>

