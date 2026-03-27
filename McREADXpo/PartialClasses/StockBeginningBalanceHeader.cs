using System;
using System.Collections;
using System.Linq;
using System.Text;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;
using DevExpress.Xpo.DB;


namespace Enterprise.Types.GeneratedTypes.XPO
{
    public partial class StockBeginningBalanceHeader
    {
        public StockBeginningBalanceHeader Load(Int32 id)
        {

            return this.Session.GetObjectByKey(this.ClassInfo, id, true) as StockBeginningBalanceHeader;

        }

        public static StockBeginningBalanceHeader GetByStockBeginningBalanceHeaderId(Int32 id, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            return session.GetObjectByKey(typeof(StockBeginningBalanceHeader), id, true) as StockBeginningBalanceHeader;
        }

        public StockBeginningBalanceHeader GetByDocumentId(Int32 documentId)
        {
            ICollection stockReceipts;
            StockBeginningBalanceHeader stockReceipt = null;
            string criteria = "DocumentId=" + documentId.ToString();
            SortingCollection sortCollection = new SortingCollection();

            sortCollection.Add(new SortProperty("StockBeginningBalanceHeaderId", SortingDirection.Ascending));


            stockReceipts = this.Session.GetObjects(this.ClassInfo, CriteriaOperator.Parse(criteria), sortCollection, 1, false, true);

            
            foreach (StockBeginningBalanceHeader header in stockReceipts)
            {
                stockReceipt = header;
            }
            return stockReceipt;
        }

 
    }
}
