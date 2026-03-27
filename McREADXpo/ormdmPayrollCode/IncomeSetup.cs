using DevExpress.Data.Filtering;
using DevExpress.Xpo;
using Enterprise.Types.Generated.XPO.Timekeeping;
using System;
namespace Enterprise.Types.Generated.XPO.Enterprise.Payroll
{

    public partial class IncomeSetup
    {
        public static XPCollection GetAllFromIncomeSetup(Session session=null)

        {
            if (session == null)
                session= new Session(); 

            return new XPCollection(session, typeof(IncomeSetup));
        }

        public static IncomeSetup GetByIncomeId(Session session, string incomeId)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
           // var empIdOp = new BinaryOperator("CompoundKey1.Employee_Id", employee_ID, BinaryOperatorType.Equal);
           // var payIdOp = new BinaryOperator("CompoundKey1.Payroll_Id", payroll_ID, BinaryOperatorType.Equal);
            var incIdOp = new BinaryOperator("Income_Id", incomeId, BinaryOperatorType.Equal);
            // XPCollection Incomes = new XPCollection(session, typeof(Income), CriteriaOperator.Parse("CompoundKey1.Employee_Id=" + employee_ID + " and CompoundKey1.Payroll_Id=" + payroll_ID + "and CompoundKey1.Income_Id='" + incomeId + "'"));
            XPCollection Incomes = new XPCollection(session, typeof(IncomeSetup), incIdOp);
            if (Incomes.Count == 1)
                return Incomes[0] as IncomeSetup;
            else
                return null;

           // return session.GetObjectByKey(typeof(IncomeSetup), incomeId) as IncomeSetup;

        }

        public IncomeSetup(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

}
