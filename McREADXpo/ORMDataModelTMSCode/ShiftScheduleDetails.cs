using System;
using DevExpress.Xpo;
using DevExpress.Xpo.Metadata;
using DevExpress.Data.Filtering;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;
using DevExpress.Xpo.DB;

namespace Enterprise.Types.Generated.XPO.Timekeeping
{

    public partial class ShiftScheduleDetail
    {

        public static XPCollection<ShiftSchedule> GetByShiftCode(string shiftCode, Session session = null)
        {
            XPCollection<ShiftSchedule> shiftScheds = null;
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            try
            {
                var op1 = new BinaryOperator("ShiftCode", shiftCode, BinaryOperatorType.Equal);               
                shiftScheds = new XPCollection<ShiftSchedule>(session, op1, new SortProperty("TimeIN", SortingDirection.Ascending)); 
            }
            catch (Exception err)
            {
                Console.WriteLine(err.Message);
            }
            return shiftScheds;
        }


        public static XPCollection<ShiftSchedule> GetAll(Session session = null)
        {
            XPCollection<ShiftSchedule> shiftScheds = null;
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            try
            {
                var sort = new SortingCollection(new SortProperty("TimeIN", SortingDirection.Ascending));
                shiftScheds = new XPCollection<ShiftSchedule>(session, sort);
               
            }
            catch (Exception err)
            {
                Console.WriteLine(err.Message);
            }
            return shiftScheds;
        }

        public ShiftScheduleDetail() : base(Session.DefaultSession) { }
        public ShiftScheduleDetail(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

}
