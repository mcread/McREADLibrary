using System;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;
namespace Enterprise.Types.Generated.XPO.Enterprise.Payroll
{

    public partial class Deduction
    {
        public static XPCollection GetByEmployeeId(int employeeId,Session session)
        {
            var op = new BinaryOperator("CompoundKey1.Employee_Id", employeeId, BinaryOperatorType.Equal);
            return  new XPCollection(session, typeof(Deduction),op);

        }


        public static Deduction GetByEmployeeIdAndDeductionId(Session session, System.Int32 employeeId, string deductionId)
        {
            var op = new BinaryOperator("CompoundKey1.Employee_Id", employeeId, BinaryOperatorType.Equal);
            var op1 = new BinaryOperator("CompoundKey1.Deduction_Id", deductionId, BinaryOperatorType.Equal);

            var deduction = new XPCollection(session, typeof(Deduction), GroupOperator.Combine( GroupOperatorType.And,op,op1));

            if (deduction.Count > 0)
                return deduction[0] as Deduction;
            else
                return null;

        }


        public static Deduction GetByEmployeeIdAndDeductionId(System.Int32 employeeId, string deductionId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            var deduction = new XPCollection(session, typeof(Deduction), CriteriaOperator.Parse("Employee_Id=" + employeeId + " and Deduction_Id='" + deductionId + "'"));

            if (deduction.Count > 0)
                return deduction[0] as Deduction;
            else
                return null;

        }

        public static Deduction GetByCompoundKey(System.Int32 employeeId, string deductionId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            Deduction.CompoundKey1Struct key = new CompoundKey1Struct();
            key.Employee_Id = employeeId;
            key.Deduction_Id = deductionId;
            return session.GetObjectByKey(typeof(Deduction), key, true) as Deduction;


        }

        public static Deduction GetByEmployeeIdAndPayrollIdAndDeductionId(System.Int32 employee_ID, System.Int32 payroll_ID, string deductionId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            XPCollection Deductions = new XPCollection(session, typeof(Deduction), CriteriaOperator.Parse("Employee_Id=" + employee_ID + " and Payroll_Id=" + payroll_ID + "and Deduction_Id='" + deductionId + "'"));
            if (Deductions.Count == 1)
                return Deductions[0] as Deduction;
            else
                return null;

        }



        public Deduction(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

}
