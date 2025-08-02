using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Entity.Components;
using Service.Components;
using Entity.Framework;


public partial class Hostel_MasterData_Beds : System.Web.UI.Page
{
    HOS_ROOM HREnt = new HOS_ROOM();
    HOS_ROOMService HRSer = new HOS_ROOMService();

    HOS_BEDS HBEnt = new HOS_BEDS();
    HOS_BEDSService HBSer = new HOS_BEDSService();

    EntityList theList = new EntityList();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            //Load_roomid();
            loadgrid();

        }
    }

    protected void loadgrid()
    {
        HBEnt = new HOS_BEDS();
        //gridbed.DataSource = HBSer.GetAll(HBEnt);
        //gridbed.DataBind();

        theList = HRSer.GetAll(HREnt);

        if (theList.Count == 0)
        {
            theList.Add(HREnt);
        }
        gridbed.DataSource = theList;
        gridbed.DataBind();

    }


    //protected void Load_roomid()
    //{
    //    HREnt = new HOS_ROOM();
    //    ddroomid.DataSource = HRSer.dao.GetAll(HREnt);
    //    ddroomid.DataTextField = "ROOM_NO";
    //    ddroomid.DataValueField = "PK_ID";
    //    ddroomid.DataBind();
    //}

    //protected void btmsubmit_Click(object sender, EventArgs e)
    //{
    //    if (lblPkid.Text == "")
    //    {
    //        HBEnt = new HOS_BEDS();
    //        HBEnt.ROOM_ID = ddroomid.SelectedValue;
    //        HBEnt.BED_NO = txtBedNo.Text;
    //        if (chkOccupied.Checked) { HBEnt.IS_OCCUPIED = "1"; }
    //        else
    //        {
    //            HBEnt.IS_OCCUPIED = "0";
    //        }
    //        HBEnt.STATUS = ddlStatus.SelectedValue;
    //        HBSer.Insert(HBEnt);
    //        loadgrid();


    //    }
    //    else
    //    {
    //        HBEnt = new HOS_BEDS();
    //        HBEnt.PK_ID = lblPkid.Text;
    //        HBEnt = (HOS_BEDS)HBSer.GetSingle(HBEnt);
    //        if (HBEnt != null)
    //        {
    //            HBEnt.ROOM_ID = ddroomid.SelectedValue;
    //            HBEnt.BED_NO = txtBedNo.Text;
    //            if (chkOccupied.Checked) { HBEnt.IS_OCCUPIED = "1"; }
    //            else
    //            {
    //                HBEnt.IS_OCCUPIED = "0";
    //            }
    //            HBEnt.STATUS = ddlStatus.SelectedValue;

    //            HRSer.Update(HREnt);

    //            loadgrid();

    //        }
    //    }
    //}

    protected void gridbed_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.Header)
        {
            DropDownList ddroomidH = (DropDownList)e.Row.FindControl("ddroomidH");

            HREnt = new HOS_ROOM();
            ddroomidH.DataSource = HRSer.GetAll(HREnt);
            ddroomidH.DataTextField = "ROOM_NO";
            ddroomidH.DataValueField = "PK_ID";
            ddroomidH.DataBind();
        }

        if (e.Row.RowType == DataControlRowType.DataRow && (e.Row.RowState & DataControlRowState.Edit) == 0)
        {
            Label lblStatusG = (Label)e.Row.FindControl("lblStatusG");
            Label lblRoomidG = (Label)e.Row.FindControl("lblRoomidG");
            Label lblIsOccupiedG = (Label)e.Row.FindControl("lblIsOccupiedG");
            Label lblShowRoomidG = (Label)e.Row.FindControl("lblShowRoomidG");


            if (lblIsOccupiedG.Text == "1")
            {
                lblIsOccupiedG.Text = "not occupied";
            }
            else
            {
                lblIsOccupiedG.Text = " occupied";

            }

            if (lblStatusG.Text == "1")
            {
                lblStatusG.Text = "Available";
            }
            else
            {
                lblStatusG.Text = "Unavailable";
            }

            HREnt = new HOS_ROOM();
            HREnt.PK_ID = lblRoomidG.Text;
            HREnt = (HOS_ROOM)HRSer.GetSingle(HREnt);
            if (HBEnt != null)
            {
                lblShowRoomidG.Text = HREnt.ROOM_NO;
            }
        }
        if (e.Row.RowType == DataControlRowType.DataRow && (e.Row.RowState & DataControlRowState.Edit) != 0)
        {
            DropDownList ddroomidE = (DropDownList)e.Row.FindControl("ddroomidE");

            HREnt = new HOS_ROOM();
            ddroomidE.DataSource = HRSer.GetAll(HREnt);
            ddroomidE.DataTextField = "ROOM_NO";
            ddroomidE.DataValueField = "PK_ID";
            ddroomidE.DataBind();
        }
    }




    protected void gridbed_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName.Equals("Show"))
        {
            GridViewRow gr = ((Button)e.CommandSource).Parent.Parent as GridViewRow;
            Label lblPkidG = gr.FindControl("lblPkidG") as Label;

            HBEnt = new HOS_BEDS();
            HBEnt.PK_ID = lblPkidG.Text;
            HBEnt = (HOS_BEDS)HBSer.GetSingle(HBEnt);
            if (HBEnt != null)
            {
                lblPkid.Text = HBEnt.PK_ID;
                ddroomid.SelectedValue = HBEnt.ROOM_ID;
                txtBedNo.Text = HBEnt.BED_NO;
                if (HBEnt.IS_OCCUPIED == "1")
                {
                    chkOccupied.Checked = true;
                }
                else
                {

                    chkOccupied.Checked = false;

                }
                ddlStatus.SelectedValue = HBEnt.STATUS;

            }
        }
    }

    protected void btnSaveH_Click(object sender, EventArgs e)
    {
        GridViewRow row = gridbed.HeaderRow;
        DropDownList ddroomidH = (DropDownList)row.FindControl("ddroomidH");
        TextBox txtBedNoH = (TextBox)row.FindControl("txtBedNoH");
        CheckBox chkOccupiedH = (CheckBox)row.FindControl("chkOccupiedH");
        DropDownList ddlStatusH = (DropDownList)row.FindControl("ddlStatusH");

        HBEnt = new HOS_BEDS();
        HBEnt.ROOM_ID = ddroomidH.SelectedValue;
        HBEnt.BED_NO = txtBedNoH.Text;
        HBEnt.STATUS = ddlStatusH.SelectedValue;
        if (chkOccupied.Checked)
        {
            HBEnt.IS_OCCUPIED = "1";
        }
        else
        {
            HBEnt.IS_OCCUPIED = "0";
        }


        HRSer.Insert(HBEnt);
        loadgrid();
    }

    protected void gridbed_RowEditing(object sender, GridViewEditEventArgs e)
    {
        gridbed.EditIndex = e.NewEditIndex;
        loadgrid();
    }

    protected void gridbed_RowUpdating(object sender, GridViewUpdateEventArgs e)
    {
        GridViewRow row = gridbed.Rows[e.RowIndex];
        Label lblPkidE = (Label)row.FindControl("lblPkidE");
        DropDownList ddroomidE = (DropDownList)row.FindControl("ddroomidE");
        TextBox txtBedNoE = (TextBox)row.FindControl("txtBedNoE");
        CheckBox chkOccupiedH = (CheckBox)row.FindControl("chkOccupiedE");
        DropDownList ddlStatusE = (DropDownList)row.FindControl("ddlStatusE");

        HBEnt = new HOS_BEDS();
        HBSer = new HOS_BEDSService();

        HBEnt.PK_ID = lblPkidE.Text;
        HBEnt.ROOM_ID = ddroomidE.SelectedValue;
        HBEnt.BED_NO = txtBedNoE.Text;
        HBEnt.STATUS = ddlStatusE.SelectedValue;
        if (chkOccupied.Checked)
        {
            HBEnt.IS_OCCUPIED = "1";
        }
        else
        {
            HBEnt.IS_OCCUPIED = "0";
        }

        if (HBEnt.PK_ID == "")
        {
            lblmsg.Visible = true;
            lblmsg.Text = "Insert Value First";
        }
        else
        {
            HRSer.Update(HREnt);

            gridbed.EditIndex = -1;

            loadgrid();
        }
    }
    

    protected void gridbed_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
    {
        gridbed.EditIndex = -1;
        loadgrid();
    }
}