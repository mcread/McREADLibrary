using System;
using System.Collections;
using System.Linq;
using System.Text;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;
using DevExpress.Xpo.DB;

namespace Enterprise.Types.GeneratedTypes.XPO
{
    public partial class StockIssuanceDetail
    {
        public StockIssuanceDetail Load(Int32 id)
        {
            return this.Session.GetObjectByKey(this.ClassInfo, id, true) as StockIssuanceDetail;
        }


        public static StockIssuanceDetail GetByStockIssuanceDetailId(int id, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}
            return (StockIssuanceDetail)session.GetObjectByKey(typeof(StockIssuanceDetail), id);

        }

        public static StockIssuanceDetail GetByStockMovementId(Int32 stockMovementId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            string criteria = "StockMovementId=" + stockMovementId.ToString();
            XPCollection StockIssuanceDetailList = new XPCollection(session, typeof(StockIssuanceDetail), CriteriaOperator.Parse(criteria));
            if (StockIssuanceDetailList.Count > 0)
                return StockIssuanceDetailList[0] as StockIssuanceDetail;
            else
                return null;
        }

        public ICollection GetByStockIssuanceId(Int32 StockIssuanceId)
        {
            string criteria = "StockIssuanceId=" + StockIssuanceId.ToString();

            ICollection StockIssuanceItems;
            SortingCollection sortCollection = new SortingCollection();

            sortCollection.Add(new SortProperty("StockIssuanceDetailId", SortingDirection.Ascending));


            StockIssuanceItems = this.Session.GetObjects(this.ClassInfo, CriteriaOperator.Parse(criteria), sortCollection, 100, false, true);



            return StockIssuanceItems;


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


    }
}
