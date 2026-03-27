using System;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;
using System.Collections.Generic;
using System.ComponentModel;
namespace Enterprise.Types.Generated.XPO.Payroll
{
    public partial class DeductionSetup
    {
        public static DeductionSetup GetByRptColumnName(string rptColumnName, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            string criteria = "RptColumnName='" + rptColumnName.ToString().Trim() + "'";
            DeductionSetup DeductionSetup = null;
            XPCollection DeductionSetupList = new XPCollection(session, typeof(DeductionSetup), CriteriaOperator.Parse(criteria));
            if (DeductionSetupList.Count > 0)
            {
                DeductionSetup = DeductionSetupList[0] as DeductionSetup;

                //if (DeductionSetup.ParentDeductionSetupCode != null)
                //    DeductionSetup = DeductionSetup.GetByItemCode(DeductionSetup.ParentDeductionSetupCode);

                return DeductionSetup;
            }
            else
                return null;
        }


        public DeductionSetup(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

}
