using System;
using System.Collections;
using System.Linq;
using System.Text;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;
using DevExpress.Xpo.DB;


namespace Enterprise.Types.GeneratedTypes.XPO
{
    public partial class StockAdjustment
    {
        public StockAdjustment Load(Int32 id)
        {
            return this.Session.GetObjectByKey(this.ClassInfo, id, true) as StockAdjustment;
        }
   public  static StockAdjustment GetByStockAdjustmentId(Int32 id, Session session=null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            return session.GetObjectByKey(typeof(StockAdjustment), id, true) as StockAdjustment;
        }
        public  StockAdjustment GetByDocumentId(Int32 documentId)
        {
            ICollection stockAdjustments;
            StockAdjustment stockAdjustment = null;
            string criteria = "DocumentId=" + documentId.ToString();
            SortingCollection sortCollection = new SortingCollection();

            sortCollection.Add(new SortProperty("StockAdjustmentId", SortingDirection.Ascending));


            stockAdjustments = this.Session.GetObjects(this.ClassInfo, CriteriaOperator.Parse(criteria), sortCollection, 1, false, true);

            
            foreach (StockAdjustment header in stockAdjustments)
            {
                stockAdjustment = header;
            }
            return stockAdjustment;
        }

 
    }
}
