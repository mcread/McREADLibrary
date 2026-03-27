using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DevExpress.Xpo ;
using DevExpress.Data.Filtering ;

namespace Enterprise.Types.GeneratedTypes.XPO
{
    public partial class BeginningBalance
    {

        public static XPCollection GetAll(Session session = null)
        {

            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            // string criteria = "VoucherId=" + VoucherId.ToString();

            return new XPCollection(session, typeof(BeginningBalance));
        }

        // Fields...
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


        public BeginningBalance Load(Int32 beginningBalanceId)
        {
            return this.Session.GetObjectByKey(this.ClassInfo, beginningBalanceId) as BeginningBalance;

        }

        public static BeginningBalance GetByAccountBalanceId(Int32 id, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}
            return session.GetObjectByKey(typeof(BeginningBalance), id) as BeginningBalance;
        }

        public BeginningBalance GetByAccountIdAndCustomerId(int accountId, int customerId)
        {
            string criteria = "AccountId=" + accountId.ToString() + " AND CustomerId=" + customerId.ToString();
            XPCollection beginningBalanceList = new XPCollection(new Session(), typeof(BeginningBalance), CriteriaOperator.Parse(criteria));

            return beginningBalanceList[0] as BeginningBalance;
        }


        public BeginningBalance GetByAccountIdAndProviderId(int accountId, int providerId)
        {
            string criteria = "AccountId=" + accountId.ToString() + " AND ProviderId=" + providerId.ToString();
            XPCollection beginningBalanceList = new XPCollection(new Session(), typeof(BeginningBalance), CriteriaOperator.Parse(criteria));

            if (beginningBalanceList.Count  !=0)
                return beginningBalanceList[0] as BeginningBalance;
            else
                return null;
        }

        public BeginningBalance GetByAccountIdAndContactId(int accountId, int  contactId)
        {
            string criteria = "AccountId=" + accountId.ToString() + " AND ContactId=" + contactId.ToString();
            XPCollection beginningBalanceList = new XPCollection(new Session(), typeof(BeginningBalance), CriteriaOperator.Parse(criteria));

            return beginningBalanceList[0] as BeginningBalance;
        }
 
    public BeginningBalance GetByAccountIdAndPersonnelId(int accountId, int personnelId)
        {
            string criteria = "AccountId=" + accountId.ToString() + " AND PersonnelId=" + personnelId.ToString();
            XPCollection beginningBalanceList = new XPCollection(new Session(), typeof(BeginningBalance), CriteriaOperator.Parse(criteria));

            return beginningBalanceList[0] as BeginningBalance;
        }


    }
}
