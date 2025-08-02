<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="Beds.aspx.cs" Inherits="Hostel_MasterData_Beds" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <div class="container">
        Room Id:
        <asp:label id="lblPkid" runat="server" visible="false"></asp:label>

        <asp:dropdownlist id="ddroomid" runat="server"></asp:dropdownlist>
        <br />

        <br />
        <asp:label id="lblBedNo" runat="server" text="Bed Number:" />
        <asp:textbox id="txtBedNo" cssclass="form-control" runat="server" />


        <br />

        Is Occupied:
        <asp:checkbox id="chkOccupied" runat="server" />

        <br />
        <br />

        Status:
        <asp:dropdownlist id="ddlStatus" runat="server">
            <asp:ListItem Text="Select" Selected="True" />
            <asp:ListItem Text="Available" Value="1" />
            <asp:ListItem Text="Unavailable" Value="0" />
        </asp:dropdownlist>
        <br />
        <br />



        <br />
        <br />



        <asp:gridview id="gridbed" runat="server" cssclass="gridtable" width="50%" autogeneratecolumns="False"
            onrowdatabound="gridbed_RowDataBound"
            onrowcommand="gridbed_RowCommand"
            onrowcancelingedit="gridbed_RowCancelingEdit"
            onrowediting="gridbed_RowEditing"
            onrowupdating="gridbed_RowUpdating">

            <Columns>
                <asp:TemplateField HeaderText="sn">
                    <ItemTemplate>
                        <asp:Label ID="lblPkidG" runat="server" Text='<%# Bind("PK_ID") %>' Visible="false"></asp:Label>
                        <asp:Label ID="lblSnG" runat="server" Text='<%# Container.DataItemIndex+1 %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>



                <asp:TemplateField HeaderText="Room Id">
                    <HeaderTemplate>
                        Room Id
                        <br />
                        <asp:DropDownList ID="ddroomidH" runat="server"></asp:DropDownList>
                    </HeaderTemplate>

                    <EditItemTemplate>
                        <asp:DropDownList ID="ddroomidE" Text='<%# Bind("ROOM_NO") %>' runat="server"></asp:DropDownList>
                    </EditItemTemplate>

                    <ItemTemplate>
                        <asp:Label ID="lblRoomidG" runat="server" Text='<%# Bind("ROOM_NO") %>'></asp:Label>
                        <asp:Label ID="lblShowRoomidG" runat="server" Text="Label"></asp:Label>

                    </ItemTemplate>
                </asp:TemplateField>




                <asp:TemplateField HeaderText="Bed No.">
                    <HeaderTemplate>
                        Bed No
                        <br />
                        <asp:TextBox ID="txtBedNoH" CssClass="form-control" runat="server" />
                    </HeaderTemplate>

                    <EditItemTemplate>
                        <asp:TextBox ID="txtBedNoE" Text='<%# Bind("BED_NO") %>' runat="server" />
                    </EditItemTemplate>

                    <ItemTemplate>
                        <asp:Label ID="lblBednoG" runat="server" Text='<%# Bind("BED_NO") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>




                <asp:TemplateField HeaderText="Is Occupied">
                    <HeaderTemplate>
                        Is Occupied
                        <br />
                        <asp:CheckBox ID="chkOccupiedH" runat="server" />
                    </HeaderTemplate>

                    <EditItemTemplate>
                        <asp:CheckBox ID="chkOccupiedE" runat="server" />
                    </EditItemTemplate>

                    <ItemTemplate>
                        <asp:Label ID="lblIsOccupiedG" runat="server" Text='<%# Bind("Is_Occupied") %>'></asp:Label>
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
                        <asp:DropDownList ID="ddlStatusE" runat="server">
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
        </asp:gridview>
        <br />

        <asp:label id="lblmsg" runat="server" text="Message:"></asp:label>

    </div>

</asp:Content>

