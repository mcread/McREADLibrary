using System;
using System.Collections;
using System.Linq;
using System.Text;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;
using DevExpress.Xpo.DB;
namespace Enterprise.Types.GeneratedTypes.XPO
{
    public partial class StockConversionInDetail
    {
        public StockConversionInDetail Load(Int32 id)
        {
            return this.Session.GetObjectByKey(this.ClassInfo, id, true) as StockConversionInDetail;
        }


        public static StockConversionInDetail GetByStockConversionInDetailId(int id, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}
            return (StockConversionInDetail)session.GetObjectByKey(typeof(StockConversionInDetail), id);

        }

        public static StockConversionInDetail GetByStockMovementId(Int32 stockMovementId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            string criteria = "StockMovementId=" + stockMovementId.ToString();
            XPCollection StockConversionInDetailList = new XPCollection(session, typeof(StockConversionInDetail), CriteriaOperator.Parse(criteria));
            if (StockConversionInDetailList.Count > 0)
                return StockConversionInDetailList[0] as StockConversionInDetail;
            else
                return null;
        }

        public static XPCollection GetByStockConversionId(Int32 StockConversionId, Session session = null)
        {
            if (session == null)
                session = new Session();

            string criteria = "StockConversionId=" + StockConversionId.ToString();

            XPCollection StockConversionInDetailList = new XPCollection(session, typeof(StockConversionInDetail), CriteriaOperator.Parse(criteria));

            return StockConversionInDetailList;

        }


        public ICollection GetByStockConversionId(Int32 StockConversionId)
        {
            string criteria = "StockConversionId=" + StockConversionId.ToString();

            ICollection stockConversionInItems;
            SortingCollection sortCollection = new SortingCollection();

            sortCollection.Add(new SortProperty("StockConversionInDetailId", SortingDirection.Ascending));

            stockConversionInItems = this.Session.GetObjects(this.ClassInfo, CriteriaOperator.Parse(criteria), sortCollection, 100, false, true);

            return stockConversionInItems;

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


        public static XPCollection GetByPurchaseOrderStockId(Int32 id, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            var criteria = new BinaryOperator("PurchaseOrderStockId", id, BinaryOperatorType.Equal);
            XPCollection rcpt = new XPCollection(session,typeof(StockConversionInDetail), criteria);
            if (rcpt.Count > 0)
                return rcpt;
            else
                return null;
        }

    }
}
