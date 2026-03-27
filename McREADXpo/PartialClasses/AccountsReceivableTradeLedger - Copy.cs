using System;
using System.Collections;
using System.Linq;
using System.Text;
using DevExpress.Xpo ;
using DevExpress.Data.Filtering ;

namespace Enterprise.Types.GeneratedTypes.XPO
{
    public partial class AccountsPayableTradeLedger
    {
        public AccountsPayableTradeLedger Load(Int32 AccountsPayableId)
        {
            return this.Session.GetObjectByKey(this.ClassInfo, AccountsPayableId) as AccountsPayableTradeLedger;

        }


        public static AccountsPayableTradeLedger GetByDocumentId(Int32 documentId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            string criteria = "DocumentId=" + documentId.ToString();
            XPCollection AccountsPayableTradeLedgerList = new XPCollection(session, typeof(AccountsPayableTradeLedger), CriteriaOperator.Parse(criteria));
            if (AccountsPayableTradeLedgerList.Count > 0)
                return AccountsPayableTradeLedgerList[0] as AccountsPayableTradeLedger;
            return null;
        }

        public static XPCollection  GetByAccountsPayableId(Int32 AccountPayableId,  Session session=null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            string criteria = "AccountPayableId=" + AccountPayableId.ToString();
            string selectQry = "Select * from AccountsPayableTradeLedger where " + criteria + " Order By AccountsPayableTradeLedgerId";
            var  LedgerList = new XPCollection(session,typeof(AccountsPayableTradeLedger), CriteriaOperator.Parse(criteria)); 
           // XPCollection AccountsPayableTradeLedgerList = new XPCollection(new Session(), typeof(AccountsPayableTradeLedger), CriteriaOperator.Parse(criteria));
            //AccountsPayableTradeLedgerList.Sorting.Add(new SortProperty("AccountsPayableTradeLedgerId", DevExpress.Xpo.DB.SortingDirection.Ascending));

            return LedgerList;
        }

        public XPCollection GetByAccountIdAndCustomerId(int accountId, int customerId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            string criteria = "AccountId=" + accountId.ToString() + " AND CustomerId=" + customerId.ToString();
            XPCollection accountsPayableTradeLedgerList = new XPCollection(session, typeof(AccountsPayableTradeLedger), CriteriaOperator.Parse(criteria),new SortProperty("AccountsPayableTradeLedgerId", DevExpress.Xpo.DB.SortingDirection.Ascending));

            return accountsPayableTradeLedgerList;
        }      
    }
}
