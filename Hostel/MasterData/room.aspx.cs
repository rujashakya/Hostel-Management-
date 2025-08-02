using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Entity.Components;
using Service.Components;
using Entity.Framework;


public partial class Hostel_MasterData_room : System.Web.UI.Page
{
    HOS_ROOM_TYPE HRTEnt = new HOS_ROOM_TYPE();
    HOS_ROOM_TYPEService HRTSer = new HOS_ROOM_TYPEService();

    HOS_ROOM HREnt = new HOS_ROOM();
    HOS_ROOMService HRSer = new HOS_ROOMService();

    EntityList theList = new EntityList();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            loadgrid();
        };

    }


    protected void loadgrid()
    {
        HREnt = new HOS_ROOM();
        //gridRoom.DataSource = HRSer.GetAll(HREnt);
        //gridRoom.DataBind();

        theList = HRSer.GetAll(HREnt);
    
        if (theList.Count == 0)
        {
            theList.Add(HREnt);
        }
        gridRoom.DataSource = theList;
        gridRoom.DataBind();
    }



    protected void gridRoom_RowDataBound(object sender, GridViewRowEventArgs e)
{
    if (e.Row.RowType == DataControlRowType.Header)
    {
        DropDownList ddlroomtypeH = (DropDownList)e.Row.FindControl("ddlroomtypeH");

        HRTEnt = new HOS_ROOM_TYPE();
        ddlroomtypeH.DataSource = HRTSer.GetAll(HRTEnt);
        ddlroomtypeH.DataTextField = "ROOM_TYPE_NAME";
        ddlroomtypeH.DataValueField = "PK_ID";
        ddlroomtypeH.DataBind();

    }

    if (e.Row.RowType == DataControlRowType.DataRow && (e.Row.RowState & DataControlRowState.Edit) == 0)
    {
        Label lblStatusG = (Label)e.Row.FindControl("lblStatusG");
        Label lblRoomTypeidG = (Label)e.Row.FindControl("lblRoomTypeidG");
        Label lblShowRommTypeG = (Label)e.Row.FindControl("lblShowRommTypeG");
        if (lblStatusG.Text == "1")
        {
            lblStatusG.Text = "Available";
        }
        else
        {
            lblStatusG.Text = "Unavailable";
        }

        HRTEnt = new HOS_ROOM_TYPE();
        HRTEnt.PK_ID = lblRoomTypeidG.Text;
        HRTEnt = (HOS_ROOM_TYPE)HRTSer.GetSingle(HRTEnt);
        if (HREnt != null)
        {
            lblShowRommTypeG.Text = HRTEnt.ROOM_TYPE_NAME;
        }

    }

    if (e.Row.RowType == DataControlRowType.DataRow && (e.Row.RowState & DataControlRowState.Edit) != 0)
    {
        DropDownList ddlroomtypeE = (DropDownList)e.Row.FindControl("ddlroomtypeE");

        HRTEnt = new HOS_ROOM_TYPE();
        ddlroomtypeE.DataSource = HRTSer.GetAll(HRTEnt);
        ddlroomtypeE.DataTextField = "ROOM_TYPE_NAME";
        ddlroomtypeE.DataValueField = "PK_ID";
        ddlroomtypeE.DataBind();
    }

}



protected void gridRoom_RowCommand(object sender, GridViewCommandEventArgs e)
{
    if (e.CommandName.Equals("Show"))
    {
        GridViewRow gr = ((Button)e.CommandSource).Parent.Parent as GridViewRow;
        Label lblPkidG = gr.FindControl("lblPkidG") as Label;

        HREnt = new HOS_ROOM();
        HREnt.PK_ID = lblPkidG.Text;
        HREnt = (HOS_ROOM)HRSer.GetSingle(HREnt);
        if (HREnt != null)
        {


            }
        }
}



protected void btnSaveH_Click(object sender, EventArgs e)
{
    GridViewRow row = gridRoom.HeaderRow;
    TextBox txtRoomnoH = (TextBox)row.FindControl("txtRoomnoH");
    DropDownList ddlroomtypeH = (DropDownList)row.FindControl("ddlroomtypeH");
    DropDownList ddlStatusH = (DropDownList)row.FindControl("ddlStatusH");

    HREnt = new HOS_ROOM();
    HREnt.ROOM_NO = txtRoomnoH.Text;
    HREnt.ROOM_TYPE_ID = ddlroomtypeH.SelectedValue;
    HREnt.STATUS = ddlStatusH.SelectedValue;

    HRSer.Insert(HREnt);
    loadgrid();
}


protected void gridRoom_RowEditing(object sender, GridViewEditEventArgs e)
{
    gridRoom.EditIndex = e.NewEditIndex;
    loadgrid();
}

protected void gridRoom_RowUpdating(object sender, GridViewUpdateEventArgs e)
{
    GridViewRow row = gridRoom.Rows[e.RowIndex];
    Label lblPkidE = (Label)row.FindControl("lblPkidE");
    TextBox txtRoomnoE = (TextBox)row.FindControl("txtRoomnoE");
    DropDownList ddlroomtypeE = (DropDownList)row.FindControl("ddlroomtypeE");
    DropDownList ddlStatusG = (DropDownList)row.FindControl("ddlStatusG");

    HREnt = new HOS_ROOM();
    HRSer = new HOS_ROOMService();

    HREnt.PK_ID = lblPkidE.Text;
    HREnt.ROOM_NO = txtRoomnoE.Text;
    HREnt.ROOM_TYPE_ID = ddlroomtypeE.SelectedValue;
    HREnt.STATUS = ddlStatusG.SelectedValue;

    if (HREnt.PK_ID == "")
    {
        lblmsg.Visible = true;
        lblmsg.Text = "Insert Value First";
    }
    else
    {
        HRSer.Update(HREnt);

        gridRoom.EditIndex = -1;

        loadgrid();
    }
}

protected void gridRoom_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
{
    gridRoom.EditIndex = -1;
    loadgrid();
}
}
