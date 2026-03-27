using System;
using DevExpress.Xpo;
using DevExpress.Xpo.Metadata;
using DevExpress.Data.Filtering;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;
namespace Enterprise.Types.Generated.XPO.Timekeeping
{

    public partial class ManhoursSummary
    {


        public static ManhoursSummary GetByUserIdAndTikekeepingSessionId(int userId, int tkSessionId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            CompositeKeyStruct key = new CompositeKeyStruct();
            key.User_Id = userId;
            key.TimekeepingSessionId = tkSessionId;

            return session.GetObjectByKey(typeof(ManhoursSummary), key) as ManhoursSummary;
        }


        public ManhoursSummary() : base(Session.DefaultSession) { }
        public ManhoursSummary(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

}
