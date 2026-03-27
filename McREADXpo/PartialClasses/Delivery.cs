using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DevExpress.Xpo;
using DevExpress.Xpo.DB;
using DevExpress.Data.Filtering;

namespace Enterprise.Types.GeneratedTypes.XPO
{
    public partial class Delivery : IEntityReadOnly
    {

        #region Methods

        public Delivery Load(Int32 id)
        {
            return this.Session.GetObjectByKey(this.ClassInfo, id) as Delivery;
        }

        public static Delivery GetByDeliveryId(Int32 id, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}
            return session.GetObjectByKey(typeof(Delivery), id) as Delivery;
        }


        public static int GetRowCount(Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}
            var rows = session.ExecuteScalar("Select Count(*) From Delivery");
            return Convert.ToInt32(rows);
        }

        public static Delivery GetByDocumentId(Int32 documentId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            string criteria = "DocumentId=" + documentId.ToString();
            XPCollection DeliveryList = new XPCollection(session, typeof(Delivery), CriteriaOperator.Parse(criteria));
            if (DeliveryList.Count > 0)
                return DeliveryList[0] as Delivery;
            else
                return null;
        }




        #endregion
   
    }
}
