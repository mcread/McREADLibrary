using System;
using System.Collections;
using System.Linq;
using System.Text;
using DevExpress.Data.Filtering;
using DevExpress.Xpo;
using DevExpress.Xpo.DB;


namespace Enterprise.Types.GeneratedTypes.XPO
{ 
    public partial class OrderExInclusion
    {
        public static OrderExInclusion GetById(Int32 customerId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            return session.GetObjectByKey(typeof(OrderExInclusion), customerId) as OrderExInclusion;

        }

        public static ICollection GetByStockClassId(int Id, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            string criteria = "Select * from OrderExInclusion where SalesHeaderId=" + Id.ToString();

            OrderExInclusion orderExInclusion = new OrderExInclusion(session);
            ICollection list = session.GetObjectsByKeyFromQuery(orderExInclusion.ClassInfo, true, criteria);

            return list;
        }
 
    }
}
