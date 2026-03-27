using System;
using DevExpress.Xpo;
using DevExpress.Xpo.Metadata;
using DevExpress.Data.Filtering;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;
using DevExpress.Xpo.DB;

namespace Enterprise.Types.Generated.XPO.Timekeeping
{

    public partial class ForgotToTimeReason
    {
        public ForgotToTimeReason() : base(new Session()) { }
        public ForgotToTimeReason(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }

        public static ForgotToTimeReason GetByForgotToTimeReasonId(int ForgotToTimeReasonId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            return session.GetObjectByKey(typeof(ForgotToTimeReason), ForgotToTimeReasonId) as ForgotToTimeReason;
        }

        public static XPDataView GetForgotToTimeReasonsLookUp(Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            XPDataView xpd = null;
            if (ForgotToTimeReason.GetRowCount() > 0)
            {
                SelectedData resultSet = session.ExecuteQuery("SELECT ForgotToTimeReason.Description, ForgotToTimeReason.ReasonId FROM ForgotToTimeReason  ORDER BY Description");

                xpd = new XPDataView();
                xpd.AddProperty("Description", typeof(string));
                xpd.AddProperty("ReasonId", typeof(int));
                xpd.LoadData(resultSet);
            }
            return xpd;
        }

        public static int GetRowCount(Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            var rowCount = session.ExecuteScalar("Select Count(*) from ForgotToTimeReason");
            return Convert.ToInt32(rowCount);
        }
    }

}
