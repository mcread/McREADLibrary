using System;
using DevExpress.Xpo;
using DevExpress.Xpo.Metadata;
using DevExpress.Data.Filtering;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;
namespace Enterprise.Types.Generated.XPO.Timekeeping
{

    public partial class ManualTime
    {
        public ManualTime() : base(new Session()) { }
        public ManualTime(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }


        public static ManualTime GetByUserIdAndCheckTimeAndCheckType(int userId, DateTime checkTime, int checkType, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            CompoundKeyStruct key = new CompoundKeyStruct();
            key.User_Id = userId;
            key.CheckTime = checkTime;
            key.CheckType = Convert.ToByte(checkType);

            return session.GetObjectByKey(typeof(ManualTime), key) as ManualTime;
        }

        public static bool IsExists(int userId, DateTime checkTime, int checkType, out ManualTime targetTime, Session session = null)
        {
            bool retval = false;

            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            CompoundKeyStruct key = new CompoundKeyStruct();
            key.User_Id = userId;
            key.CheckTime = checkTime;
            key.CheckType = Convert.ToByte(checkType);

            targetTime = session.GetObjectByKey(typeof(ManualTime), key) as ManualTime;
            if (targetTime != null)
            {
                retval = true;

            }

            return retval;
        }
        public static ManualTime GetByManualTimeId(int ManualTimeId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            return session.GetObjectByKey(typeof(ManualTime), ManualTimeId) as ManualTime;
        }

        public static XPCollection GetByUserId(int userId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            CriteriaOperator op = new BinaryOperator("UserId", userId, BinaryOperatorType.Equal);

            return new XPCollection(session, typeof(ManualTime), op);

        }
        public static XPCollection GetByUserIdBetweenDates(int userId, DateTime startDate, DateTime endDate, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            CriteriaOperator op = GroupOperator.Combine(GroupOperatorType.And, new BinaryOperator("UserId", userId, BinaryOperatorType.Equal), new BinaryOperator("Date", startDate, BinaryOperatorType.GreaterOrEqual), new BinaryOperator("Date", endDate, BinaryOperatorType.LessOrEqual));

            return new XPCollection(session, typeof(ManualTime), op);

        }


        public static ManualTime AppendTimeEntry(int user_Id, byte timeMode, DateTime targetDateAndTime, int? reasonId, int transLogId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            var timeEntry = new ManualTime(session);
            timeEntry.CompoundKey.User_Id = user_Id;
            timeEntry.CompoundKey.CheckTime = targetDateAndTime;
            timeEntry.CompoundKey.CheckType = timeMode;
            timeEntry.ReasonId = reasonId;

            timeEntry.TransactionId = transLogId;
            timeEntry.Save();

            return timeEntry;
        }

        public static ManualTime EditTimeEntry(int user_Id, byte timeMode, DateTime targetDateAndTime, int? reasonId, int transLogId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            ManualTime timeEntry = null;

            if (!ManualTime.IsExists(user_Id, targetDateAndTime, Convert.ToByte(timeMode), out timeEntry, session))
            {
                timeEntry = new ManualTime(session);
                timeEntry.CompoundKey.User_Id = user_Id;
                timeEntry.CompoundKey.CheckTime = targetDateAndTime;
                timeEntry.CompoundKey.CheckType = timeMode;
                timeEntry.ReasonId = reasonId;

                timeEntry.TransactionId = transLogId;
                timeEntry.Save();
            }
            else
            {


            }
            return timeEntry;
        }


    }

}
