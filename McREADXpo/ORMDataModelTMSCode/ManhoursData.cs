using System;
using DevExpress.Xpo;
using DevExpress.Xpo.Metadata;
using DevExpress.Data.Filtering;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;
namespace Enterprise.Types.Generated.XPO.Timekeeping
{

    public partial class Attendance
    {
        public static Attendance GetByUserIdAndShiftDate(int userId, DateTime shiftDate, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            CompositeKeyStruct key = new CompositeKeyStruct();
            key.User_Id = userId;
            key.ShiftDate = shiftDate;

            return session.GetObjectByKey(typeof(Attendance), key) as Attendance;
        }


        public static Attendance GetByUserScheduleRecordId(int recordID, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            CriteriaOperator filter = new BinaryOperator("UserScheduleRecordId", recordID, BinaryOperatorType.Equal); //, new BinaryOperator("CompoundKey1.CheckTime", dat1, BinaryOperatorType.GreaterOrEqual), new BinaryOperator("CompoundKey1.CheckTime", dat2, BinaryOperatorType.LessOrEqual));

            var obj = new XPCollection(session, typeof(Attendance), filter);
            if (obj != null)
            {
                if (obj.Count == 1)
                    return obj[0] as Attendance;
            }
            return null;
        }

        public Attendance() : base(Session.DefaultSession) { }
        public Attendance(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

}
