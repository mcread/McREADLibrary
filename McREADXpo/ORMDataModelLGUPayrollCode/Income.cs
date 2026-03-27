using System;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;
using System.Collections.Generic;
using System.ComponentModel;
namespace Enterprise.Types.Generated.XPO.Payroll
{

    public partial class Income
    {


        public static Income GetByEmployeeIdAndIncomeId(System.Int32 employeeId, string incomeId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            var income = new XPCollection(session, typeof(Income), CriteriaOperator.Parse("Employee_Id=" + employeeId + " and Income_Id='" + incomeId + "'"));

            if (income.Count > 0)
                return income[0] as Income;
            else
                return null;

        }

        public static Income GetByCompoundKey(System.Int32 employeeId, string incomeId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            Income.CompoundKey1Struct key = new CompoundKey1Struct();
            key.Employee_Id = employeeId;
            key.Income_Id = incomeId;
            return session.GetObjectByKey(typeof(Income), key, true) as Income;
          

        }

        public static Income GetByEmployeeIdAndPayrollIdAndIncomeId(System.Int32 employee_ID, System.Int32 payroll_ID, string incomeId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            XPCollection Incomes = new XPCollection(session, typeof(Income), CriteriaOperator.Parse("Employee_Id=" + employee_ID + " and Payroll_Id=" + payroll_ID + "and Income_Id='" + incomeId + "'"));
            if (Incomes.Count == 1)
                return Incomes[0] as Income;
            else
                return null;

        }

        public static XPCollection GetByEmployeeId(System.Int32 employeeId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            return new XPCollection(session, typeof(Income), CriteriaOperator.Parse("Employee_Id=" + employeeId));

        }


        public Income(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

}
