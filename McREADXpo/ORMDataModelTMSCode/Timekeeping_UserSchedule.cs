using System;
using DevExpress.Xpo;
using DevExpress.Xpo.Metadata;
using DevExpress.Data.Filtering;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;
using DevExpress.XtraRichEdit.Import.Doc;

namespace Enterprise.Types.Generated.XPO.Timekeeping
{

    public partial class Timekeeping_UserSchedule
    {

        public static Timekeeping_UserSchedule GetByUserIdAndShiftDate(int UserId, DateTime shiftDate, Session session = null)
        {
            Timekeeping_UserSchedule.CompositeFieldKeyStruct key = new CompositeFieldKeyStruct();

            key.User_Id = UserId;
            key.ShiftDate = new DateTime(year: shiftDate.Year, month: shiftDate.Month, day: shiftDate.Day, hour: 0, minute: 0, second: 0);


            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            try
            {
                return session.GetObjectByKey(typeof(Timekeeping_UserSchedule), key) as Timekeeping_UserSchedule;
            }
            catch (Exception err)
            {
                Console.WriteLine(err.Message);
            }
            return null;
        }

        public static Timekeeping_UserSchedule SetShiftCodeByUserIdAndShiftDate(int UserId, DateTime shiftDate, string shiftCode, int personnelId, Session session = null)
        {
            Timekeeping_UserSchedule.CompositeFieldKeyStruct key = new CompositeFieldKeyStruct();
            shiftDate = new DateTime(year: shiftDate.Year, month: shiftDate.Month, day: shiftDate.Day, hour: 0, minute: 0, second: 0);
            key.User_Id = UserId;
            key.ShiftDate = shiftDate;


            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            try
            {
                bool IsNew = false;
                Timekeeping_UserSchedule userSched = session.GetObjectByKey(typeof(Timekeeping_UserSchedule), key) as Timekeeping_UserSchedule;
                if (userSched == null)
                {
                    userSched = new Timekeeping_UserSchedule(session);
                    userSched.CompositeFieldKey.User_Id = UserId;
                    userSched.CompositeFieldKey.ShiftDate = shiftDate;
                    userSched.Created = DateTime.Now;
                    userSched.CreatedByPersonnelId = personnelId;
                    IsNew = true;
                }
                if (!IsNew)
                {
                    userSched.Updated = DateTime.Now;
                    userSched.UpdatedByPersonnelId = personnelId;
                }
                userSched.ShiftCode = shiftCode;
                userSched.Save();
                userSched.Reload();

                return userSched;

            }
            catch (Exception err)
            {
                Console.WriteLine(err.Message);
            }
            return null;
        }

        public static XPCollection GetShiftCodeByUserIdAndMonthYear(int UserId, DateTime startDate, DateTime endDate, Session session = null)
        {
            //    Timekeeping_UserSchedule.CompositeFieldKeyStruct key = new CompositeFieldKeyStruct();
            //  key.User_Id = UserId;
            //key.ShiftDate = shiftDate;


            var op1 = new BinaryOperator("CompositeFieldKey.User_Id", UserId, BinaryOperatorType.Equal);
            var op2 = new BetweenOperator("ShiftDate", startDate, endDate);

            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            try
            {
                return new XPCollection(typeof(Timekeeping_UserSchedule), GroupOperator.Combine(GroupOperatorType.And, op1, op2));

            }
            catch (Exception err)
            {
                Console.WriteLine(err.Message);
            }
            return null;
        }



        public Timekeeping_UserSchedule() : base(Session.DefaultSession) { }
        public Timekeeping_UserSchedule(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

}
