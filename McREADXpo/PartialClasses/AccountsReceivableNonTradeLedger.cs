using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DevExpress.Xpo;

namespace Enterprise.Types.GeneratedTypes.XPO
{
    public partial class AccountsReceivableNonTradeLedger
    {

        // Fields...
        private string _ReferenceDoc;
        private int _VoucherId;
        private int _DocumentId;

        public int DocumentId
        {
            get
            {
                return _DocumentId;
            }
            set
            {
                SetPropertyValue("DocumentId", ref _DocumentId, value);
            }
        }


        public int VoucherId
        {
            get
            {
                return _VoucherId;
            }
            set
            {
                SetPropertyValue("VoucherId", ref _VoucherId, value);
            }
        }


        public string ReferenceDoc
        {
            get
            {
                return _ReferenceDoc;
            }
            set
            {
                SetPropertyValue("ReferenceDoc", ref _ReferenceDoc, value);
            }
        }
    }
}
