using System;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;
using System.Collections.Generic;
using System.ComponentModel;
using DevExpress.XtraRichEdit.Model;
using System.Runtime.InteropServices.ComTypes;

namespace Enterprise.Types.Generated.XPO.Payroll
{

    public partial class PayrollSession
    {
        public PayrollSession(Session session) : base(session) { }

        public static PayrollSession GetByOfficePeriodStartDateEndDateProcessFlag(string officeCode, DateTime period, DateTime startDate, DateTime endDate, bool isProcessed, Session session= null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            var op_office = new BinaryOperator("OfficeCode", officeCode, BinaryOperatorType.Equal);
            var op_period = new BinaryOperator("Period", period, BinaryOperatorType.Equal);
            var op_start = new BinaryOperator("StartDate", startDate, BinaryOperatorType.Equal);
            var op_end = new BinaryOperator("EndDate", endDate, BinaryOperatorType.Equal);
            var op_processFlag = new BinaryOperator("Process_Flag", isProcessed, BinaryOperatorType.Equal);
            XPCollection payrollSessionList = new XPCollection(session, typeof(PayrollSession), GroupOperator.Combine(GroupOperatorType.And, op_office, op_period, op_start, op_end, op_processFlag));
            if (payrollSessionList != null)
            {
                if (payrollSessionList.Count > 0)
                    return payrollSessionList[0] as PayrollSession;
                else
                    return null;
            }
            else
                return null;
        }

        public override void AfterConstruction() { base.AfterConstruction(); }
    }

}
