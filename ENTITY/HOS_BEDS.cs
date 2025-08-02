using System;
using System.Collections.Generic;
using System.Text;
using Entity.Framework;

namespace Entity.Components
{
    public class HOS_BEDS: Entity.Framework.EntityBase
    {
		private string _pK_ID;
		private string _bED_NO;
		private string _rOOM_ID;
        private string _iS_OCCUPIED;
        private string _sTATUS;


        


       

        public string PK_ID
        {
            get
            {
                return _pK_ID;
            }

            set
            {
                _pK_ID = value;
            }
        }

        public string BED_NO
        {
            get
            {
                return _bED_NO;
            }

            set
            {
                _bED_NO = value;
            }
        }

        public string ROOM_ID
        {
            get
            {
                return _rOOM_ID;
            }

            set
            {
                _rOOM_ID = value;
            }
        }

        public string IS_OCCUPIED
        {
            get
            {
                return _iS_OCCUPIED;
            }

            set
            {
                _iS_OCCUPIED = value;
            }
        }
        public string STATUS
        {
            get
            {
                return _sTATUS;
            }

            set
            {
                _sTATUS = value;
            }
        }

        #region Methods

        public HOS_BEDS()
            : base(string.Empty)
        {
        }
        #endregion
    }
}
	