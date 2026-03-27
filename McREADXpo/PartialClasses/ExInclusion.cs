using System;
using System.Collections;
using System.Linq;
using System.Text;
using DevExpress.Data.Filtering;
using DevExpress.Xpo;
using DevExpress.Xpo.DB;


namespace Enterprise.Types.GeneratedTypes.XPO
{ 
    public partial class ExInclusion
    {
        public static ExInclusion GetById(Int32 ExInclusionId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            return session.GetObjectByKey(typeof(ExInclusion), ExInclusionId) as ExInclusion;

        }

        public static ExInclusion Append(int stockClassId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            ExInclusion xcl = new ExInclusion(session);
            xcl = xcl.GetByStockClassId(stockClassId);
            if (xcl == null)
            {
                xcl = new ExInclusion(session);
                xcl.StockClassId = stockClassId;
                xcl.Save();
            }
            return xcl;

        }
        public  ExInclusion GetByStockClassId(Int32 StockClassId)
        {
            ICollection ExInclusions;
            ExInclusion ExInclusion = null;
            string criteria = "StockClassId=" + StockClassId.ToString();
            SortingCollection sortCollection = new SortingCollection();

            sortCollection.Add(new SortProperty("ExInclusionId", SortingDirection.Ascending));


            ExInclusions = this.Session.GetObjects(this.ClassInfo, CriteriaOperator.Parse(criteria), sortCollection, 1, false, true);

            foreach (ExInclusion header in ExInclusions)
            {
                ExInclusion = header;
            }
            return ExInclusion;
        }
        //public static ICollection GetByStockClassId(int Id, Session session = null)
        //{
        //    if (session == null)
        //         { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

        //    string criteria = "Select * from StockInventoryView where StockalesTransactionId=" + Id.ToString();

        //    ExInclusion orderExInclusion = new ExInclusion(session);
        //    ICollection list = session.GetObjectsByKeyFromQuery(orderExInclusion.ClassInfo, true, criteria);

        //    return list;
        //}

    }
}
