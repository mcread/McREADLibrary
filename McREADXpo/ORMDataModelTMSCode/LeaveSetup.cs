using System;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;
using System.Collections.Generic;
using System.ComponentModel;
namespace Enterprise.Types.Generated.XPO.Timekeeping
{

    public partial class LeaveSetup
    {

        public static Leave GetByLeaveCode(string LeaveCode, Session session = null)
        {
            Leave shiftSched = null;
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            try
            {

                shiftSched = session.GetObjectByKey(typeof(Leave), LeaveCode) as Leave;
            }
            catch (Exception err)
            {
                Console.WriteLine(err.Message);
            }
            return shiftSched;
        }

        public LeaveSetup() : base(new Session()) { }
        public LeaveSetup(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

}
