using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;

namespace Enterprise.Types.GeneratedTypes.XPO
{
    public partial class AccountsPayableNonTradeLedger
    {

        public AccountsPayableNonTradeLedger Load(Int32 AccountsPayableTradeLedgerId)
        {
            return this.Session.GetObjectByKey(this.ClassInfo, AccountsPayableTradeLedgerId, true) as AccountsPayableNonTradeLedger;

        }
        
        public static AccountsPayableNonTradeLedger GetByDocumentId(Int32 documentId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            string criteria = "DocumentId=" + documentId.ToString();
            XPCollection AccountsPayableNonTradeLedgerList = new XPCollection(new Session(), typeof(AccountsPayableNonTradeLedger), CriteriaOperator.Parse(criteria));
            if (AccountsPayableNonTradeLedgerList.Count > 0)
                return AccountsPayableNonTradeLedgerList[0] as AccountsPayableNonTradeLedger;
            return null;
        }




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
