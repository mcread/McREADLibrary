using System;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;
using System.Collections.Generic;
using System.ComponentModel;
using DevExpress.Xpo.DB;

namespace Enterprise.Types.GeneratedTypes.XPO
{

    public partial class ItemTrackingStatus
    {
        public static ItemTrackingStatus GetByStatusId(Int32 id, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            return session.GetObjectByKey(typeof(ItemTrackingStatus), id) as ItemTrackingStatus;
        }

        public static int GetRowCount(Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            var rows = session.ExecuteScalar("Select Count(*) from ItemTrackingStatus");
            return Convert.ToInt32(rows);
        }

        public static XPDataView GetAll(Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            XPDataView xpd = null;
            xpd = new XPDataView();
            xpd.AddProperty("ItemStatus", typeof(string));
            xpd.AddProperty("ItemStatusId", typeof(int));

            if (ItemTrackingStatus.GetRowCount() > 0)
            {
                SelectedData resultSet = session.ExecuteQuery("SELECT ItemStatus, ItemStatusId FROM ItemTrackingStatus");

                xpd.LoadData(resultSet);
            }
            return xpd;
        }

        public ItemTrackingStatus() : base(new Session()) { }
        public ItemTrackingStatus(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

}
