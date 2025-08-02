<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="room.aspx.cs" Inherits="Hostel_MasterData_room" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <div class="container-fluid">


        <asp:GridView ID="gridRoom" runat="server" CssClass="gridtable" Width="50%" AutoGenerateColumns="False"
            OnRowDataBound="gridRoom_RowDataBound" 
            OnRowCommand="gridRoom_RowCommand" 
            OnRowCancelingEdit="gridRoom_RowCancelingEdit" 
            OnRowEditing="gridRoom_RowEditing" 
            OnRowUpdating="gridRoom_RowUpdating">
            <Columns>

                <asp:TemplateField HeaderText="sn">

                    <ItemTemplate>
                        <asp:Label ID="lblPkidG" runat="server" Text='<%# Bind("PK_ID") %>' Visible="false"></asp:Label>
                        <asp:Label ID="lblSnG" runat="server" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>


                <asp:TemplateField HeaderText="Room no">
                    <HeaderTemplate>
                        Room no<br />
                        <asp:TextBox ID="txtRoomnoH" runat="server">
                        </asp:TextBox>
                    </HeaderTemplate>
                    <EditItemTemplate>
                        <asp:Label ID="lblPkidE" runat="server" Text='<%# Bind("PK_ID") %>' Visible="false"></asp:Label>
                        <asp:TextBox ID="txtRoomnoE" runat="server" Text='<%# Bind("ROOM_NO") %>'>
                        </asp:TextBox>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:Label ID="lblRoomnoG" runat="server" Text='<%# Bind("ROOM_NO") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>


                <asp:TemplateField HeaderText="Room type">
                    <HeaderTemplate>
                        Room type<br />
                        <asp:DropDownList ID="ddlroomtypeH" runat="server"></asp:DropDownList>
                    </HeaderTemplate>
                    <EditItemTemplate>
                        <asp:DropDownList ID="ddlroomtypeE" runat="server"></asp:DropDownList>
                    </EditItemTemplate>

                    <ItemTemplate>
                        <asp:Label ID="lblRoomTypeidG" runat="server" Text='<%# Bind("ROOM_TYPE_ID") %>' Visible="false"></asp:Label>
                        <asp:Label ID="lblShowRommTypeG" runat="server" Text="Label"></asp:Label>
                    </ItemTemplate>

                </asp:TemplateField>


                <asp:TemplateField HeaderText="Status">
                    <HeaderTemplate>
                        Status<br />
                        <asp:DropDownList ID="ddlStatusH" runat="server">
                            <asp:ListItem Text="Select" Selected="True" />
                            <asp:ListItem Text="Available" Value="1" />
                            <asp:ListItem Text="Unavailable" Value="0" />
                        </asp:DropDownList>
                    </HeaderTemplate>
                    <EditItemTemplate>
                        <asp:DropDownList ID="ddlStatusG" runat="server">
                            <asp:ListItem Text="Select" Selected="True" />
                            <asp:ListItem Text="Available" Value="1" />
                            <asp:ListItem Text="Unavailable" Value="0" />
                        </asp:DropDownList>
                    </EditItemTemplate>

                    <ItemTemplate>
                        <asp:Label ID="lblStatusG" runat="server" Text='<%# Bind("Status") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>


                <asp:TemplateField HeaderText="Edit">
                    <HeaderTemplate>
                        <asp:Button ID="btnSaveH" runat="server" Text="Save" OnClick="btnSaveH_Click" />
                    </HeaderTemplate>
                    <EditItemTemplate>
                        <asp:Button ID="btnEdit" runat="server" Text="Update" CommandName="Update" />
                        <asp:Button ID="btnCancel" runat="server" Text="Cancel" CommandName="Cancel" />
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:Button ID="btnSaveG" runat="server" Text="Edit" CommandName="Edit" />
                    </ItemTemplate>
                </asp:TemplateField>


            </Columns>
        </asp:GridView>
        <br  />  
        <asp:Label ID="lblmsg" runat="server" Text="Message:"></asp:Label>
    </div>


</asp:Content>
