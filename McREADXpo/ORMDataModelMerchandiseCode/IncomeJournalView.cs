using System;
using DevExpress.Xpo;
using DevExpress.Xpo.Metadata;
using DevExpress.Data.Filtering;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;
using Enterprise.Types.Generated.XPO.Enterprise.Payroll;

namespace Enterprise.Types.Generated.XPO.Database
{

    public partial class IncomeJournalView
    {

        public static ICollection<IncomeJournalView> GetByPeriodAndEmployeeId(PayrollSession payrollSession, int employee_Id, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            //var op1 = new BinaryOperator("Employee_ID", employee_Id, BinaryOperatorType.Equal);
            //var op2 = new BinaryOperator("Period", payrollSession.Period, BinaryOperatorType.Equal);
            //var op3= new BinaryOperator("StartDate", payrollSession.StartDate, BinaryOperatorType.NotEqual);
            //var op4= new BinaryOperator("EndDate", payrollSession.EndDate, BinaryOperatorType.NotEqual);
            string WhereClause = " Employee_ID=" + employee_Id + " AND Period='" + payrollSession.Period.ToString() + "' ";
            WhereClause += " AND StartDate <>'" + payrollSession.StartDate.ToString() + "' ";
            WhereClause += " AND EndDate <>'" + payrollSession.EndDate.ToString() + "' ";

            string strFields = TypesHelper.GetObjectPropertiesAsStringList(typeof(IncomeJournalView), session);

            string strSQL = "SELECT " + strFields + " FROM IncomeJournalView ";

            if (WhereClause != null)
                strSQL += " WHERE " + WhereClause;

            var docs = session.GetObjectsFromQuery<IncomeJournalView>(strSQL);//,gPayroll_Id", employee_Id, payrollSession.Period, payrollSession.Payroll_Id);

            IncomeJournalView doclog = null;

            if (docs.Count > 0)
                return docs;
            else
                return null;
        }

        public IncomeJournalView(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

}
