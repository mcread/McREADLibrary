using System;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;
using System.Collections.Generic;
using System.ComponentModel;
namespace Enterprise.Types.Generated.XPO.Payroll
{

    public partial class PayrollSessionsView
    {
        public PayrollSessionsView(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }

        public static PayrollSessionsView GetByPayrollSessionId(int id, Session session=null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }


            string WhereClause = " Payroll_Id=" + id.ToString();
            string strFields = TypesHelper.GetObjectPropertiesAsStringList(typeof(PayrollSessionsView), session);

            string strSQL = "SELECT " + strFields + " FROM PayrollSessionsView ";

            if (WhereClause != null)
                strSQL += " WHERE " + WhereClause;

            var paySessions = session.GetObjectsFromQuery<PayrollSessionsView>(strSQL);

            PayrollSessionsView paySessionLog = null;

            if (paySessions.Count == 1)
                foreach (PayrollSessionsView doc in paySessions)
                {
                    paySessionLog = doc as PayrollSessionsView;
                    break;
                }
            return paySessionLog;
        }
    }

}
