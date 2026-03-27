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

    public partial class PayrollJournalSummaryByEmployeeIdAndPayrollPeriodView
    {

        public static PayrollJournalSummaryByEmployeeIdAndPayrollPeriodView GetByPeriodAndEmployeeId(PayrollSession payrollSession, int employee_Id, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }


          //  string WhereClause =" Employee_Id=" + employee_Id +  " AND Period='" + payrollSession.Period.ToString() + "' ";
          //  string strFields = TypesHelper.GetObjectPropertiesAsStringList(typeof(PayrollJournalSummaryByEmployeeIdAndPayrollPeriodView), session);

         //   string strSQL = "SELECT " + strFields + " FROM PayrollJournalSummaryByEmployeeIdAndPayrollPeriodView ";

         //   if (WhereClause != null)
         //       strSQL += " WHERE " + WhereClause;

            var docs = session.GetObjectsFromSproc<PayrollJournalSummaryByEmployeeIdAndPayrollPeriodView>("GetPayrollJournalSummaryByEmployee_IdAndPeriodExcludingPayroll_Id", employee_Id , payrollSession.Period, payrollSession.Payroll_Id);

            PayrollJournalSummaryByEmployeeIdAndPayrollPeriodView doclog = null;

            if (docs.Count == 1)
                foreach (PayrollJournalSummaryByEmployeeIdAndPayrollPeriodView doc in docs)
                {
                    doclog = doc as PayrollJournalSummaryByEmployeeIdAndPayrollPeriodView;
                    break;
                }
            return doclog;
        }



        public PayrollJournalSummaryByEmployeeIdAndPayrollPeriodView(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

}
