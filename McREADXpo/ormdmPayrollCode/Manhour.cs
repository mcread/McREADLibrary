using System;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;
namespace Enterprise.Types.Generated.XPO.Enterprise.Payroll
{

    public partial class ManhourInput
    {
        public static XPCollection GetByEmployeeIdAndPayrollId(System.Int32 employee_Id, System.Int32 payroll_Id, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            XPCollection manhours = new XPCollection(session, typeof(ManhourInput), CriteriaOperator.Parse($"Employee_Id={employee_Id} and Payroll_Id={payroll_Id}"));

            return manhours;

        }
        public static ManhourInput GetByEmployeeIdAndPayrollIdAndIncomeId(Session session, System.Int32 employee_Id, System.Int32 payroll_Id, string incomeId)
        {

            XPCollection manhours = new XPCollection(session, typeof(ManhourInput), CriteriaOperator.Parse("Employee_Id=" + employee_Id + " and Payroll_Id=" + payroll_Id + "and Income_Id='" + incomeId + "'"));
            if (manhours.Count == 1)
                return manhours[0] as ManhourInput;
            else
                return null;

        }

        public static ManhourInput GetByCompoundKey(System.Int32 employeeId, string incomeId, int payroll_Id, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            ManhourInput.CompositeKeyStruct key = new CompositeKeyStruct();
            key.Employee_Id = employeeId;
            key.Income_Id = incomeId;
            key.Payroll_Id = 0;
            return session.GetObjectByKey(typeof(ManhourInput), key, true) as ManhourInput;


        }

        public ManhourInput(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

}
