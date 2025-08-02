using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;

using DataAccess.Framework;
using DataHelper.Framework;
using Entity.Components;
using Entity.Framework;

namespace DataAccess.Components
{
    public class HOS_ROOMDAO : DataAccess.Framework.AbstractDAO
    {
        #region Constructor
        public HOS_ROOMDAO()
        {

        }
        #endregion

        #region Override Properties
        protected override string SelectCommand
        {
            get
            {
                return "PKJ_HOSTEL_SELECT.SELECT_HOS_ROOM";
            }
        }

        protected override string InsertCommand
        {
            get
            {
                return "PKJ_HOSTEL_MODIFY.MODIFY_HOS_ROOM";
            }
        }

        protected override string UpdateCommand
        {
            get
            {
                return "PKJ_HOSTEL_MODIFY.MODIFY_HOS_ROOM";
            }
        }

        protected override string DeleteCommand
        {
            get
            {
                return "PKJ_HOSTEL_MODIFY.MODIFY_HOS_ROOM";
            }
        }
        #endregion
	
		#region Overridden Methods
		
        protected override EntityBase CreateAndBuildEntity(DataHelper.Framework.SafeDataReader dr)
        {
			HOS_ROOM theEntity = new HOS_ROOM();
	
			theEntity.PK_ID = !dr.IsDBNull(0) ? dr.GetValue(0).ToString() : string.Empty;

            theEntity.ROOM_TYPE_ID = !dr.IsDBNull(1) ? dr.GetValue(1).ToString() : string.Empty;

            theEntity.ROOM_NO = !dr.IsDBNull(2) ? dr.GetValue(2).ToString() : string.Empty;

            theEntity.STATUS = !dr.IsDBNull(3) ? dr.GetValue(3).ToString() : string.Empty;

            return  theEntity;
		}
	
		protected override IDbDataParameter[] CreateSelectParameters(EntityBase anEntity)
        {
            HOS_ROOM theEntity = (HOS_ROOM)anEntity;
			List<IDbDataParameter> cmdParams = new List<IDbDataParameter>();
	
			if(!string.IsNullOrEmpty(theEntity.PK_ID))
				cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_PK_ID",theEntity.PK_ID));

            if (!string.IsNullOrEmpty(theEntity.ROOM_NO))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_ROOM_NO", theEntity.ROOM_NO));

            if (!string.IsNullOrEmpty(theEntity.ROOM_TYPE_ID))
				cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_ROOM_TYPE_ID", theEntity.ROOM_TYPE_ID));

            if (!string.IsNullOrEmpty(theEntity.STATUS))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_STATUS", theEntity.STATUS));

            cmdParams.Add(DataAccessFactory.CreateDataParameter("Result", ""));
            return cmdParams.ToArray();
        }
	
		protected override IDbDataParameter[] CreateInsertParameters(EntityBase anEntity)
        {
            HOS_ROOM theEntity = (HOS_ROOM)anEntity;
            List<IDbDataParameter> cmdParams = new List<IDbDataParameter>();
            cmdParams.Add(DataAccessFactory.CreateDataParameter("transmode","i"));

            if (!string.IsNullOrEmpty(theEntity.PK_ID))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_PK_ID", theEntity.PK_ID));

            if (!string.IsNullOrEmpty(theEntity.ROOM_NO))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_ROOM_NO", theEntity.ROOM_NO));

            if (!string.IsNullOrEmpty(theEntity.ROOM_TYPE_ID))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_ROOM_TYPE_ID", theEntity.ROOM_TYPE_ID));

            if (!string.IsNullOrEmpty(theEntity.STATUS))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_STATUS", theEntity.STATUS));

            cmdParams.Add(DataAccessFactory.CreateDataParameter("errmsg", ""));
			return cmdParams.ToArray();
        }
	
		protected override IDbDataParameter[] CreateUpdateParameters(EntityBase anEntity)
        {
            HOS_ROOM theEntity = (HOS_ROOM )anEntity;
            List<IDbDataParameter> cmdParams = new List<IDbDataParameter>();
            cmdParams.Add(DataAccessFactory.CreateDataParameter("transmode","u"));

            if (!string.IsNullOrEmpty(theEntity.PK_ID))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_PK_ID", theEntity.PK_ID));

            if (!string.IsNullOrEmpty(theEntity.ROOM_NO))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_ROOM_NO", theEntity.ROOM_NO));

            if (!string.IsNullOrEmpty(theEntity.ROOM_TYPE_ID))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_ROOM_TYPE_ID", theEntity.ROOM_TYPE_ID));

            if (!string.IsNullOrEmpty(theEntity.STATUS))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_STATUS", theEntity.STATUS));

            cmdParams.Add(DataAccessFactory.CreateDataParameter("errmsg", ""));
			return cmdParams.ToArray();
        }
	
		protected override IDbDataParameter[] CreateDeleteParameters(EntityBase anEntity)
        {
            HOS_ROOM theEntity = (HOS_ROOM)anEntity;
            List<IDbDataParameter> cmdParams = new List<IDbDataParameter>();
            cmdParams.Add(DataAccessFactory.CreateDataParameter("transmode","d"));

            if (!string.IsNullOrEmpty(theEntity.PK_ID))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_PK_ID", theEntity.PK_ID));

            if (!string.IsNullOrEmpty(theEntity.ROOM_NO))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_ROOM_NO", theEntity.ROOM_NO));

            if (!string.IsNullOrEmpty(theEntity.ROOM_TYPE_ID))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_ROOM_TYPE_ID", theEntity.ROOM_TYPE_ID));

            if (!string.IsNullOrEmpty(theEntity.STATUS))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_STATUS", theEntity.STATUS));

            cmdParams.Add(DataAccessFactory.CreateDataParameter("errmsg", ""));
			return cmdParams.ToArray();
		}
	
		#endregion
    }
}

	