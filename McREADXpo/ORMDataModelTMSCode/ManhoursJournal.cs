using System;
using DevExpress.Xpo;
using DevExpress.Xpo.Metadata;
using DevExpress.Data.Filtering;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;
namespace Enterprise.Types.Generated.XPO.Timekeeping
{

    public partial class ManhoursJournal
    {

        public static ManhoursJournal GetByKeyManhourCodeAndUserIdAndTikekeepingSessionId(string manhourCode, int userId, int tkSessionId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            CompositeKeyStruct key = new CompositeKeyStruct();
            key.ManhourCode = manhourCode;
            key.User_Id = userId;
            key.TimekeepingSessionId = tkSessionId;

            return session.GetObjectByKey(typeof(ManhoursJournal), key) as ManhoursJournal;
        }



        public ManhoursJournal() : base(Session.DefaultSession) { }
        public ManhoursJournal(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

}
