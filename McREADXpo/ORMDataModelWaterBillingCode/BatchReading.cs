using System;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;
using System.Collections.Generic;
using System.ComponentModel;
namespace Enterprise.Types.GeneratedTypes.XPO.Billing
{

    public partial class BatchReading
    {
        public static BatchReading GetBySubscriberId(int subscriberId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}
            return session.GetObjectByKey(typeof(BatchReading), subscriberId) as BatchReading;
        }

        public BatchReading() : base(new Session()) { }
        public BatchReading(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

}
