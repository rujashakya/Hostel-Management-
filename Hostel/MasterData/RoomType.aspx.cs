using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Entity.Components;
using Service.Components;
using Entity.Framework;

public partial class Hostel_MasterData_RoomType : System.Web.UI.Page
{
    HOS_ROOM_TYPE HRTEnt = new HOS_ROOM_TYPE();
    HOS_ROOM_TYPEService HRTSer = new HOS_ROOM_TYPEService();
    EntityList theList = new EntityList();


    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            LoadData();
        }
    }
    protected void LoadData()
    {
        HRTEnt = new HOS_ROOM_TYPE();
        //gridRoomType.DataSource = HRTSer.GetAll(HRTEnt);
        //gridRoomType.DataBind();
        theList = HRTSer.GetAll(HRTEnt);

        if (theList.Count == 0)
        {
            theList.Add(HRTEnt);
        }
        gridRoomType.DataSource = theList;
        gridRoomType.DataBind();
    }


    //protected void btnSaveRoomType_Click(object sender, EventArgs e)
    //{
    //    if (lblPkidG.Text == "")
    //    {
    //        HRTEnt = new HOS_ROOM_TYPE();

    //        HRTEnt.ROOM_TYPE_NAME = txtroomtypeH.Text;
    //        HRTEnt.STATUS = ddlStatusH.SelectedValue;
    //        HRTEnt.RATE = txtrateH.Text;
    //        HRTEnt.DESCRIPTION = txtdescH.Text;

    //        HRTSer.Insert(HRTEnt);
    //    }
    //    else
    //    {
    //        HRTEnt = new HOS_ROOM_TYPE();
    //        HRTEnt.PK_ID = lblPkid.Text;
    //        HRTEnt = (HOS_ROOM_TYPE)HRTSer.GetSingle(HRTEnt);
    //        if (HRTEnt != null)
    //        {
    //            HRTEnt.ROOM_TYPE_NAME = txtTypeName.Text;
    //            HRTEnt.STATUS = ddlStatus.SelectedValue;
    //            HRTEnt.RATE = txtRate.Text;
    //            HRTEnt.DESCRIPTION = txtDescription.Text;

    //            HRTSer.Insert(HRTEnt);
    //        }

    //    }

    //    LoadData();



    //}

    protected void gridRoomType_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow && (e.Row.RowState & DataControlRowState.Edit) == 0)

        {
            Label lblStatusG = (Label)e.Row.FindControl("lblStatusG");

            if (lblStatusG.Text == "1")
            {
                lblStatusG.Text = "Available";
            }
            else
            {
                lblStatusG.Text = "Unavailable";
            }
        }
    }

    protected void gridRoomType_RowCommand(object sender, GridViewCommandEventArgs e)
    {

        if (e.CommandName.Equals("view"))
        {
            GridViewRow gr = ((Button)e.CommandSource).Parent.Parent as GridViewRow;
            Label lblPkidG = gr.FindControl("lblPkidG") as Label;

            HRTEnt = new HOS_ROOM_TYPE();
            HRTEnt.PK_ID = lblPkidG.Text;
            HRTEnt = (HOS_ROOM_TYPE)HRTSer.GetSingle(HRTEnt);
            if (HRTEnt != null)
            {
                //lblPkidG.Text = HRTEnt.PK_ID;
                //lblRateG.Text = HRTEnt.RATE;
                //lblStatusG.SelectedValue = HRTEnt.STATUS;
                //lblDesG.Text = HRTEnt.DESCRIPTION;
                //txtTypeName.Text = HRTEnt.ROOM_TYPE_NAME;

            }
        }
    }

    protected void btnSaveH_Click(object sender, EventArgs e)
    {
        GridViewRow row = gridRoomType.HeaderRow;
        TextBox txtRoomTypeH = (TextBox)row.FindControl("txtRoomTypeH");
        TextBox txtdescH = (TextBox)row.FindControl("txtdescH");
        TextBox txtRateH = (TextBox)row.FindControl("txtRateH");
        DropDownList ddlStatusH = (DropDownList)row.FindControl("ddlStatusH");

        HRTEnt = new HOS_ROOM_TYPE();
        HRTEnt.ROOM_TYPE_NAME = txtRoomTypeH.Text;
        HRTEnt.DESCRIPTION = txtdescH.Text;
        HRTEnt.RATE = txtRateH.Text;
        HRTEnt.STATUS = ddlStatusH.SelectedValue;

        HRTSer.Insert(HRTEnt);
        LoadData();
    }


    protected void gridRoomType_RowEditing(object sender, GridViewEditEventArgs e)
    {
        gridRoomType.EditIndex = e.NewEditIndex;
        LoadData();
    }

    protected void gridRoomType_RowUpdating(object sender, GridViewUpdateEventArgs e)
    {
        GridViewRow row = gridRoomType.Rows[e.RowIndex];
        Label lblPkidE = (Label)row.FindControl("lblPkidE");
        TextBox txtRoomTypeE = (TextBox)row.FindControl("txtRoomTypeE");
        TextBox txtdescE = (TextBox)row.FindControl("txtdescE");
        TextBox txtRateE = (TextBox)row.FindControl("txtRateE");
        DropDownList ddlStatusG = (DropDownList)row.FindControl("ddlStatusG");

        HRTEnt = new HOS_ROOM_TYPE();
        HRTSer = new HOS_ROOM_TYPEService();

        HRTEnt.PK_ID = lblPkidE.Text;
        HRTEnt.ROOM_TYPE_NAME = txtRoomTypeE.Text;
        HRTEnt.DESCRIPTION = txtdescE.Text;
        HRTEnt.RATE = txtRateE.Text;
        HRTEnt.STATUS = ddlStatusG.SelectedValue;

        if (HRTEnt.PK_ID == "")
        {
            lblmsg.Visible = true;
            lblmsg.Text = "Insert Value First";
        }
        else
        {
            HRTSer.Update(HRTEnt);

            gridRoomType.EditIndex = -1;

            LoadData();
        }
    }

    protected void gridRoomType_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
    {
        gridRoomType.EditIndex = -1;
        LoadData();
    }


}