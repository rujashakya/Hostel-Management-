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
    public class HOS_BEDSDAO : DataAccess.Framework.AbstractDAO
    {
        #region Constructor
        public HOS_BEDSDAO()
        {

        }
        #endregion

        #region Override Properties
        protected override string SelectCommand
        {
            get
            {
                return "PKJ_HOSTEL_SELECT.SELECT_HOS_BED";
            }
        }

        protected override string InsertCommand
        {
            get
            {
                return "PKJ_HOSTEL_MODIFY.MODIFY_HOS_BED";
            }
        }

        protected override string UpdateCommand
        {
            get
            {
                return "PKJ_HOSTEL_MODIFY.MODIFY_HOS_BED";
            }
        }

        protected override string DeleteCommand
        {
            get
            {
                return "PKJ_HOSTEL_MODIFY.MODIFY_HOS_BED";
            }
        }
        #endregion
	
		#region Overridden Methods
		
        protected override EntityBase CreateAndBuildEntity(DataHelper.Framework.SafeDataReader dr)
        {
			HOS_BEDS theEntity = new HOS_BEDS();
	
			theEntity.PK_ID = !dr.IsDBNull(0) ? dr.GetValue(0).ToString() : string.Empty;
            theEntity.ROOM_ID = !dr.IsDBNull(1) ? dr.GetValue(1).ToString() : string.Empty;


            theEntity.BED_NO = !dr.IsDBNull(2) ? dr.GetValue(2).ToString() : string.Empty;
	

            theEntity.IS_OCCUPIED = !dr.IsDBNull(3) ? dr.GetValue(3).ToString() : string.Empty;

            theEntity.STATUS = !dr.IsDBNull(4) ? dr.GetValue(4).ToString() : string.Empty;



            return theEntity;
		}
	
		protected override IDbDataParameter[] CreateSelectParameters(EntityBase anEntity)
        {
            HOS_BEDS theEntity = (HOS_BEDS)anEntity;
			List<IDbDataParameter> cmdParams = new List<IDbDataParameter>();
	
			if(!string.IsNullOrEmpty(theEntity.PK_ID))
				cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_PK_ID",theEntity.PK_ID));


            if (!string.IsNullOrEmpty(theEntity.ROOM_ID))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_ROOM_ID", theEntity.ROOM_ID));

            if (!string.IsNullOrEmpty(theEntity.BED_NO))
				cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_BED_NO", theEntity.BED_NO));
	

            if (!string.IsNullOrEmpty(theEntity.IS_OCCUPIED))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_IS_OCCUPIED", theEntity.IS_OCCUPIED));

            if (!string.IsNullOrEmpty(theEntity.STATUS))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_STATUS", theEntity.STATUS));

            cmdParams.Add(DataAccessFactory.CreateDataParameter("Result", ""));
            return cmdParams.ToArray();
        }
	
		protected override IDbDataParameter[] CreateInsertParameters(EntityBase anEntity)
        {
            HOS_BEDS theEntity = (HOS_BEDS)anEntity;
            List<IDbDataParameter> cmdParams = new List<IDbDataParameter>();
            cmdParams.Add(DataAccessFactory.CreateDataParameter("transmode","i"));

            if (!string.IsNullOrEmpty(theEntity.PK_ID))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_PK_ID", theEntity.PK_ID));


            if (!string.IsNullOrEmpty(theEntity.ROOM_ID))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_ROOM_ID", theEntity.ROOM_ID));

            if (!string.IsNullOrEmpty(theEntity.BED_NO))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_BED_NO", theEntity.BED_NO));


            if (!string.IsNullOrEmpty(theEntity.IS_OCCUPIED))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_IS_OCCUPIED", theEntity.IS_OCCUPIED));

            if (!string.IsNullOrEmpty(theEntity.STATUS))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_STATUS", theEntity.STATUS));


            cmdParams.Add(DataAccessFactory.CreateDataParameter("errmsg", ""));
			return cmdParams.ToArray();
        }
	
		protected override IDbDataParameter[] CreateUpdateParameters(EntityBase anEntity)
        {
            HOS_BEDS theEntity = (HOS_BEDS)anEntity;
            List<IDbDataParameter> cmdParams = new List<IDbDataParameter>();
            cmdParams.Add(DataAccessFactory.CreateDataParameter("transmode","u"));

            if (!string.IsNullOrEmpty(theEntity.PK_ID))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_PK_ID", theEntity.PK_ID));


            if (!string.IsNullOrEmpty(theEntity.ROOM_ID))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_ROOM_ID", theEntity.ROOM_ID));

            if (!string.IsNullOrEmpty(theEntity.BED_NO))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_BED_NO", theEntity.BED_NO));


            if (!string.IsNullOrEmpty(theEntity.IS_OCCUPIED))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_IS_OCCUPIED", theEntity.IS_OCCUPIED));

            if (!string.IsNullOrEmpty(theEntity.STATUS))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_STATUS", theEntity.STATUS));


            cmdParams.Add(DataAccessFactory.CreateDataParameter("errmsg", ""));
			return cmdParams.ToArray();
        }
	
		protected override IDbDataParameter[] CreateDeleteParameters(EntityBase anEntity)
        {
            HOS_BEDS theEntity = (HOS_BEDS)anEntity;
            List<IDbDataParameter> cmdParams = new List<IDbDataParameter>();
            cmdParams.Add(DataAccessFactory.CreateDataParameter("transmode","d"));

            if (!string.IsNullOrEmpty(theEntity.PK_ID))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_PK_ID", theEntity.PK_ID));


            if (!string.IsNullOrEmpty(theEntity.ROOM_ID))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_ROOM_ID", theEntity.ROOM_ID));

            if (!string.IsNullOrEmpty(theEntity.BED_NO))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_BED_NO", theEntity.BED_NO));


            if (!string.IsNullOrEmpty(theEntity.IS_OCCUPIED))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_IS_OCCUPIED", theEntity.IS_OCCUPIED));

            if (!string.IsNullOrEmpty(theEntity.STATUS))
                cmdParams.Add(DataAccessFactory.CreateDataParameter("VAR_STATUS", theEntity.STATUS));

            cmdParams.Add(DataAccessFactory.CreateDataParameter("errmsg", ""));
			return cmdParams.ToArray();
		}
	
		#endregion
    }
}

	