using DevExpress.Data.Filtering;
using DevExpress.Xpo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Enterprise.Types.GeneratedTypes.XPO
{
    public partial class PurchaseReturnDetail
    {
       


        #region Methods

        public PurchaseReturnDetail Load(Int32 id)
        {
            return this.Session.GetObjectByKey(this.ClassInfo, id) as PurchaseReturnDetail;
        }

        public static PurchaseReturnDetail GetByPurchaseReturnDetailId(Int32 id, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            return session.GetObjectByKey(typeof(PurchaseReturnDetail), id) as PurchaseReturnDetail;
        }

        public static PurchaseReturnDetail GetByStockMovementId(Int32 stockMovementId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            string criteria = "StockMovementId=" + stockMovementId.ToString();
            XPCollection PurchaseReturnDetailList = new XPCollection(session, typeof(PurchaseReturnDetail), CriteriaOperator.Parse(criteria));
            if (PurchaseReturnDetailList.Count > 0)
                return PurchaseReturnDetailList[0] as PurchaseReturnDetail;
            else
                return null;
        }

        public static XPCollection GetByPurchaseReturnId(int purchaseReturnId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            return new XPCollection(session, typeof(PurchaseReturnDetail), CriteriaOperator.Parse("PurchaseReturnId=" + purchaseReturnId.ToString()));

        }


        public static bool HasSerializedItems(int purchaseReturnId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            bool isPresent = false;

            XPCollection items = new XPCollection(session, typeof(PurchaseReturnDetail), CriteriaOperator.Parse("PurchaseReturnId=" + purchaseReturnId.ToString()));
            foreach (PurchaseReturnDetail drItem in items)
            {
                if (drItem.SerialNumbers != null)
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
            var rows = session.ExecuteScalar("Select Count(*) From PurchaseReturnDetail");
            return Convert.ToInt32(rows);
        }

        #endregion





    }
}
