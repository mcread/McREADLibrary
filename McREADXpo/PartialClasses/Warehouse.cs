using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DevExpress.Xpo;

namespace Enterprise.Types.GeneratedTypes.XPO
{
    public partial class Warehouse
    {
        public Warehouse Load(Int32 id)
        {
            return this.Session.GetObjectByKey(this.ClassInfo, id, true) as Warehouse ;
        }


        public static Warehouse GetByWarehouseId(Int32 WarehouseId, Session session=null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            return session.GetObjectByKey(typeof(Warehouse), WarehouseId) as Warehouse;

        }

     public static XPCollection GetAllWarehouses(Session session=null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            return new XPCollection(session,typeof(Warehouse));

        }


        public static int GetRowCount(Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}
            var rows = session.ExecuteScalar("Select Count(*) from Warehouse");
            return Convert.ToInt32(rows);
        }
    }
}
