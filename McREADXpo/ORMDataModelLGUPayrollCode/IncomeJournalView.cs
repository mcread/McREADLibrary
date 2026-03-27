using System;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;
using System.Collections.Generic;
using System.ComponentModel;
namespace Enterprise.Types.Generated.XPO.Payroll
{

    public partial class IncomeJournalView
    {
        public IncomeJournalView(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }

        public static IncomeJournalView GetByPayrollSessionId(int v)
        {
            throw new NotImplementedException();
        }
    }

}
