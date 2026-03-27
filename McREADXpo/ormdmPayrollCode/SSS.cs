using System;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;
namespace Enterprise.Types.Generated.XPO.Enterprise.Payroll
{

    public partial class SSS
    {
        public static SSS GetBySalaryRange(Session session, decimal salary)
        {
            var op1 = new BinaryOperator("CompoundKey1.MinimumSalary", salary, BinaryOperatorType.GreaterOrEqual);
            var op2 = new BinaryOperator("CompoundKey1.MaximumSalary", salary, BinaryOperatorType.LessOrEqual);
            BetweenOperator between1 = new BetweenOperator(salary, new OperandProperty("CompoundKey1.MinimumSalary"), new OperandProperty("CompoundKey1.MaximumSalary"));
            //string criteria = "Salary.ToString() BETWEEN MinimumSalary AND MaximumSalary";
            //  var ssslist = new XPCollection(session, typeof(SSS), criteria);

            var ssslist = new XPCollection(session, typeof(SSS),between1);
            if (ssslist.Count == 1)
                return ssslist[0] as SSS;
            else
                return null;
        }

        public SSS() : base(Session.DefaultSession) { }
        public SSS(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    } 

}
