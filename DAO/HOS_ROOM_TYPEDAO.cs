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
    public class HOS_ROOM_TYPEDAO : DataAccess.Framework.AbstractDAO
    {
        #region Constructor
        public HOS_ROOM_TYPEDAO()
        {

        }
        #endregion

        #region Override Properties
        protected override string SelectCommand
        {
            get
            {
                return "PKJ_HOSTEL_SELECT.SELECT_HOS_ROOM_TYPE";
            }
        }

        protected override string InsertCommand
        {
            get
            {
                return "PKJ_HOSTEL_MODIFY.MODIFY_HOS_ROOM_TYPE";
            }
        }

        protected override string UpdateCommand
        {
            get
            {
                return "PKJ_HOSTEL_MODIFY.MODIFY_HOS_ROOM_TYPE";
            }
        }

        protected override string DeleteCommand
        {
            get
            {
                return "PKJ_HOSTEL_MODIFY.MODIFY_HOS_ROOM_TYPE";
            }
        }
        #endregion
	
		#region Overridden Methods
		
        protected override EntityBase CreateAndBuildEntity(DataHelper.Framework.SafeDataReader dr)
        {
			HOS_ROOM_TYPE theEntity = new HOS_ROOM_TYPE();
	
			theEntity.PK_ID = !dr.IsDBNull(0) ? dr.GetValue(0).ToString() : string.Empty;
	
			theEntity.ROOM_TYPE_NAME = !dr.IsDBNull(1) ? dr.GetValue(1).ToString() : string.Empty;
	
			theEntity.DESCRIPTION = !dr.IsDBNull(2) ? dr.GetValue(2).ToString() : string.Empty;

            theEntity.RATE = !dr.IsDBNull(3) ? dr.GetValue(3).ToString() : string.Empty;

            theEntity.STATUS = !dr.IsDBNull(4) ? dr.GetValue(4).ToString() : string.Empty;

            return  theEntity;
		}
	
		protected override IDbDataParameter[] CreateSelectParameters(EntityBase anEntity)
        {
            HOS_ROOM_TYPE theEntity = (HOS_ROOM_TYPE)anEntity;
			List<IDbDataParameter> cmdParams = new List<IDbDataParameter>();
	
			if(!string.IsNullOrEmpty(theEntity.PK_ID))
				cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_PK_ID",theEntity.PK_ID));
	
			if(!string.IsNullOrEmpty(theEntity.ROOM_TYPE_NAME))
				cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_ROOM_TYPE_NAME", theEntity.ROOM_TYPE_NAME));
	
			if(!string.IsNullOrEmpty(theEntity.DESCRIPTION))
				cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_DESCRIPTION", theEntity.DESCRIPTION));

            if (!string.IsNullOrEmpty(theEntity.RATE))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_RATE", theEntity.RATE));

            if (!string.IsNullOrEmpty(theEntity.STATUS))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_STATUS", theEntity.STATUS));

            cmdParams.Add(DataAccessFactory.CreateDataParameter("Result", ""));
            return cmdParams.ToArray();
        }
	
		protected override IDbDataParameter[] CreateInsertParameters(EntityBase anEntity)
        {
            HOS_ROOM_TYPE theEntity = (HOS_ROOM_TYPE)anEntity;
            List<IDbDataParameter> cmdParams = new List<IDbDataParameter>();
            cmdParams.Add(DataAccessFactory.CreateDataParameter("transmode","i"));

            if (!string.IsNullOrEmpty(theEntity.PK_ID))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_PK_ID", theEntity.PK_ID));

            if (!string.IsNullOrEmpty(theEntity.ROOM_TYPE_NAME))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_ROOM_TYPE_NAME", theEntity.ROOM_TYPE_NAME));

            if (!string.IsNullOrEmpty(theEntity.DESCRIPTION))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_DESCRIPTION", theEntity.DESCRIPTION));

            if (!string.IsNullOrEmpty(theEntity.RATE))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_RATE", theEntity.RATE));

            if (!string.IsNullOrEmpty(theEntity.STATUS))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_STATUS", theEntity.STATUS));

            cmdParams.Add(DataAccessFactory.CreateDataParameter("errmsg", ""));
			return cmdParams.ToArray();
        }
	
		protected override IDbDataParameter[] CreateUpdateParameters(EntityBase anEntity)
        {
            HOS_ROOM_TYPE theEntity = (HOS_ROOM_TYPE)anEntity;
            List<IDbDataParameter> cmdParams = new List<IDbDataParameter>();
            cmdParams.Add(DataAccessFactory.CreateDataParameter("transmode","u"));

            if (!string.IsNullOrEmpty(theEntity.PK_ID))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_PK_ID", theEntity.PK_ID));

            if (!string.IsNullOrEmpty(theEntity.ROOM_TYPE_NAME))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_ROOM_TYPE_NAME", theEntity.ROOM_TYPE_NAME));

            if (!string.IsNullOrEmpty(theEntity.DESCRIPTION))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_DESCRIPTION", theEntity.DESCRIPTION));

            if (!string.IsNullOrEmpty(theEntity.RATE))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_RATE", theEntity.RATE));

            if (!string.IsNullOrEmpty(theEntity.STATUS))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_STATUS", theEntity.STATUS));

            cmdParams.Add(DataAccessFactory.CreateDataParameter("errmsg", ""));
			return cmdParams.ToArray();
        }
	
		protected override IDbDataParameter[] CreateDeleteParameters(EntityBase anEntity)
        {
            HOS_ROOM_TYPE theEntity = (HOS_ROOM_TYPE)anEntity;
            List<IDbDataParameter> cmdParams = new List<IDbDataParameter>();
            cmdParams.Add(DataAccessFactory.CreateDataParameter("transmode","d"));

            if (!string.IsNullOrEmpty(theEntity.PK_ID))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_PK_ID", theEntity.PK_ID));

            if (!string.IsNullOrEmpty(theEntity.ROOM_TYPE_NAME))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_ROOM_TYPE_NAME", theEntity.ROOM_TYPE_NAME));

            if (!string.IsNullOrEmpty(theEntity.DESCRIPTION))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_DESCRIPTION", theEntity.DESCRIPTION));

            if (!string.IsNullOrEmpty(theEntity.RATE))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_RATE", theEntity.RATE));

            if (!string.IsNullOrEmpty(theEntity.STATUS))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_STATUS", theEntity.STATUS));

            cmdParams.Add(DataAccessFactory.CreateDataParameter("errmsg", ""));
			return cmdParams.ToArray();
		}
	
		#endregion
    }
}

	