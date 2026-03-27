using System;
using System.Collections;
using System.Linq;
using System.Text;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;
using DevExpress.Xpo.DB;

namespace Enterprise.Types.GeneratedTypes.XPO
{
    public partial class PriceQuotation
    {
        public PriceQuotation Load(Int32 id)
        {
            return this.Session.GetObjectByKey(this.ClassInfo, id) as PriceQuotation;
        }

        public PriceQuotation GetByDocumentId(Int32 documentId)
        {
            ICollection priceQuotations;
            PriceQuotation priceQuotation = null;
            string criteria = "DocumentId=" + documentId.ToString();
            SortingCollection sortCollection = new SortingCollection();

            sortCollection.Add(new SortProperty("PriceQuotationId", SortingDirection.Ascending));


            priceQuotations = this.Session.GetObjects(this.ClassInfo, CriteriaOperator.Parse(criteria), sortCollection, 1, false, true);


            foreach (PriceQuotation header in priceQuotations)
            {
                priceQuotation = header;
            }
            return priceQuotation;
        }
    }
}
