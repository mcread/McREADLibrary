using System;
using DevExpress.Xpo;
using DevExpress.Xpo.Metadata;
using DevExpress.Data.Filtering;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;
using DevExpress.XtraRichEdit.Model;
using System.Runtime.InteropServices.ComTypes;

namespace Enterprise.Types.Generated.XPO.Timekeeping
{

    public partial class Timekeeping_UserLog
    {

        public static Timekeeping_UserLog GetByUserIdAndCheckTimeAndCheckType(int userId, DateTime checkTime, int? checkType = null, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            CompoundKey1Struct key = new CompoundKey1Struct();
            key.User_ID = userId;
            key.CheckTime = checkTime;
            key.CheckType = Convert.ToByte(checkType);

            return session.GetObjectByKey(typeof(Timekeeping_UserLog), key) as Timekeeping_UserLog;
        }

        public static Timekeeping_UserLog GetByRecordID(int recordID, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            CriteriaOperator filter = new BinaryOperator("Record_ID", recordID, BinaryOperatorType.Equal); //, new BinaryOperator("CompoundKey1.CheckTime", dat1, BinaryOperatorType.GreaterOrEqual), new BinaryOperator("CompoundKey1.CheckTime", dat2, BinaryOperatorType.LessOrEqual));

            var obj = new XPCollection(session, typeof(Timekeeping_UserLog), filter);
            if (obj != null)
            {
                if (obj.Count == 1)
                    return obj[0] as Timekeeping_UserLog;
            }
            return null;
        }

        public static XPCollection GetTimeEntriesByEmployeeIdAndDate(int employeeId, DateTime targetDate, Session session = null)
        {
            try
            {

                if (session == null)
                { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

                string dat1;
                string dat2;

                var month = targetDate.Month;
                var year = targetDate.Year;
                var day = targetDate.Day;

                dat1 = year.ToString() + "-" + month.ToString() + "-" + day.ToString() + " 12:00:00 AM";
                dat2 = year.ToString() + "-" + month.ToString() + "-" + day.ToString() + " 11:59:59 PM";

                // BinaryOperator filter1 = new BinaryOperator("CompoundKey1.User_ID",userId, BinaryOperatorType.Equal); 
                CriteriaOperator filter = GroupOperator.Combine(GroupOperatorType.And, new BinaryOperator("CompoundKey1.User_ID", employeeId, BinaryOperatorType.Equal), new BinaryOperator("CompoundKey1.CheckTime", dat1, BinaryOperatorType.GreaterOrEqual), new BinaryOperator("CompoundKey1.CheckTime", dat2, BinaryOperatorType.LessOrEqual));

                var obj = new XPCollection(session, typeof(Timekeeping_UserLog), filter, new SortProperty("CheckTime", DevExpress.Xpo.DB.SortingDirection.Ascending));

                return obj;
            }
            catch (Exception err)
            {
                System.Console.Write(err.Message);
            }
            return null;
        }

        public static XPCollection GetTimeEntriesByEmployeeIdAndStartDateAndEndDate(int employeeId, DateTime startDate, DateTime endDate, Session session = null)
        {
            try
            {
                if (session == null)
                { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

                string dat1;
                string dat2;

                dat1 = startDate.Year.ToString() + "-" + startDate.Month.ToString() + "-" + startDate.Day.ToString() + " 12:00:00 AM";
                dat2 = endDate.Year.ToString() + "-" + endDate.Month.ToString() + "-" + endDate.Day.ToString() + " 11:59:59 PM";

                //BinaryOperator filter1 = new BinaryOperator("CompoundKey1.User_ID", userId, BinaryOperatorType.Equal);
                CriteriaOperator filter = GroupOperator.Combine(GroupOperatorType.And, new BinaryOperator("CompoundKey1.User_Id", employeeId, BinaryOperatorType.Equal), new BinaryOperator("CompoundKey1.CheckTime", dat1, BinaryOperatorType.GreaterOrEqual), new BinaryOperator("CompoundKey1.CheckTime", dat2, BinaryOperatorType.LessOrEqual));

                var obj = new XPCollection(session, typeof(Timekeeping_UserLog), filter);

                return obj;
            }
            catch (Exception err)
            {
                System.Console.Write(err.Message);
            }
            return null;
        }


        public static XPCollection GetTimeEntriesByUser_IdAndDate(int userId, DateTime targetDate, Session session = null)
        {
            try
            {

                if (session == null)
                { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

                string dat1;
                string dat2;

                var month = targetDate.Month;
                var year = targetDate.Year;
                var day = targetDate.Day;

                dat1 = year.ToString() + "-" + month.ToString() + "-" + day.ToString() + " 12:00:00 AM";
                dat2 = year.ToString() + "-" + month.ToString() + "-" + day.ToString() + " 11:59:59 PM";

                BetweenOperator bet = new BetweenOperator();
                bet.TestExpression = "CompoundKey1.CheckTime";
                bet.BeginExpression = new BinaryOperator("CompoundKey1.CheckTime", new DateTime(year: year, month: month, day: day, hour: 0, minute: 0, second: 0), BinaryOperatorType.GreaterOrEqual);
                bet.EndExpression = new BinaryOperator("CompoundKey1.CheckTime", new DateTime(year: year, month: month, day: day, hour: 23, minute: 59, second: 59), BinaryOperatorType.LessOrEqual);

                //  dat1 = year.ToString() + "-" + startDate.Month.ToString() + "-" + startDate.Day.ToString() + " 12:00:00 AM";
                //  dat2 = endDate.Year.ToString() + "-" + endDate.Month.ToString() + "-" + endDate.Day.ToString() + " 11:59:59 PM";

                //BinaryOperator filter1 = new BinaryOperator("CompoundKey1.User_ID", userId, BinaryOperatorType.Equal);
                CriteriaOperator filter = GroupOperator.Combine(GroupOperatorType.And, new BinaryOperator("CompoundKey1.User_Id", userId, BinaryOperatorType.Equal), new BinaryOperator("CompoundKey1.CheckTime", dat1, BinaryOperatorType.GreaterOrEqual), new BinaryOperator("CompoundKey1.CheckTime", dat2, BinaryOperatorType.LessOrEqual));

                var obj = new XPCollection(session, typeof(Timekeeping_UserLog), filter);

                return obj;
            }
            catch (Exception err)
            {
                System.Console.Write(err.Message);
            }
            return null;
        }

        public static XPCollection GetTimeEntriesByUser_IdAndStartDateAndEndDate(int userId, DateTime startDate, DateTime endDate, Session session = null)
        {
            try
            {
                if (session == null)
                { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

                string dat1;
                string dat2;

                dat1 = startDate.Year.ToString() + "-" + startDate.Month.ToString() + "-" + startDate.Day.ToString() + " 12:00:00 AM";
                dat2 = endDate.Year.ToString() + "-" + endDate.Month.ToString() + "-" + endDate.Day.ToString() + " 11:59:59 PM";

                //BinaryOperator filter1 = new BinaryOperator("CompoundKey1.User_ID", userId, BinaryOperatorType.Equal);
                CriteriaOperator filter = GroupOperator.Combine(GroupOperatorType.And, new BinaryOperator("CompoundKey1.User_Id", userId, BinaryOperatorType.Equal), new BinaryOperator("CompoundKey1.CheckTime", dat1, BinaryOperatorType.GreaterOrEqual), new BinaryOperator("CompoundKey1.CheckTime", dat2, BinaryOperatorType.LessOrEqual));

                var obj = new XPCollection(session, typeof(Timekeeping_UserLog), filter);

                return obj;
            }
            catch (Exception err)
            {
                System.Console.Write(err.Message);
            }
            return null;
        }



        public static XPCollection GetTimeEntriesByStartDateAndEndDate(DateTime startDate, DateTime endDate, Session session = null)
        {
            try
            {
                if (session == null)
                { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

                string dat1;
                string dat2;

                dat1 = startDate.Year.ToString() + "-" + startDate.Month.ToString() + "-" + startDate.Day.ToString() + " 12:00:00 AM";
                dat2 = endDate.Year.ToString() + "-" + endDate.Month.ToString() + "-" + endDate.Day.ToString() + " 11:59:59 PM";

                //BinaryOperator filter1 = new BinaryOperator("CompoundKey1.User_ID", userId, BinaryOperatorType.Equal);
                CriteriaOperator filter = GroupOperator.Combine(GroupOperatorType.And, new BinaryOperator("CompoundKey1.CheckTime", dat1, BinaryOperatorType.GreaterOrEqual), new BinaryOperator("CompoundKey1.CheckTime", dat2, BinaryOperatorType.LessOrEqual));

                var obj = new XPCollection(session, typeof(Timekeeping_UserLog), filter);

                return obj;
            }
            catch (Exception err)
            {
                System.Console.Write(err.Message);
            }
            return null;
        }

        public static int GetRowCount(Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            var rows = session.ExecuteScalar("Select Count(*) from UserLog");
            return Convert.ToInt32(rows);
        }

        public Timekeeping_UserLog() : base(Session.DefaultSession) { }
        public Timekeeping_UserLog(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

}
