using System;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;
namespace Enterprise.Types.Generated.XPO.Enterprise.Payroll
{

    public partial class PayrollSession
    {
        public static PayrollSession GetByPayrollId(Int32 id, Session session)
        {
            return session.GetObjectByKey(typeof(PayrollSession), id) as PayrollSession;
        }

        public static PayrollSession GetByOfficePeriodStartDateEndDateProcessFlag(string officeCode,DateTime period, DateTime startDate, DateTime endDate, bool isProcessed=true, Session session= null)
        {

            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            var op_office = new BinaryOperator("OfficeCode", officeCode, BinaryOperatorType.Equal);
            var op_period = new BinaryOperator("Period", period, BinaryOperatorType.Equal);
            var op_start = new BinaryOperator("StartDate", startDate, BinaryOperatorType.Equal);
              var op_end = new BinaryOperator("EndDate", endDate , BinaryOperatorType.Equal);
              var op_processFlag = new BinaryOperator("Process_Flag", isProcessed , BinaryOperatorType.Equal);
            XPCollection payrollSessionList = new XPCollection(session, typeof(PayrollSession), GroupOperator.Combine(GroupOperatorType.And, op_office, op_period, op_start, op_end, op_processFlag ));
          if (payrollSessionList.Count > 0 )
                return payrollSessionList[0] as PayrollSession;
            else
                return null;
        }

        public PayrollSession(Session session) : base(session) { }   
        public PayrollSession() : base(Session.DefaultSession) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

}
