using System;
using DevExpress.Xpo;
using DevExpress.Xpo.Metadata;
using DevExpress.Data.Filtering;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;
namespace Enterprise.Types.Generated.XPO.Timekeeping
{

    public partial class ManhourSetup
    {


        public static ManhourSetup GetByManhourOutputCode(string manhourSetupOutputCode, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }



            return session.GetObjectByKey(typeof(ManhourSetup), manhourSetupOutputCode) as ManhourSetup;
        }


        public ManhourSetup() : base(Session.DefaultSession) { }
        public ManhourSetup(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

}
