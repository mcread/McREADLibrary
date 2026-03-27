using System;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;
using System.Collections.Generic;
using System.ComponentModel;
namespace Enterprise.Types.Generated.XPO.Payroll
{

    public partial class FinalTaxSetup
    {

        public static FinalTaxSetup GetByIncomeRange(decimal salary,Session session=null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            decimal annualIncome = salary * 12;

            var hdmflist = new XPCollection(session, typeof(FinalTaxSetup), CriteriaOperator.Parse(string.Format("MinimumTaxableAmount > {0} AND MaximumTaxableAmount <={0}", salary)));
            if (hdmflist.Count == 1)
                return hdmflist[0] as FinalTaxSetup;
            else
                return null;
        }


        public FinalTaxSetup(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

}
