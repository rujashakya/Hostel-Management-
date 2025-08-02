using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Entity.Components;
using Service.Components;


public partial class Hostel_MasterData_RoomAssign : System.Web.UI.Page
{
    HOS_ROOM_ASSIGN HRAEnt = new HOS_ROOM_ASSIGN();
    HOS_ROOM_ASSIGNService HRASer = new HOS_ROOM_ASSIGNService();

    HOS_ROOM HREnt = new HOS_ROOM();
    HOS_ROOMService HRSer = new HOS_ROOMService();

    HOS_BEDS HBEnt = new HOS_BEDS();
    HOS_BEDSService HBSer = new HOS_BEDSService();

    HelperFunction hf = new HelperFunction();


    protected void Page_Load(object sender, EventArgs e)
    {
       
    }

    protected void Load_roomid()
    {
        HREnt = new HOS_ROOM();
        ddlRoomId.DataSource = HRSer.dao.GetAll(HREnt);
        ddlRoomId.DataTextField = "ROOM_NO";
        ddlRoomId.DataValueField = "PK_ID";
        ddlRoomId.DataBind();
    }

    protected void Load_bedid()
    {
        HBEnt = new HOS_BEDS();
        ddlRoomId.DataSource = HBSer.dao.GetAll(HBEnt);
        ddlRoomId.DataTextField = "BED_NO";
        ddlRoomId.DataValueField = "PK_ID";
        ddlRoomId.DataBind();
    }

    protected void Load_grid()
    {
        HRAEnt = new HOS_ROOM_ASSIGN();
        gridroomassign.DataSource = HRASer.GetAll(HRAEnt);
        gridroomassign.DataBind();
    }

    protected void btnSaveRoomType_Click(object sender, EventArgs e)
    {

        HRAEnt = new HOS_ROOM_ASSIGN();
        HRAEnt.BED_NO = DdBedId.SelectedValue;
        HRAEnt.ROOM_NO = ddlRoomId.SelectedValue;
        HRAEnt.STUDENT_ID = txtStudentID.Text;
        HRAEnt.ASSIGNED_DATE = txtassigndate.Text;
        HRAEnt.ASSIGNEDTILL_DATE = txtcheckoutdate.Text;

        HRASer.Insert(HRAEnt);

    }

    protected void gridroomassign_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName.Equals("view"))
        {
            GridViewRow gr = ((Button)e.CommandSource).Parent.Parent as GridViewRow;
            Label lblPkidG = gr.FindControl("lblPkidG") as Label;

            HRAEnt = new HOS_ROOM_ASSIGN();
            HRAEnt.PK_ID = lblPkidG.Text;
            HRAEnt = (HOS_ROOM_ASSIGN)HRASer.GetSingle(HRAEnt);
            if( HRAEnt != null)
            {
                lblPkid.Text = HRAEnt.PK_ID;
                DdBedId.Text = HRAEnt.BED_NO;
                ddlRoomId.SelectedValue = HRAEnt.ROOM_NO;
                txtassigndate.Text = HRAEnt.ASSIGNED_DATE;
                txtcheckoutdate.Text = HRAEnt.ASSIGNEDTILL_DATE;
            }
        }
    }
}




