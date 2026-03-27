using System;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;
using System.Collections.Generic;
using System.ComponentModel;
namespace Enterprise.Types.Generated.XPO.Timekeeping
{

    public partial class DisabledUser
    {
        public static DisabledUser GetByUserIdAndDeviceId(int userId, int machineId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            CompositeField1Struct comp = new CompositeField1Struct();
            comp.User_Id = userId; comp.Machine_ID = machineId;
            return session.GetObjectByKey(typeof(DisabledUser), comp) as DisabledUser;
        }

        public static XPCollection GetByUserId(int userId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            return new XPCollection(session, typeof(DisabledUser), CriteriaOperator.Parse("CompositeField1.User_Id=" + userId));

        }
        public DisabledUser() : base(new Session()) { }
        public DisabledUser(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

}
