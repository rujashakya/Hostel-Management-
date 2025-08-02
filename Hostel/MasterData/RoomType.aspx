<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="RoomType.aspx.cs" Inherits="Hostel_MasterData_RoomType" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <asp:GridView ID="gridRoomType" runat="server" CssClass="gridtable" Width="50%" 
        AutoGenerateColumns="False"
        OnRowDataBound="gridRoomType_RowDataBound"
        OnRowCommand="gridRoomType_RowCommand"
        OnRowCancelingEdit="gridRoomType_RowCancelingEdit"
        OnRowEditing="gridRoomType_RowEditing"
        OnRowUpdating="gridRoomType_RowUpdating">

        <Columns>

            <asp:TemplateField HeaderText="sn">
                <ItemTemplate>
                    <asp:Label ID="lblPkidG" runat="server" Text='<%# Bind("PK_ID") %>' Visible="false"></asp:Label>
                    <asp:Label ID="lblSnG" runat="server" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>

            <asp:TemplateField HeaderText="Room Type">
                <HeaderTemplate>
                    Room Type
                    <br />
                    <asp:TextBox ID="txtRoomTypeH" runat="server"> </asp:TextBox>
                </HeaderTemplate>

                <EditItemTemplate>
                    <asp:Label ID="lblPkidE" runat="server" Text='<%# Bind("PK_ID") %>' Visible="false"></asp:Label>
                    <asp:TextBox ID="txtRoomTypeE" runat="server" Text='<%# Bind("ROOM_TYPE_NAME") %>'>
                    </asp:TextBox>
                </EditItemTemplate>

                <ItemTemplate>
                    <asp:Label ID="lblRoomTypeG" runat="server" Text='<%# Bind("ROOM_TYPE_NAME") %>'></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>



            <asp:TemplateField HeaderText="Description">
                <HeaderTemplate>
                    Description
                    <br />
                    <asp:TextBox ID="txtdescH" runat="server"> </asp:TextBox>
                </HeaderTemplate>

                <EditItemTemplate>
                    <asp:TextBox ID="txtdescE" runat="server" Text='<%# Bind("DESCRIPTION") %>'>
                    </asp:TextBox>
                </EditItemTemplate>

                <ItemTemplate>
                    <asp:Label ID="lblDesG" runat="server" Text='<%# Bind("DESCRIPTION") %>'></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>





            <asp:TemplateField HeaderText="Rate">
                <HeaderTemplate>
                    Rate
                    <br />
                    <asp:TextBox ID="txtRateH" runat="server">
                    </asp:TextBox>
                </HeaderTemplate>

                <EditItemTemplate>
                    <asp:TextBox ID="txtRateE" runat="server" Text='<%# Bind("RATE") %>'>
                    </asp:TextBox>
                </EditItemTemplate>

                <ItemTemplate>
                    <asp:Label ID="lblRateG" runat="server" Text='<%# Bind("RATE") %>'></asp:Label>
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


</asp:Content>
