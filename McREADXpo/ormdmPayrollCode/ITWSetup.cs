using System;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;
namespace Enterprise.Types.Generated.XPO.Enterprise.Payroll
{

    public partial class ITWSetup
    {
        public static ITWSetup GetByPayTypeAndExemptionCodeAndSalary(Session session,string payType,decimal netsalary,string taxExemptionCode)
        {
            BinaryOperator op1 = new BinaryOperator("CompoundKey1.PayType", payType, BinaryOperatorType.Equal);
            BinaryOperator op2 = new BinaryOperator("CompoundKey1.TaxExemptionCode", taxExemptionCode, BinaryOperatorType.Equal);
            BetweenOperator betweenOp = new BetweenOperator(netsalary, "CompoundKey1.MinimumSalary", "CompoundKey1.MaximumSalary");
            var itwlist = new XPCollection(session, typeof(ITWSetup), GroupOperator.Combine(GroupOperatorType.And, op1, betweenOp));
            if (itwlist.Count == 1)
                return itwlist[0] as ITWSetup;
            else
                return null;
                
        }
        public ITWSetup(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

}
