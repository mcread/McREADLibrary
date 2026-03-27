using System;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;
namespace Enterprise.Types.Generated.XPO.Enterprise.Payroll
{

    public partial class DeductionJournal
    {
  
        public static XPCollection GetByEmployeeIdAndPayrollId( System.Int32 employeeId, int payrollId, Session session=null )
        {

            var deductionJournal = new XPCollection(session, typeof(DeductionJournal), CriteriaOperator.Parse("Employee_ID=" + employeeId + " and Payroll_ID=" + payrollId ));

            if (deductionJournal.Count > 0)
                return deductionJournal;
            else
                return null;

        }
 

        public DeductionJournal(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

}
