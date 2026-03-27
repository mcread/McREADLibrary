using System;
using System.Collections;
using System.Linq;
using System.Text;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;

namespace Enterprise.Types.GeneratedTypes.XPO
{
    public partial class AccountingPeriod
    {
        public AccountingPeriod Load(Int32 AccountingPeriodId)
        {
            return this.Session.GetObjectByKey(this.ClassInfo, AccountingPeriodId) as AccountingPeriod;
        }

      
        public static AccountingPeriod GetActivePeriod(Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}
            string criteria = " IsActive=1";

            XPCollection accountingPeriodList = new XPCollection(session, typeof(AccountingPeriod), CriteriaOperator.Parse(criteria));

            if (accountingPeriodList.Count > 0)
                return accountingPeriodList[0] as AccountingPeriod;
            else
                return null;
        }

    }
}
