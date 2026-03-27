using DevExpress.Data.Filtering;
using DevExpress.Xpo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Enterprise.Types.GeneratedTypes.XPO
{
    public partial class CashCount
    {


        public static CashCount GetByCashCountId(Int32 id, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            return session.GetObjectByKey(typeof(CashCount), id, true) as CashCount;

        }

        public static XPCollection GetByPersonnelId(int personnelId, Session session = null)
        {

            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

             string criteria = "PersonnelId=" + personnelId.ToString();

            return new XPCollection(session, typeof(CashCount), CriteriaOperator.Parse(criteria));
        }

        public static XPCollection GetByCashRegisterId(int personnelId, Session session = null)
        {

            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            string criteria = "CashRegisterId=" + personnelId.ToString();

            return new XPCollection(session, typeof(CashCount), CriteriaOperator.Parse(criteria));
        }
    }
}
