using System;
using System.Collections.Generic;
using System.Text;
using Entity.Framework;

namespace Entity.Components
{
    public class HOS_ROOM_TYPE : Entity.Framework.EntityBase
    {
		private string _pK_ID;
		private string _rOOM_TYPE_NAME;
		private string _dESCRIPTION;
        private string _rATE;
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

        public string ROOM_TYPE_NAME
        {
            get
            {
                return _rOOM_TYPE_NAME;
            }

            set
            {
                _rOOM_TYPE_NAME = value;
            }
        }

        public string DESCRIPTION
        {
            get
            {
                return _dESCRIPTION;
            }

            set
            {
                _dESCRIPTION = value;
            }
        }

        public string RATE
        {
            get
            {
                return _rATE;
            }

            set
            {
                _rATE = value;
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

        public HOS_ROOM_TYPE()
            : base(string.Empty)
        {
        }
        #endregion
       
    }
}
	