using System;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;
namespace Enterprise.Types.Generated.XPO.Enterprise.Payroll
{

    public partial class PayrollJournal
    {
        public static PayrollJournal GetByEmployeeIdAndPayrollId(Session session, System.Int32 employeeId, int payrollId)
        {

            var payrollJournal = new XPCollection(session, typeof(PayrollJournal), CriteriaOperator.Parse("Employee_ID=" + employeeId + " and Payroll_ID=" + payrollId ));

            if (payrollJournal.Count > 0)
                return payrollJournal[0] as PayrollJournal;
            else
                return null;

        }

        public PayrollJournal(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

}
