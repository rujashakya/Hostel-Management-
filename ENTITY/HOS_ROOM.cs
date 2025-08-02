using System;
using System.Collections.Generic;
using System.Text;
using Entity.Framework;

namespace Entity.Components
{
    public class HOS_ROOM : Entity.Framework.EntityBase
    {
		private string _pK_ID;
        private string _rOOM_NO;
        private string _rOOM_TYPE_ID;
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

        public string ROOM_TYPE_ID
        {
            get
            {
                return _rOOM_TYPE_ID;
            }

            set
            {
                _rOOM_TYPE_ID = value;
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

        public string ROOM_NO
        {
            get
            {
                return _rOOM_NO;
            }

            set
            {
                _rOOM_NO = value;
            }
        }

        #region Methods

        public HOS_ROOM()
            : base(string.Empty)
        {
        }
        #endregion
    }
}
	