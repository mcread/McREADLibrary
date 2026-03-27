using System;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;
namespace Enterprise.Types.Generated.XPO.Enterprise.Payroll
{

    public partial class PhilHealth
    {

        public static PhilHealth GetBySalaryRange(Session session, decimal salary)
        {

            var op1 = new BinaryOperator("CompoundKey1.MinimumSalary", salary, BinaryOperatorType.GreaterOrEqual);
            var op2 = new BinaryOperator("CompoundKey1.MaximumSalary", salary, BinaryOperatorType.LessOrEqual);
            BetweenOperator between1 = new BetweenOperator(salary, new OperandProperty("CompoundKey1.MinimumSalary"), new OperandProperty("CompoundKey1.MaximumSalary"));

            var phiclist = new XPCollection(session, typeof(PhilHealth),between1);
            if (phiclist.Count == 1)
                return phiclist[0] as PhilHealth;
            else
                return null;
        }

        public PhilHealth(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

}
