using System;
using System.Collections;
using System.Linq;
using System.Text;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;
using DevExpress.Xpo.DB;
namespace Enterprise.Types.GeneratedTypes.XPO
{
    public partial class SalesReturnDetail
    {
        public SalesReturnDetail Load(Int32 id)
        {
            return this.Session.GetObjectByKey(this.ClassInfo, id, true) as SalesReturnDetail;
        }


        public static SalesReturnDetail GetBySalesReturnDetailId(int id, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}
            return (SalesReturnDetail)session.GetObjectByKey(typeof(SalesReturnDetail), id);

        }

        public static SalesReturnDetail GetByStockMovementId(Int32 stockMovementId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            string criteria = "StockMovementId=" + stockMovementId.ToString();
            XPCollection SalesReturnDetailList = new XPCollection(session, typeof(SalesReturnDetail), CriteriaOperator.Parse(criteria));
            if (SalesReturnDetailList.Count > 0)
                return SalesReturnDetailList[0] as SalesReturnDetail;
            else
                return null;
        }

        public static XPCollection GetBySalesReturnId(Int32 SalesReturnId, Session session = null)
        {
            if (session == null)
                session = new Session();

            string criteria = "SalesReturnId=" + SalesReturnId.ToString();

            XPCollection SalesReturnDetailList = new XPCollection(session, typeof(SalesReturnDetail), CriteriaOperator.Parse(criteria));

            return SalesReturnDetailList;

        }


        public ICollection GetBySalesReturnId(Int32 SalesReturnId)
        {
            string criteria = "SalesReturnId=" + SalesReturnId.ToString();

            ICollection stockReceiptItems;
            SortingCollection sortCollection = new SortingCollection();

            sortCollection.Add(new SortProperty("SalesReturnDetailId", SortingDirection.Ascending));

            stockReceiptItems = this.Session.GetObjects(this.ClassInfo, CriteriaOperator.Parse(criteria), sortCollection, 100, false, true);

            return stockReceiptItems;

        }

        public bool CancelEntry(Personnel approvingPersonnel)
        {
            if (!this.IsCancelled)
            {
                try
                {
                    this.IsCancelled = true;
                    this.Save();
                    return true;
                }
                catch (Exception err)
                {
                    return true;
                }
            }
            return false;

        }


    //    public static XPCollection GetByPurchaseOrderStockId(Int32 id, Session session = null)
    //    {
    //        if (session == null)
    //        { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
    //        var criteria = new BinaryOperator("PurchaseOrderStockId", id, BinaryOperatorType.Equal);
    //        XPCollection rcpt = new XPCollection(session,typeof(SalesReturnDetail), criteria);
    //        if (rcpt.Count > 0)
    //            return rcpt;
    //        else
    //            return null;
    //    }

    }
}
