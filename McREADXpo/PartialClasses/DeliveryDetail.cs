using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DevExpress.Xpo;
using DevExpress.Xpo.DB;
using DevExpress.Data.Filtering;
using System.Data;

namespace Enterprise.Types.GeneratedTypes.XPO
{
    public partial class DeliveryDetail
    {

        #region Methods

        public DeliveryDetail Load(Int32 id)
        {
            return this.Session.GetObjectByKey(this.ClassInfo, id) as DeliveryDetail;
        }

        public static DeliveryDetail GetByDeliveryDetailId(Int32 id, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            return session.GetObjectByKey(typeof(DeliveryDetail), id) as DeliveryDetail;
        }

        public static DeliveryDetail GetByStockMovementId(Int32 stockMovementId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            string criteria = "StockMovementId=" + stockMovementId.ToString();
            XPCollection DeliveryDetailList = new XPCollection(session, typeof(DeliveryDetail), CriteriaOperator.Parse(criteria));
            if (DeliveryDetailList.Count > 0)
                return DeliveryDetailList[0] as DeliveryDetail;
            else
                return null;
        }

        public static XPCollection GetByDeliveryId(int deliveryId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            return new XPCollection(session, typeof(DeliveryDetail), CriteriaOperator.Parse("DeliveryId=" + deliveryId.ToString()));

        }

 
        public static bool HasSerializedItems(int deliveryId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            bool isPresent = false;

           XPCollection items= new XPCollection(session, typeof(DeliveryDetail), CriteriaOperator.Parse("DeliveryId=" + deliveryId.ToString()));
            foreach(DeliveryDetail drItem in items)
            {
                if (drItem.SerialNumbers!=null)
                {
                    isPresent = true;
                    break;
                }
            }
            return isPresent;
        }     
        public static int GetRowCount(Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            var rows = session.ExecuteScalar("Select Count(*) From DeliveryDetail");
            return Convert.ToInt32(rows);
        }

        #endregion
  
    
    }

}
