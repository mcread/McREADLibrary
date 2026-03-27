using System;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;
using System.Collections.Generic;
using System.ComponentModel;
namespace Enterprise.Types.GeneratedTypes.XPO
{

    public partial class ItemTrackingType
    {
        public static XPCollection GetAll(Session session = null)
        {

            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            // string criteria = "VoucherId=" + VoucherId.ToString();

            return new XPCollection(session, typeof(ItemTrackingType));
        }
        public static ItemTrackingType GetByItemTrackingTypeId(Int32 ItemTrackingTypeId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            return session.GetObjectByKey(typeof(ItemTrackingType), ItemTrackingTypeId) as ItemTrackingType;

        }

        public ItemTrackingType() : base(new Session()) { }
        public ItemTrackingType(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

}
