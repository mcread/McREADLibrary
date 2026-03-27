using System;
using System.Collections;
using System.Linq;
using System.Text;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;
using DevExpress.Xpo.DB;
namespace Enterprise.Types.GeneratedTypes.XPO
{
    public partial class StockBeginningBalanceDetail
    {
        public StockBeginningBalanceDetail Load(Int32 id)
        {
            return this.Session.GetObjectByKey(this.ClassInfo, id, true) as StockBeginningBalanceDetail;
        }

  public static StockBeginningBalanceDetail GetByStockBeginningBalanceDetailId(Int32 id,Session session=null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}
            return session.GetObjectByKey(typeof(StockBeginningBalanceDetail), id, true) as StockBeginningBalanceDetail;
        }


        public  ICollection GetByStockBeginningBalanceHeaderId(Int32 StockBeginningBalanceHeaderId)
        {
            string criteria = "StockBeginningBalanceHeaderId=" + StockBeginningBalanceHeaderId.ToString();

            ICollection StockBeginningBalanceDetailItems;
            SortingCollection sortCollection = new SortingCollection();

            sortCollection.Add(new SortProperty("StockBeginningBalanceDetailId", SortingDirection.Ascending));

            StockBeginningBalanceDetailItems = this.Session.GetObjects(this.ClassInfo, CriteriaOperator.Parse(criteria), sortCollection, 100, false, true);

            return StockBeginningBalanceDetailItems;


        }
   public static  XPCollection GetByStockBegBalanceHeaderId(Int32 StockBeginningBalanceHeaderId,Session session= null)
        {
            if (session == null)
                session = new Session();

            string criteria = "StockBeginningBalanceHeaderId=" + StockBeginningBalanceHeaderId.ToString();

           XPCollection StockBeginningBalanceDetailItems;
            SortingCollection sortCollection = new SortingCollection();

            sortCollection.Add(new SortProperty("StockBeginningBalanceDetailId", SortingDirection.Ascending));

            StockBeginningBalanceDetailItems = new XPCollection(session,typeof(StockBeginningBalanceDetail), CriteriaOperator.Parse(criteria));

            return StockBeginningBalanceDetailItems;


        }

        public static StockBeginningBalanceDetail GetByStockMovementId(Int32 stockMovementId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            string criteria = "StockMovementId=" + stockMovementId.ToString();
            XPCollection StockReceiptDetailList = new XPCollection(session, typeof(StockBeginningBalanceDetail), CriteriaOperator.Parse(criteria));
            if (StockReceiptDetailList.Count > 0)
                return StockReceiptDetailList[0] as StockBeginningBalanceDetail;
            else
                return null;
        }
    }
}
