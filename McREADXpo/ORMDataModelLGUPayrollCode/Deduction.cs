using System;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;
using System.Collections.Generic;
using System.ComponentModel;


namespace Enterprise.Types.Generated.XPO.Payroll
{

    public partial class Deduction
    {


        public static Deduction GetByEmployeeIdAndDeductionId(System.Int32 employeeId, string deductionId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            var deduction = new XPCollection(session, typeof(Deduction), CriteriaOperator.Parse("Employee_Id=" + employeeId + " and Deduction_Id='" + deductionId + "'"));

            if (deduction.Count > 0)
                return deduction[0] as Deduction;
            else
                return null;

        }

        public static Deduction GetByCompoundKey(System.Int32 employeeId, string deductionId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            Deduction.CompoundKey1Struct key = new CompoundKey1Struct();
            key.Employee_Id = employeeId;
            key.Deduction_Id = deductionId;
            return session.GetObjectByKey(typeof(Deduction), key, true) as Deduction;


        }

        public static Deduction GetByEmployeeIdAndPayrollIdAndDeductionId(System.Int32 employee_ID, System.Int32 payroll_ID, string deductionId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            XPCollection Deductions = new XPCollection(session, typeof(Deduction), CriteriaOperator.Parse("Employee_Id=" + employee_ID + " and Payroll_Id=" + payroll_ID + "and Deduction_Id='" + deductionId + "'"));
            if (Deductions.Count == 1)
                return Deductions[0] as Deduction;
            else
                return null;

        }

        public static XPCollection GetByEmployeeId(System.Int32 employeeId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            return new XPCollection(session, typeof(Deduction), CriteriaOperator.Parse("Employee_Id=" + employeeId));

        }


        public Deduction(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

}
