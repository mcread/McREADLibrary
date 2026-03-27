using System;
using DevExpress.Xpo;
using DevExpress.Xpo.Metadata;
using DevExpress.Data.Filtering;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;
namespace Enterprise.Types.Generated.XPO.Timekeeping
{

    public partial class TimekeepingSession
    {
        public TimekeepingSession() : base(new Session()) { }
        public TimekeepingSession(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }

        public static TimekeepingSession GetByTimekeepingSessionId(int TimekeepingSessionId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            return session.GetObjectByKey(typeof(TimekeepingSession), TimekeepingSessionId) as TimekeepingSession;
        }

        public static TimekeepingSession GetActiveSession(Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            CriteriaOperator op = new BinaryOperator("IsActive", true, BinaryOperatorType.Equal);

            var xColl = new XPCollection(session, typeof(TimekeepingSession), op);
            foreach (TimekeepingSession item in xColl)
            {
                return item as TimekeepingSession;
            }

            return null;

        }


        public static TimekeepingSession AppendTKSession(DateTime startDate, DateTime endDate, bool IsMarkActive, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            if (IsMarkActive)
            {
                var tkActiveSession = TimekeepingSession.GetActiveSession(session);
                if (tkActiveSession != null)
                {
                    tkActiveSession.IsActive = false;
                    tkActiveSession.Save();
                }
            }


            var sessionEntry = new TimekeepingSession(session);
            sessionEntry.StartDate = startDate;
            sessionEntry.EndDate = endDate;
            sessionEntry.IsActive = IsMarkActive;
            sessionEntry.Save();

            return sessionEntry;



        }
    }
}
