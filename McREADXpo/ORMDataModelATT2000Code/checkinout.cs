using System;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;
using System.Collections.Generic;
using System.ComponentModel;
namespace Enterprise.Types.Generated.XPO.ATT2000
{

    public partial class checkinout
    {

        //public static checkinout GetByUserIdAndCheckTimeAndCheckType(int logId, DateTime checkTime, int checkType, Session session = null)
        //{
        //    if (session == null)
        //         { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}         

        //    return session.GetObjectByKey(typeof(checkinout), logId) as checkinout;
        //}

        //public static XPCollection GetTimeEntriesByEmployeeIdAndDate(int employeeId, DateTime targetDate, Session session = null)
        //{
        //    try
        //    {

        //        if (session == null)
        //             { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

        //        string dat1;
        //        string dat2;

        //        var month = targetDate.Month;
        //        var year = targetDate.Year;
        //        var day = targetDate.Day;

        //        dat1 = year.ToString() + "-" + month.ToString() + "-" + day.ToString() + " 12:00:00 AM";
        //        dat2 = year.ToString() + "-" + month.ToString() + "-" + day.ToString() + " 11:59:59 PM";

        //        // BinaryOperator filter1 = new BinaryOperator("CompoundKey1.User_ID",employeeId, BinaryOperatorType.Equal); 
        //        CriteriaOperator filter = GroupOperator.Combine(GroupOperatorType.And, new BinaryOperator("CompoundKey1.User_ID", employeeId, BinaryOperatorType.Equal), new BinaryOperator("CompoundKey1.CheckTime", dat1, BinaryOperatorType.GreaterOrEqual), new BinaryOperator("CompoundKey1.CheckTime", dat2, BinaryOperatorType.LessOrEqual));

        //        var obj = new XPCollection(session, typeof(checkinout), filter);

        //        return obj;
        //    }
        //    catch (Exception err)
        //    {
        //        System.Console.Write(err.Message);
        //    }
        //    return null;
        //}


        public static XPCollection GetTimeEntriesByEmployeeIdAndStartDateAndEndDate(int employeeId, DateTime startDate, DateTime endDate, Session session = null)
        {
            try

            {

                if (session == null)
                     { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

                string dat1;
                string dat2;
                

                dat1 = startDate.Year.ToString() + "-" + startDate.Month.ToString() + "-" + startDate.Day.ToString() + " 12:00:00 AM";
                dat2 = endDate.Year.ToString() + "-" + endDate.Month.ToString() + "-" + endDate.Day.ToString() + " 11:59:59 PM";

                //BinaryOperator filter1 = new BinaryOperator("CompoundKey1.User_ID", employeeId, BinaryOperatorType.Equal);
                CriteriaOperator filter = GroupOperator.Combine(GroupOperatorType.And, new BinaryOperator("userno", employeeId.ToString(), BinaryOperatorType.Equal), new BinaryOperator("CHECKTIME", dat1, BinaryOperatorType.GreaterOrEqual), new BinaryOperator("CHECKTIME", dat2, BinaryOperatorType.LessOrEqual));

                var obj = new XPCollection(session, typeof(checkinout), filter);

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
                     { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

                string dat1;
                string dat2;
                

                dat1 = startDate.Year.ToString() + "-" + startDate.Month.ToString() + "-" + startDate.Day.ToString() + " 12:00:00 AM";
                dat2 = endDate.Year.ToString() + "-" + endDate.Month.ToString() + "-" + endDate.Day.ToString() + " 11:59:59 PM";

                //BinaryOperator filter1 = new BinaryOperator("CompoundKey1.User_ID", employeeId, BinaryOperatorType.Equal);
                CriteriaOperator filter = GroupOperator.Combine(GroupOperatorType.And, new BinaryOperator("CHECKTIME", dat1, BinaryOperatorType.GreaterOrEqual), new BinaryOperator("CHECKTIME", dat2, BinaryOperatorType.LessOrEqual));

                var obj = new XPCollection(session, typeof(checkinout), filter);

                return obj;
            }
            catch (Exception err)
            {
                System.Console.Write(err.Message);
            }
            return null;
        }


        public checkinout(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

}
