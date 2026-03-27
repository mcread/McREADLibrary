using System;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;
namespace Enterprise.Types.Generated.XPO.Enterprise.Payroll
{

    public partial class ManhourDeduction
    {
        public static ManhourDeduction GetByEmployeeIdAndPayrollId(Session session, System.Int32 employee_ID, System.Int32 payroll_ID)
        {

             var manhourDeductions= new XPCollection(session, typeof(ManhourDeduction), CriteriaOperator.Parse("CompoundKey.Employee_ID=" + employee_ID + " and CompoundKey.Payroll_Id=" + payroll_ID));
             if (manhourDeductions.Count > 0)
                 return manhourDeductions[0] as ManhourDeduction;
             else
                 return null;
        }

        public static XPCollection GetByEmployeeIdAndPayrollId(System.Int32 employee_Id, System.Int32 payroll_Id, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            XPCollection manhours = new XPCollection(session, typeof(ManhourDeduction), CriteriaOperator.Parse($"Employee_Id={employee_Id} and Payroll_Id={payroll_Id}"));

            return manhours;

        }
        public static ManhourDeduction GetByEmployeeIdAndPayrollIdAndDeductionId(Session session, System.Int32 employee_Id, System.Int32 payroll_Id, string deductionId)
        {

            XPCollection manhours = new XPCollection(session, typeof(ManhourDeduction), CriteriaOperator.Parse("Employee_Id=" + employee_Id + " and Payroll_Id=" + payroll_Id + "and Deduction_Id='" + deductionId + "'"));
            if (manhours.Count == 1)
                return manhours[0] as ManhourDeduction;
            else
                return null;

        }

        public static ManhourDeduction GetByCompoundKey(System.Int32 employeeId, string incomeId, int payroll_Id, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            ManhourDeduction.CompoundKeyStruct key = new  CompoundKeyStruct();
            key.Employee_ID = employeeId;
            key.Deduction_Id = incomeId;
            key.Payroll_Id = payroll_Id;
            return session.GetObjectByKey(typeof(ManhourDeduction), key, true) as ManhourDeduction;


        }

        public ManhourDeduction(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

}
