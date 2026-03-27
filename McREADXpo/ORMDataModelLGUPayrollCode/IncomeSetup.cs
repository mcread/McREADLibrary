using System;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;
using System.Collections.Generic;
using System.ComponentModel;
namespace Enterprise.Types.Generated.XPO.Payroll
{

    public partial class IncomeSetup
    {

        public static XPCollection GetAllFromIncomeSetup(Session session)
        {
            return new XPCollection(session, typeof(IncomeSetup));
        }

        public static IncomeSetup GetByIncomeId(Session session, string incomeId)
        {
            return session.GetObjectByKey(typeof(IncomeSetup), incomeId) as IncomeSetup;
        }

        public IncomeSetup(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

}
