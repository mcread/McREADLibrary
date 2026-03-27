using System;
using DevExpress.Xpo;
using DevExpress.Xpo.Metadata;
using DevExpress.Data.Filtering;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;
namespace Enterprise.Types.Generated.XPO.Timekeeping
{

    public partial class Leave
    {

        public static Leave GetByEmployeeIdAndLeaveDate(Int32 employeeId, DateTime leaveDate, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            var op1 = new BinaryOperator("EmployeeId", employeeId, BinaryOperatorType.Equal);
            var op2 = new BinaryOperator("AppliedLeaveStart", leaveDate, BinaryOperatorType.GreaterOrEqual);
            var op3 = new BinaryOperator("AppliedLeaveEnd", leaveDate, BinaryOperatorType.LessOrEqual);
            XPCollection LeaveList = new XPCollection(session, typeof(Leave), GroupOperator.Combine(GroupOperatorType.And, op1, op2, op3));
            if (LeaveList.Count == 1)
                return LeaveList[0] as Leave;
            else
                return null;
        }
        public Leave() : base(Session.DefaultSession) { }
        public Leave(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

}
