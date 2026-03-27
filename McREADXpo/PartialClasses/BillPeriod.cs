using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;
using DevExpress.Xpo.DB;

namespace Enterprise.Types.GeneratedTypes.XPO.Billing
{
    public partial class BillPeriod
    {
        public BillPeriod Load(Int32 billPeriodId)
        {
            return this.Session.GetObjectByKey(this.ClassInfo, billPeriodId) as BillPeriod;
        }
        public static BillPeriod GetByBillPeriodId(Int32 billPeriodId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            return session.GetObjectByKey(typeof(BillPeriod), billPeriodId) as BillPeriod;

        }
        public static BillPeriod GetActivePeriod()
        {
            string criteria = "IsActive=1";
            XPCollection billList = new XPCollection(new Session(), typeof(BillPeriod), CriteriaOperator.Parse(criteria));
            if (billList.Count > 0)
                return billList[0] as BillPeriod;
            else
                return null;
        }
        public static XPCollection GetActivePeriods()
        {
            string criteria = "IsActive=1";
            XPCollection billList = new XPCollection(new Session(), typeof(BillPeriod), CriteriaOperator.Parse(criteria));
            if (billList.Count > 0)
                return billList;
            else
                return null;
        }


        public static int GetRowCount(Session session)
        {
            var rowCount = session.ExecuteScalar("Select Count(*) from BillPeriod");
            return Convert.ToInt32(rowCount);
        }

        public static int GetRowCount()
        {
            var rows = new Session().ExecuteScalar("SELECT COUNT(*) FROM BillPeriod");
            return Convert.ToInt32(rows);
        }

        public static SelectedData GetBillPeriods()
        {
            SelectedData resultSet = null;
            if (BillPeriod.GetRowCount() > 0)
            {
                resultSet = new Session().ExecuteQuery(" SELECT BillPeriodId,BillMonth,IsActive FROM BillPeriod ORDER BY BillPeriodId");

            }

            return resultSet;
        }
    }
}
