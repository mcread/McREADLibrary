using System;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;
namespace Enterprise.Types.Generated.XPO.Enterprise.Payroll
{

    public partial class IncomeJournal
    {
        public static IncomeJournal GetByEmployeeIdAndPayrollId(Session session, System.Int32 employeeId, int payrollId)
        {

            var incomeJournal = new XPCollection(session, typeof(IncomeJournal), CriteriaOperator.Parse("Employee_ID=" + employeeId + " and Payroll_ID=" + payrollId ));

            if (incomeJournal.Count > 0)
                return incomeJournal[0] as IncomeJournal;
            else
                return null;

        }
        public IncomeJournal(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

}
