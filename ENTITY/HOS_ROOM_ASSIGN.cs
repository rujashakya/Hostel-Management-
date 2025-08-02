using System;
using System.Collections.Generic;
using System.Text;
using Entity.Framework;

namespace Entity.Components
{
    public class HOS_ROOM_ASSIGN : Entity.Framework.EntityBase
    {
		private string _pK_ID;
        private string _sTUDENT_iD;
        private string _rOOM_nO;
        private string _bED_nO;
        private string _aSSIGNED_dATE;
        private string _aSSIGNEDTILL_dATE;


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

        public string STUDENT_ID
        {
            get
            {
                return _sTUDENT_iD;
            }

            set
            {
                _sTUDENT_iD = value;
            }
        }

        public string ROOM_NO
        {
            get
            {
                return _rOOM_nO;
            }

            set
            {
                _rOOM_nO = value;
            }
        }


        public string BED_NO
        {
            get
            {
                return _bED_nO;
            }

            set
            {
                _bED_nO = value;
            }
        }


        public string ASSIGNED_DATE
        {
            get
            {
                return _aSSIGNED_dATE;
            }

            set
            {
                _aSSIGNED_dATE = value;
            }
        }

        public string ASSIGNEDTILL_DATE
        {
            get
            {
                return _aSSIGNEDTILL_dATE;
            }

            set
            {
                _aSSIGNEDTILL_dATE = value;
            }
        }

        #region Methods

        public HOS_ROOM_ASSIGN()
            : base(string.Empty)
        {
        }
        #endregion
    }
}
	