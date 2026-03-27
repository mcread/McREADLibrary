using System;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;
using System.Collections.Generic;
using System.ComponentModel;
namespace Enterprise.Types.Generated.XPO.Payroll
{

    public partial class PayrollPeriod
    {


        public static PayrollPeriod GetByPeriod(DateTime Id, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            return session.GetObjectByKey(typeof(PayrollPeriod), Id) as PayrollPeriod;
        }

        public static PayrollPeriod GetByPeriod_Id(int Period_Id, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            XPCollection PayrollPeriod = new XPCollection(session, typeof(PayrollPeriod), CriteriaOperator.Parse("Period_Id=" + Period_Id.ToString()));
            if (PayrollPeriod.Count == 1)
                return PayrollPeriod[0] as PayrollPeriod;
            else
                return null;
        }

        public PayrollPeriod(): base(new Session()) { }

        public PayrollPeriod(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

}
