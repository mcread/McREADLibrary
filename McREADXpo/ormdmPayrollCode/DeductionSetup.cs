using System;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;
namespace Enterprise.Types.Generated.XPO.Enterprise.Payroll
{

    public partial class DeductionSetup
    {

        public static XPCollection GetAllFromDeductionSetup(Session session)
        {
            return new XPCollection(session, typeof(DeductionSetup));

        }

        public static DeductionSetup GetByDeductionSetupId( System.String deductionSetup_ID, Session session)
        {
            return session.GetObjectByKey(typeof(DeductionSetup), deductionSetup_ID) as DeductionSetup;
        }

        public DeductionSetup(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

}
