using System;
using System.Collections;
using System.Linq;
using System.Text;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;
using DevExpress.Xpo.DB;

namespace Enterprise.Types.GeneratedTypes.XPO
{
    public partial class StockQuotation
    {
        public StockQuotation Load(Int32 id)
        {
            return this.Session.GetObjectByKey(this.ClassInfo, id, true) as StockQuotation;
        }

        public ICollection GetByPriceQuotationId(Int32 priceQuotationId)
        {
            string criteria = "PriceQuotationId=" + priceQuotationId.ToString();

            ICollection stockQuotationItems;
            SortingCollection sortCollection = new SortingCollection();

            sortCollection.Add(new SortProperty("StockQuotationId", SortingDirection.Ascending));


            stockQuotationItems = this.Session.GetObjects(this.ClassInfo, CriteriaOperator.Parse(criteria), sortCollection, 100, false, true);



            return stockQuotationItems;


        }
 
    }
}
