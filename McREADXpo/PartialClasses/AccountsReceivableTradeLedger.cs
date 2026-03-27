using System;
using System.Collections;
using System.Linq;
using System.Text;
using DevExpress.Xpo ;
using DevExpress.Data.Filtering ;

namespace Enterprise.Types.GeneratedTypes.XPO
{
    public partial class AccountsReceivableTradeLedger
    {
        public AccountsReceivableTradeLedger Load(Int32 AccountsReceivableId)
        {
            return this.Session.GetObjectByKey(this.ClassInfo, AccountsReceivableId) as AccountsReceivableTradeLedger;

        }

        public static AccountsReceivableTradeLedger GetByAccountsReceivableTradeLedgerId(Int32 accountReceivableTradeLedgerId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            return session.GetObjectByKey(typeof(AccountsReceivableTradeLedger), accountReceivableTradeLedgerId, true) as AccountsReceivableTradeLedger;

        }
        public static XPCollection  GetByAccountsReceivableId(Int32 AccountReceivableId,  Session session=null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            string criteria = "AccountReceivableId=" + AccountReceivableId.ToString();
            string selectQry = "Select * from AccountsReceivableTradeLedger where " + criteria + " Order By AccountsReceivableTradeLedgerId";
            var  LedgerList = new XPCollection(session,typeof(AccountsReceivableTradeLedger), CriteriaOperator.Parse(criteria)); 
           // XPCollection AccountsReceivableTradeLedgerList = new XPCollection(new Session(), typeof(AccountsReceivableTradeLedger), CriteriaOperator.Parse(criteria));
            //AccountsReceivableTradeLedgerList.Sorting.Add(new SortProperty("AccountsReceivableTradeLedgerId", DevExpress.Xpo.DB.SortingDirection.Ascending));

            return LedgerList;
        }

        public XPCollection GetByAccountIdAndCustomerId(int accountId, int customerId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            string criteria = "AccountId=" + accountId.ToString() + " AND CustomerId=" + customerId.ToString();
            XPCollection accountsReceivableTradeLedgerList = new XPCollection(session, typeof(AccountsReceivableTradeLedger), CriteriaOperator.Parse(criteria),new SortProperty("AccountsReceivableTradeLedgerId", DevExpress.Xpo.DB.SortingDirection.Ascending));

            return accountsReceivableTradeLedgerList;
        }


        public static AccountsReceivableTradeLedger GetByDocumentId(Int32 documentId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            string criteria = "DocumentId=" + documentId.ToString();
            XPCollection AccountsReceivableTradeLedgerList = new XPCollection(new Session(), typeof(AccountsReceivableTradeLedger), CriteriaOperator.Parse(criteria));
            if (AccountsReceivableTradeLedgerList.Count > 0)
                return AccountsReceivableTradeLedgerList[0] as AccountsReceivableTradeLedger;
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
