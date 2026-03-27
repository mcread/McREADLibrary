using System;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;
namespace Enterprise.Types.Generated.XPO.Enterprise.Payroll
{

    public partial class HDMF
    {
        public static HDMF GetBySalaryRange(Session session, decimal salary)
        {


            var op1 = new BinaryOperator("CompoundKey1.MinimumSalary", salary, BinaryOperatorType.GreaterOrEqual);
            var op2 = new BinaryOperator("CompoundKey1.MaximumSalary", salary, BinaryOperatorType.LessOrEqual);
            BetweenOperator between1 = new BetweenOperator(salary, new OperandProperty("MinimumSalary"), new OperandProperty("MaximumSalary"));

            var hdmflist = new XPCollection(session, typeof(HDMF),between1);
            if (hdmflist.Count == 1)
                return hdmflist[0] as HDMF;
            else
                return null;
        }

        public HDMF(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

}
