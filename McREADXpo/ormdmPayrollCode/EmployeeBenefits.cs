using System;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;
namespace Enterprise.Types.Generated.XPO.Enterprise.Payroll
{

    public partial class EmployeeBenefits
    {
        public static XPCollection GetByPayType(Session session, string payType)
        {
            var op = new BinaryOperator("PayType", payType, BinaryOperatorType.Equal);
            return new XPCollection(session, typeof(Types.Generated.XPO.Enterprise.Payroll.EmployeeBenefits), op );
        }


        public EmployeeBenefits(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

}
