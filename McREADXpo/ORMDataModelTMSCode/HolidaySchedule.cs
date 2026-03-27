using System;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;
using System.Collections.Generic;
using System.ComponentModel;
namespace Enterprise.Types.Generated.XPO.Timekeeping
{

    public partial class HolidaySchedule
    {


        public static HolidaySchedule GetByDate(DateTime targetDate, Session session = null)
        {
            HolidaySchedule.CompositeFieldKeyStruct key = new CompositeFieldKeyStruct();

            key.Month = targetDate.Month;
            key.Day = targetDate.Day;

            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            try
            {
                return session.GetObjectByKey(typeof(HolidaySchedule), key) as HolidaySchedule;
            }
            catch (Exception err)
            {
                throw err;
                //Console.WriteLine(err.Message);
            }

        }

        public static XPCollection GetHolidays(Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            return new XPCollection(session, typeof(HolidaySchedule));
        }


        public HolidaySchedule() : base(new Session()) { }
        public HolidaySchedule(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

}
