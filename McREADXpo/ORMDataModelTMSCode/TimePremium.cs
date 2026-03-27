using DevExpress.Xpo;
using System;
using System.Collections;

namespace Enterprise.Types.Generated.XPO.Timekeeping
{

    public partial class TimePremium
    {


        public static XPCollection<TimePremium> GetAll(Session session = null)
        {
            XPCollection<TimePremium> timePremiums = null;
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            try
            {
                timePremiums = new XPCollection<TimePremium>(session); //.GetObjectByKey(typeof(TimePremium), TimePremiumId) as TimePremium;
            }
            catch (Exception err)
            {
                Console.WriteLine(err.Message);
            }
            return timePremiums;
        }

        public static ArrayList GetTimePremiumDuration(DateTime timeStart, DateTime timeEnd, bool IsNextDayOut = false, Session session = null)
        {
            XPCollection<TimePremium> timePremiums = null;
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            try
            {
                timePremiums = new XPCollection<TimePremium>(session); //.GetObjectByKey(typeof(ShiftSchedule), ShiftScheduleId) as ShiftSchedule;
                if (timePremiums.Count > 0)
                {
                    ArrayList list = new ArrayList();


                    Int64 duration = 0;
                    int count = 0;
                    bool isTimeSet = false;
                    foreach (TimePremium timePremium in timePremiums)
                    {
                        DateTime refEndTime;

                        DateTime refStartTime =TypeHelper.MergeDateTime(timeStart, Convert.ToDateTime(timePremium.TimeStart));

                        if (timePremium.TimeStart.Day == timePremium.TimeEnd.Day)
                            refEndTime =TypeHelper.MergeDateTime(timeStart, Convert.ToDateTime(timePremium.TimeEnd));
                        else
                            refEndTime =TypeHelper.MergeDateTime(timeStart.AddDays(1), Convert.ToDateTime(timePremium.TimeEnd));


                        if (timeStart > refStartTime && timeStart < refEndTime && timeEnd >= refEndTime && timeEnd > refStartTime)
                        {
                            duration = (refEndTime - timeStart).Ticks;
                            isTimeSet = true;
                        }
                        if (!isTimeSet)
                            if ((timeStart < refStartTime && timeEnd <= refEndTime && timeEnd.Day == refEndTime.Day) || (timeStart < refStartTime && timeEnd > refEndTime && timeEnd.Day == refEndTime.Day))
                            {
                                duration = (refEndTime - refStartTime).Ticks;
                                isTimeSet = true;
                            }
                        if (!isTimeSet)
                            if (timeStart < refStartTime && timeEnd > refEndTime)
                            {
                                duration = (refEndTime - refStartTime).Ticks;
                                isTimeSet = true;
                            }

                        if (!isTimeSet)
                            if (timeStart > refStartTime && timeEnd < refEndTime)
                            {
                                duration = (timeEnd - timeStart).Ticks;
                                isTimeSet = true;
                            }
                        if (!isTimeSet)
                            if (timeStart > refStartTime && timeEnd >= refEndTime && timeEnd.Day == refEndTime.Day)
                            {
                                duration = (refEndTime - timeStart).Ticks;
                                isTimeSet = true;
                            }

                        if (!isTimeSet)
                            if (timeStart <= refStartTime && timeEnd >= refEndTime && timeEnd.Day == refEndTime.Day)
                            {
                                duration = (refEndTime - refStartTime).Ticks;
                                isTimeSet = true;
                            }

                        if (isTimeSet)
                        {
                            object[] obj = new object[2];
                            obj[0] = duration;
                            obj[1] = timePremium.Remarks;
                            list.Add(obj);
                        }
                        isTimeSet = false;

                    }

                    return list;
                }



            }
            catch (Exception err)
            {
                Console.WriteLine(err.Message);
            }


            return null;
        }
        public TimePremium() : base(Session.DefaultSession) { }
        public TimePremium(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

}
